#Requires -Version 7.5
<#
.SYNOPSIS
  Build StationGod MCP and stage the Steam Workshop package.

.DESCRIPTION
  Runs every test (the verb catalogue's checks included), builds the mod DLL against the local game install, checks the
  one version is the same everywhere, and stages
  .\package\: the About and GameData folders, the DLL, the LICENSE and the Sidecar folder with both sidecar ZIPs.
  With -Deploy it also replaces Documents\My Games\Stationeers\mods\StationGodMCP with the package and installs the
  portable sidecar the MCP client runs into %LOCALAPPDATA%\StationGodMCP\server.
  A build records the commit it staged from, and whether the tree was clean, in package-build.txt beside .\package
  (not inside it: the package is exactly what the Workshop gets).

.PARAMETER DeployOnly
  Install the already staged .\package exactly as -Deploy does, and do nothing else: no test, build or staging. It
  refuses unless the package was staged from the commit at HEAD with a clean tree and the tree is still clean (run
  build.ps1 first); -Force does not skip that check.

.PARAMETER Target
  The mod folder -Deploy and -DeployOnly replace (default Documents\My Games\Stationeers\mods\StationGodMCP).

.PARAMETER LockScript
  The game-lock script both deploys take around the remove and copy, and only there (default
  $env:STATIONEERS_GAME_LOCK). It is called as <script> acquire|release -Owner <name>; acquire waits while another
  owner holds the lock. It passes -Owner, -Item and -ExpectedMinutes 2 (P76; see -LockOwner). With no lock script found, a deploy refuses unless -NoLock or -LockHeld is passed.

.PARAMETER NoLock
  Deploy without any game lock: for a machine that has none, such as a player building from source.

.PARAMETER LockHeld
  The caller already holds the game lock for its whole run (a rig run that deploys inside it): the deploy then neither
  takes nor releases it. The lock is not re-entrant, so without this such a caller would wait on itself.

.PARAMETER Summary
  Run as usual with the whole output going to obj\build.log, and print only each step and whether it passed, the
  .NET and Python test totals, up to 20 failing test names, the warning and error counts, and a last line
  `build PASS|FAIL log <path>`. The exit code is the same as without it.

.EXAMPLE
  .\build.ps1 -Deploy
.EXAMPLE
  .\build.ps1; .\build.ps1 -DeployOnly
#>
[CmdletBinding()]
param(
    [string]$GameDir = $env:STATIONEERS_DIR,
    [switch]$Deploy,
    [switch]$DeployOnly,
    [switch]$Force,
    [string]$LockScript = $env:STATIONEERS_GAME_LOCK,
    [switch]$NoLock,
    [switch]$LockHeld,
    # The deploy's game-lock owner and board item (P76; -LockItem <id> or <Mod>/<id>, sent as item:<Mod>/<id>).
    # Default: a worktree's lane name and item:StationGodMCP/<lane>; in the main checkout, beta-stationgod and no item.
    [string]$LockOwner,
    [string]$LockItem,
    [switch]$Summary,
    [string]$SidecarPath = (Join-Path $env:LOCALAPPDATA 'StationGodMCP\server'),
    [string]$Target = (Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'My Games\Stationeers\mods\StationGodMCP')
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

if ($Summary) {
    . (Join-Path $root 'tools\summary.ps1')
    $log = Join-Path $root 'obj\build.log'
    $code = Invoke-Logged $PSCommandPath (Get-ChildArguments $PSBoundParameters) $log
    $steps = if ($DeployOnly) { @(@{ Name = 'deploy' }) } else {
        @(@{ Name = 'checks' }, @{ Name = '.NET tests'; Start = '^Testing \S+$' },
            @{ Name = 'sg client tests'; Start = '^\s*Passed!\s+-' },
            @{ Name = 'build and stage'; Start = '^Building \S+ against ' })
        if ($Deploy) { @{ Name = 'deploy'; Start = '^Staged ' } }
    }
    Write-Summary $log @($steps) $code
    Write-Host "build $(if ($code -eq 0) { 'PASS' } else { 'FAIL' }) log $log"
    exit $code
}

$package = Join-Path $root 'package'
# Where a build records the commit it staged from: HEAD's hash, then 'clean' or 'dirty'.
$stamp = Join-Path $root 'package-build.txt'
# Whether a deploy takes the game lock itself: not when the caller holds it already or there is none to take.
$takeLock = -not ($LockHeld -or $NoLock)
if (($Deploy -or $DeployOnly) -and $takeLock -and -not ($LockScript -and (Test-Path -LiteralPath $LockScript))) {
    # Checked before any build, so a refused deploy wastes nothing and writes nothing.
    throw "Deploy refused: no game-lock script at '$LockScript'. Set STATIONEERS_GAME_LOCK or pass -LockScript, or pass -NoLock on a machine with no game lock."
}

# HEAD and whether the tree has changes, or $null outside a git checkout (a plain source copy still builds).
function Get-TreeState {
    try {
        $head = & git -C $root rev-parse HEAD
        if ($LASTEXITCODE -ne 0 -or -not $head) { return $null }
        $changes = & git -C $root status --porcelain
        if ($LASTEXITCODE -ne 0) { return $null }
    }
    catch { return $null }
    [pscustomobject]@{ Head = "$head".Trim(); State = $(if ($changes) { 'dirty' } else { 'clean' }) }
}

# Replaces $Target with the package's mod folder and copies the portable sidecar in $portableDir to $SidecarPath.
function Install-Package([string]$portableDir) {
    # A running game holds the old DLL and keeps running it; the player may be in game.
    # A brand-new mod the game has never loaded is the one safe exception: pass -Force.
    if (-not $Force -and (Get-Process -Name 'rocketstation' -ErrorAction SilentlyContinue)) {
        throw 'Stationeers is running: close the game before deploying (or -Force for a mod it has never loaded).'
    }
    # The game lock is held while a game runs or for a deploy copy, never across a build: take it only around the
    # remove and copy, whatever the target, and always give it back. acquire waits while another owner holds it.
    # P76: the owner is the lane (a worktree's folder is its lane's name) or the lead; -Item names the board item.
    $leaf = Split-Path $root -Leaf
    $inWorktree = (Split-Path (Split-Path $root) -Leaf) -eq '.worktrees'
    $owner = if ($LockOwner) { $LockOwner } elseif ($inWorktree) { $leaf } else { 'beta-stationgod' }
    $item = if ($LockItem) { $LockItem } elseif ($inWorktree) { "StationGodMCP/$leaf" } else { '' }
    if ($item -and $item -notmatch '/') { $item = "StationGodMCP/$item" }
    if ($item -and $item -notmatch '^item:') { $item = "item:$item" }
    if (-not $item) { Write-Warning 'No board item for the game lock: pass -LockItem <id> (the lock will refuse this once P76 enforces).' }
    # A hashtable: an array splat passes '-Item' to a script as a positional string, not as the parameter name.
    $itemArgs = @{}
    if ($item) { $itemArgs.Item = $item }
    if ($takeLock) {
        & $LockScript acquire -Owner $owner -ExpectedMinutes 2 @itemArgs | ForEach-Object { Write-Host "   $_" }
        if ($LASTEXITCODE -ne 0) { throw 'Deploy failed: could not take the game lock.' }
    }
    try {
        if (Test-Path $Target) { Remove-Item $Target -Recurse -Force }
        New-Item -ItemType Directory -Path $Target -Force | Out-Null
        Copy-Item "$package\*" $Target -Recurse
    }
    finally {
        if ($takeLock) { & $LockScript release -Owner $owner | ForEach-Object { Write-Host "   $_" } }
    }
    Write-Host "Deployed to $Target"

    # The tool list lives in the sidecar, so a new tool has to reach both halves.
    New-Item -ItemType Directory -Path $SidecarPath -Force | Out-Null
    # Recursively: the script workers' sg package ships in the sidecar's python\sg folder (run_script needs it).
    $portableRoot = (Get-Item -LiteralPath $portableDir).FullName
    foreach ($file in Get-ChildItem -LiteralPath $portableRoot -File -Recurse) {
        $destination = Join-Path $SidecarPath $file.FullName.Substring($portableRoot.Length).TrimStart('\', '/')
        New-Item -ItemType Directory -Path (Split-Path $destination -Parent) -Force | Out-Null
        try {
            Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
        }
        catch {
            # A running MCP client holds StationGodMCP.Server.dll open. Windows refuses the overwrite but allows a
            # rename, and the client loads the new file when it next starts. The dated name keeps each set-aside
            # copy, since an older client may still hold the one before.
            Rename-Item -LiteralPath $destination -NewName "$($file.Name).previous-$(Get-Date -Format yyyyMMddHHmmss)" -Force
            Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
        }
    }
    Write-Host "Deployed sidecar to $SidecarPath (restart the MCP client to load it)"
}

if ($DeployOnly) {
    # Only a package staged from this exact commit, from a clean tree, may go in: anything else is not what HEAD says.
    $now = Get-TreeState
    if (-not $now) { throw "Deploy refused: $root is not a git checkout, so the package cannot be matched to a commit." }
    $recorded = if (Test-Path -LiteralPath $stamp) { @(Get-Content -LiteralPath $stamp) } else { @() }
    $zip = Join-Path $package 'Sidecar\StationGodMCP.Server-portable.zip'
    if (-not (Test-Path (Join-Path $package 'StationGodMCP.dll')) -or -not (Test-Path $zip) -or $recorded.Count -lt 2) {
        throw "Deploy refused: no staged package with a build record at $package. Run build.ps1 first."
    }
    if ($recorded[0] -ne $now.Head) {
        throw "Deploy refused: the package was staged from $($recorded[0]), HEAD is $($now.Head). Run build.ps1 first."
    }
    if ($recorded[1] -ne 'clean') {
        throw 'Deploy refused: the package was staged from a tree with uncommitted changes. Commit, then run build.ps1.'
    }
    if ($now.State -ne 'clean') {
        throw 'Deploy refused: the tree has uncommitted changes since the package was staged. Commit, then run build.ps1.'
    }
    $unpacked = Join-Path ([System.IO.Path]::GetTempPath()) ('StationGodMCP-deploy-' + [guid]::NewGuid().ToString('N'))
    try {
        # The portable zip holds the same files -Deploy copies from its publish folder.
        Expand-Archive -LiteralPath $zip -DestinationPath $unpacked
        Install-Package $unpacked
    }
    finally {
        if (Test-Path -LiteralPath $unpacked) { Remove-Item -LiteralPath $unpacked -Recurse -Force }
    }
    return
}

if (-not $GameDir) {
    $GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\Stationeers'
}
if (-not (Test-Path (Join-Path $GameDir 'rocketstation_Data\Managed\Assembly-CSharp.dll'))) {
    throw "Stationeers not found at '$GameDir'. Pass -GameDir or set STATIONEERS_DIR."
}

# One version in five places and nothing else keeps them in step. A published build and a local build sharing a
# version number cannot be told apart afterwards, and the MCP client sees only the sidecar's.
function Find([string]$path, [string]$pattern) {
    ([regex]::Match((Get-Content (Join-Path $root $path) -Raw), $pattern)).Groups[1].Value
}
$versions = [ordered]@{
    'StationGodMCP.csproj' = Find 'StationGodMCP.csproj' '<Version>([^<]+)</Version>'
    'StationGodMod.Version' = Find 'src\StationGodMCP.Mod\StationGodMod.cs' 'const string Version = "([^"]+)"'
    'About.xml' = Find 'About\About.xml' '<Version>([^<]+)</Version>'
    'Server.csproj' = Find 'src\StationGodMCP.Server\StationGodMCP.Server.csproj' '<Version>([^<]+)</Version>'
    'Program.ServerVersion' = Find 'src\StationGodMCP.Server\Program.cs' 'ServerVersion = "([^"]+)"'
}
# @() so a single shared version stays an array; indexing a bare string yields one char.
$distinct = @($versions.Values | Sort-Object -Unique)
if ($distinct.Count -ne 1 -or [string]::IsNullOrWhiteSpace($distinct[0])) {
    $detail = ($versions.GetEnumerator() | ForEach-Object { "$($_.Key)=$($_.Value)" }) -join ', '
    throw "Version mismatch: $detail. Bump all of them to the same value."
}
$version = $distinct[0]

# The Workshop page is the About.xml Description; the Workshop refuses 8000 characters or more, and LaunchPad
# checks the ChangeLog (the Steam change note) against the same limit.
$about = [xml](Get-Content (Join-Path $root 'About\About.xml') -Raw)
$pageLength = $about.ModMetadata.Description.Length
if ($pageLength -ge 8000) { throw "About.xml Description is $pageLength characters; the Workshop limit is under 8000." }
$changeLength = $about.ModMetadata.ChangeLog.Length
if ($changeLength -ge 8000) { throw "About.xml ChangeLog is $changeLength characters; the limit is under 8000." }

# P47: a working copy whose line endings differ from .gitattributes builds a different dll than a fresh checkout of the
# same commit (the PDB records each source's hash; lint-rules.json is embedded). Refuse it here, before the tests.
. (Join-Path $root 'tools\working-eol.ps1')
Test-WorkingEol $root

# Lattice's contract (Lattice.Api.dll) is referenced, never shipped: LATTICE_API_DIR, else the Lattice repo's build
# beside this one (Lattice's build.ps1 makes it). A worktree elsewhere (the deploy queue's under %TEMP%) looks beside
# the repo it belongs to.
$latticeDir = if ($env:LATTICE_API_DIR) { $env:LATTICE_API_DIR } else {
    Join-Path (Split-Path -Parent $root) 'Lattice\artifacts\Release\Lattice'
}
if (-not $env:LATTICE_API_DIR -and -not (Test-Path (Join-Path $latticeDir 'Lattice.Api.dll'))) {
    $common = & git -C $root rev-parse --path-format=absolute --git-common-dir 2>$null
    if ($common) {
        $latticeDir = Join-Path (Split-Path -Parent (Split-Path -Parent $common)) 'Lattice\artifacts\Release\Lattice'
    }
}
if (-not (Test-Path (Join-Path $latticeDir 'Lattice.Api.dll'))) {
    throw "No Lattice.Api.dll in $latticeDir. Build Lattice (its build.ps1) or set LATTICE_API_DIR."
}
# The projects read the same folder.
$env:LATTICE_API_DIR = $latticeDir

# Every test, the verb catalogue's checks (VerbCatalogueTests) included: a verb, what or option that skips a rule, a
# generated/verbs or mod option file that is not current, or any failing test stops the build before anything is staged.
# Read before the tests and the build, which may write files: the record is what the sources were.
$tree = Get-TreeState
if (-not $tree) { $tree = [pscustomobject]@{ Head = 'unknown'; State = 'not a git checkout' } }
# P67: the SDK drops +<sha> from InformationalVersion once a gc packs the branch ref, so every dotnet call is given
# HEAD's commit (Loom's build.ps1 does the same). Outside git it is left out.
$revOut = @(& git -C $root rev-parse HEAD 2>$null)
$revSha = if ($revOut.Count) { "$($revOut[0])".Trim() } else { '' }
[string[]] $srcRev = @(if ($LASTEXITCODE -eq 0 -and $revSha -match '^[0-9a-f]{40}$') { "-p:SourceRevisionId=$revSha" })
# A script function named after a PowerShell alias (rd, del, ls, r, ...) is never called: the alias wins. That is how a
# RigVM helper deleted result.json files on 11-10. Refuse one in any tracked script, for both PowerShell editions.
# The powershell.exe child reads 5.1's alias names, because the guest scripts run under 5.1. It must see only the
# WindowsPowerShell module folders: pwsh's inherited PSModulePath breaks 5.1's core modules. The parent's value is restored.
$savedModulePath = $env:PSModulePath
try {
    $env:PSModulePath = (($env:PSModulePath -split ';') | Where-Object { $_ -match '\\WindowsPowerShell\\' }) -join ';'
    $desktopAliases = @(& powershell.exe -NoProfile -Command 'Get-Alias | % Name')
} finally { $env:PSModulePath = $savedModulePath }
$aliasNames = @(@(Get-Alias | ForEach-Object Name) + $desktopAliases) |
    Sort-Object -Unique
$shadowed = @(foreach ($script in @(& git -C $root ls-files '*.ps1' '*.psm1' 2>$null)) {
    Select-String -LiteralPath (Join-Path $root $script) -Pattern '^\s*function\s+([\w-]+)' | Where-Object {
        $aliasNames -contains $_.Matches[0].Groups[1].Value } | ForEach-Object { "${script}:$($_.LineNumber)" } })
if ($shadowed) { throw "A function is named after a PowerShell alias, so the alias runs instead: $($shadowed -join ', ')" }

# The RigVM launcher helper (tools\rigvm-host.ps1): a fake entry script proves it starts 5.1 and passes the arguments intact.
& pwsh -NoProfile -File (Join-Path $root 'tools\test-rigvm-host.ps1')
if ($LASTEXITCODE -ne 0) { throw "tools\test-rigvm-host.ps1 failed ($LASTEXITCODE assertions); nothing was built." }

# The working-copy line-ending check (tools\working-eol.ps1): a temp git repo with one eol=lf file, CRLF (refused) and LF (passes).
& pwsh -NoProfile -File (Join-Path $root 'tools\test-working-eol.ps1')
if ($LASTEXITCODE -ne 0) { throw "tools\test-working-eol.ps1 failed ($LASTEXITCODE assertions); nothing was built." }

Write-Host "Testing $version"
dotnet test (Join-Path $root 'tests\StationGodMCP.Tests\StationGodMCP.Tests.csproj') -nologo -v q @srcRev
if ($LASTEXITCODE -ne 0) { throw "Tests failed with exit code $LASTEXITCODE; nothing was built." }

# The sg client's tests, test_generated among them: sg's verb layer stale against the catalogue (generate_catalogue.py
# not run after a catalogue change) stops the build too.
Push-Location (Join-Path $root 'clients\python')
try { cmd /c "py -3 -m unittest discover -s tests 2>&1" }
finally { Pop-Location }
if ($LASTEXITCODE -ne 0) { throw "sg client tests failed with exit code $LASTEXITCODE; nothing was built." }

Write-Host "Building $version against $GameDir (Workshop page $pageLength characters)"
dotnet build (Join-Path $root 'StationGodMCP.csproj') -c Release -p:StationeersPath="$GameDir" -nologo -v q @srcRev
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
$dll = Join-Path $root 'StationGodMCP.dll'
if (-not (Test-Path $dll)) { throw "Build produced no DLL at $dll" }

# The built DLL laid out as a game without Lattice lays it out (LatticeFieldsTests): a field, closure or cached lambda
# typed with Lattice's types logs a TypeLoadException for every reader of the mod's types there. And every game member the
# built DLL names, looked up in this game's Assembly-CSharp.dll (GameCallsTests).
Write-Host "Checking $version without Lattice, and its game calls"
$env:SG_MOD_DLL = $dll
$savedGameAssembly = $env:STATIONGOD_GAME_ASSEMBLY
$env:STATIONGOD_GAME_ASSEMBLY = Join-Path $GameDir 'rocketstation_Data\Managed\Assembly-CSharp.dll'
try {
    dotnet test (Join-Path $root 'tests\StationGodMCP.Tests\StationGodMCP.Tests.csproj') --no-build -nologo -v q `
        --filter 'FullyQualifiedName~LatticeFieldsTests|FullyQualifiedName~GameCallsTests' @srcRev
}
finally {
    Remove-Item Env:SG_MOD_DLL -ErrorAction SilentlyContinue
    $env:STATIONGOD_GAME_ASSEMBLY = $savedGameAssembly
}
if ($LASTEXITCODE -ne 0) {
    throw "The built DLL names Lattice in a type's layout (LatticeFieldsTests) or a member this game lacks (GameCallsTests); nothing was staged."
}

$staging = Join-Path ([System.IO.Path]::GetTempPath()) ('StationGodMCP-sidecar-' + [guid]::NewGuid().ToString('N'))
$server = Join-Path $root 'src\StationGodMCP.Server\StationGodMCP.Server.csproj'
$portable = Join-Path $staging 'portable'
$native = Join-Path $staging 'win-x64'
try {
    # Portable: runs through the Microsoft-signed dotnet host, needs the .NET 8 runtime.
    dotnet publish $server -c Release --self-contained false -p:UseAppHost=false -p:DebugType=None `
        -p:DebugSymbols=false -p:StationGodServerRoot="$(Join-Path $staging 'build-portable')" `
        -p:PublishDir="$portable" -nologo -v q @srcRev
    if ($LASTEXITCODE -ne 0) { throw "Portable sidecar publish failed with exit code $LASTEXITCODE." }
    # Self-contained single executable: no runtime needed, but unsigned.
    dotnet publish $server -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None `
        -p:DebugSymbols=false -p:StationGodServerRoot="$(Join-Path $staging 'build-native')" `
        -p:PublishDir="$native" -nologo -v q @srcRev
    if ($LASTEXITCODE -ne 0) { throw "Self-contained sidecar publish failed with exit code $LASTEXITCODE." }

    if (Test-Path $stamp) { Remove-Item $stamp -Force }
    if (Test-Path $package) { Remove-Item $package -Recurse -Force }
    New-Item -ItemType Directory -Path (Join-Path $package 'Sidecar') | Out-Null
    Copy-Item (Join-Path $root 'About') $package -Recurse
    Copy-Item (Join-Path $root 'GameData') $package -Recurse
    Copy-Item $dll $package
    Copy-Item (Join-Path $root 'LICENSE') $package
    # The default lint rules; a lint-rules.json next to a save overrides them (docs/lint-rules.md).
    Copy-Item (Join-Path $root 'lint-rules.json') $package
    # The sidecars ship zipped: LaunchPad scans a mod folder recursively for DLLs and would try to load theirs.
    foreach ($to in @((Join-Path $package 'Sidecar'), $portable, $native)) {
        Copy-Item (Join-Path $root 'Sidecar\README.txt') $to
    }
    Compress-Archive -Path (Join-Path $portable '*') -DestinationPath (Join-Path $package 'Sidecar\StationGodMCP.Server-portable.zip')
    Compress-Archive -Path (Join-Path $native '*') -DestinationPath (Join-Path $package 'Sidecar\StationGodMCP.Server-win-x64.zip')

    # Steam rejects workshop previews over 1 MB.
    $thumb = Join-Path $package 'About\thumb.png'
    if ((Test-Path $thumb) -and (Get-Item $thumb).Length -gt 1MB) {
        Write-Warning 'About\thumb.png is over 1 MB. Steam caps previews at 1 MB and the upload falls back to a blank image.'
    }
    Set-Content -LiteralPath $stamp -Value @($tree.Head, $tree.State) -Encoding ascii
    Write-Host "Staged $package from $($tree.Head) ($($tree.State) tree)"

    if ($Deploy) { Install-Package $portable }
}
finally {
    if (Test-Path -LiteralPath $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
}
