#Requires -Version 7.5
<#
.SYNOPSIS
    show picture's in-game proof in a VM pool rig: a rendered client (no -batchmode) hosts a saved test world staged
    after landing (default loom-small, the world library's; P51: no test world plays the lander sequence), with
    StationGod as its only mod, and shots.py takes pictures of the player's vanilla suit (front, side, back) through
    the sg client. The pictures come back in the run's results (out\shots\suit).

.DESCRIPTION
    A thin caller of RigVM's shared client run, host\vm-client-run.ps1, after tools\test-worlds\vm-build-world.ps1:
      PreLaunch: shots.py, sgcall.py, the sg client, the hub and a portable Python go onto the run's results disk;
      OnPoll: once StationGod's pipe is up, shots.py starts in the guest (a hidden task as the rig user);
      Judge: shots.py's done file decides, with replies.json and the pictures (they are on the results disk already);
      OnEnd: on every outcome, the task and any Python it left are removed.
    StationGod's config in the guest sets the test pipe and [Pictures] Folder = {out}\shots, so the game writes the
    pictures straight onto the results disk.

    No machine paths live here (the repo is public): each comes from a parameter or its environment variable.

    Exit (vm-client-run's): 0 pass, 1 fail (reason in result.json), 2 timeout, stall or crash, 3 infra.
#>
param(
    [string] $Owner = 'sg-camera-shot',
    [string] $RigVM,
    # The minimum RigVM commit (main 31b4f68, rigvm-min.txt: P72 -CheckScripts, P83, P88 -Item and -ExpectedMinutes).
    [string] $RigVMCommit = '31b4f68',
    # The board item this run serves (RigVM P88 asks for it): item:StationGodMCP/<id>, the prefix included. No default.
    [string] $Item,
    [int] $LockWaitMinutes = 120,
    [string] $SettingFrom = $env:SG_RIG_SETTINGS,
    # StationGod's staged package folder (its leaf is the mod's folder name); the only mod.
    [string] $Mod,
    # Other mods' package folders staged beside StationGod (a load check with an optional dependency, such as Lattice).
    [string[]] $WithMods = @(),
    # The saved world's folder in the world library (default: loom-small there); its player is the client's.
    [string] $World = $(if ($env:STATIONGOD_TEST_WORLDS) { Join-Path $env:STATIONGOD_TEST_WORLDS 'loom-small' }),
    [string] $Hub,
    [string] $PythonZip = $env:SG_RIG_PYTHON_ZIP,
    [string] $Pipe = 'StationGodMCP-VM',
    # P46: the run's expected length (the save loaded, about 3 min to the player; the pictures and 3 refusals, about
    # 1 min; the 4096x4096 one the longest); every limit is that plus a margin, not a blanket one.
    [double] $ExpectedMinutes = 6,
    [int] $TimeoutSeconds = 0,
    [int] $PhaseSeconds = 0,
    # [Rig] MaxFps for the guest game (frame cap, lowers host GPU load); 0 = uncapped.
    [int] $MaxFps = 30,
    # After the pictures, two reads of the game's whole frame time (server info counters, runtime.game_frame_ms; main
    # c8ea3c03 and later): one at least 60 s after the world loaded, one 30 s later, to out\frames.json. Adds about 1.5 min.
    [switch] $FrameReads,
    # After the pictures, the key guard check (keyguard_check.py): the ghost keys must do nothing while the Stationpedia
    # search has focus. Adds about 0.5 min.
    [switch] $KeyGuard,
    # The item check alone (item_check.py), the pictures skipped: `inspect prefab` slot rows against a live thing's
    # slots, and the remove item cases; evidence in out\items.json. Adds about 1 min.
    [switch] $ItemChecks,
    # The slot check alone (slot_check.py), the pictures skipped: a slot named by its key, the player's hands, a build
    # item list and a cut reply's shape; evidence in out\slots.json.
    [switch] $SlotChecks,
    # The needs check alone (needs_check.py), the pictures skipped: write needs, inspect player's waste_ratio and
    # sanitation, and undo; evidence in out\needs.json.
    [switch] $NeedsChecks,
    # The stand check alone (stand_check.py), the pictures skipped: move player stand, refused when boxed in, and write
    # interact; evidence in out\stand.json.
    [switch] $StandChecks,
    # Why this run was started (RigVM r08b): passed on to RigVM as typed.
    [string] $Why = '', [string] $WhyNote = '', [string] $Prev = ''
)
if ($FrameReads) { $ExpectedMinutes += 1.5 }
if ($KeyGuard) { $ExpectedMinutes += 0.5 }
if ($ItemChecks) { $ExpectedMinutes = 4 }
if ($SlotChecks) { $ExpectedMinutes = 4 }
if ($NeedsChecks) { $ExpectedMinutes = 4 }
if ($StandChecks) { $ExpectedMinutes = 4 }
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
. (Join-Path (Split-Path $here) 'rigvm-host.ps1')
if (-not $RigVM) { $RigVM = Get-DefaultRigVMHost $here }
if ($TimeoutSeconds -le 0) { $TimeoutSeconds = [int]($ExpectedMinutes * 60 * 2) }
if ($PhaseSeconds -le 0) { $PhaseSeconds = [int]($ExpectedMinutes * 60) }
$repo = Split-Path (Split-Path $here)

function Refuse([string] $Why) { Write-Error "refusing: $Why" -ErrorAction Continue; exit 3 }
$missing = @(foreach ($n in 'RigVM', 'Mod', 'World', 'Hub', 'PythonZip') { if (-not (Get-Variable $n -ValueOnly)) { $n } })
if ($missing) { Refuse "no $($missing -join ', ') (give the parameter or its environment variable)" }
if ($Item -notmatch '^item:StationGodMCP/\S+$') { Refuse "-Item must be item:StationGodMCP/<id> (the prefix is required), got '$Item'" }
if ($Pipe -eq 'StationGodMCP') { Refuse 'the live pipe StationGodMCP' }
$clientRun = Join-Path $RigVM 'vm-client-run.ps1'
if (-not (Test-Path $clientRun)) { Refuse "no vm-client-run.ps1 in $RigVM" }
foreach ($p in @($Mod, $World, $Hub, $PythonZip) + @($SettingFrom | ? { $_ })) { if (-not (Test-Path $p)) { Refuse "missing $p" } }
if (-not ((Test-Path "$Mod\About\About.xml") -and ((Get-Content -Raw "$Mod\About\About.xml") -match 'StationGod'))) { Refuse "$Mod is not a StationGod build" }
if (-not (Test-Path (Join-Path $Hub 'StationGodMCP.Server.exe')) -or -not (Test-Path (Join-Path $Hub 'hostfxr.dll'))) { Refuse "$Hub is not a self-contained hub publish" }

$ctxFile = Join-Path ([IO.Path]::GetTempPath()) "sg-pictures-$PID.json"
[ordered]@{ pipe = $Pipe; expectedMin = $ExpectedMinutes; repo = $repo; here = $here; hub = $Hub; pythonZip = $PythonZip
    frames = [bool] $FrameReads; keyguard = [bool] $KeyGuard; itemChecks = [bool] $ItemChecks; slotChecks = [bool] $SlotChecks; needsChecks = [bool] $NeedsChecks; standChecks = [bool] $StandChecks; repoAt = (& git -C $repo rev-parse --short HEAD 2>$null) } | ConvertTo-Json | Set-Content -Encoding utf8BOM $ctxFile
$env:SG_PIC_CONTEXT = $ctxFile

$pipeRe = [regex]::Escape($Pipe) -replace '\\', '\\'
$phases = '{"bepinex":"Chainloader startup complete","stationgod":"Pipe name: ' + $pipeRe + '"}'
$bepCfg = '{"net.xceled.stationeers.stationgodmcp.cfg":"[Pipe]\r\n\r\nName = ' + $Pipe + '\r\n\r\n[Pictures]\r\n\r\nFolder = {out}\\shots\r\n\r\n[Agents]\r\n\r\nAgents may press switches and click windows = true\r\n\r\n[Rig]\r\n\r\nMaxFps = ' + $MaxFps + '\r\n"}'
$runArgs = @{
    Mod = 'sg-camera-shot'; Owner = $Owner; Mods = @(@($Mod) + $WithMods); RigVMPin = $RigVMCommit; LockWaitMinutes = $LockWaitMinutes
    Save = $World; GameArgs = '-load {savename}'
    PhasesJson = $phases; DoneGlob = '{out}\done-*'; Require = @('stationgod'); BepCfgJson = $bepCfg
    PreLaunch = "$here\vm\prelaunch.ps1"; OnPoll = "$here\vm\onpoll.ps1"; Judge = "$here\vm\judge.ps1"
    OnEnd = "$here\vm\onend.ps1"
    Item = $Item; ExpectedMinutes = [int][math]::Ceiling($ExpectedMinutes)
    CheckScripts = @("$here\vm", "$here\shots.py", "$here\judge_shots.py", "$here\keyguard_check.py", "$here\item_check.py", "$here\slot_check.py", "$here\needs_check.py", "$here\stand_check.py", (Join-Path (Split-Path $here) 'silo-rig\sgcall.py'))
    TimeoutSeconds = $TimeoutSeconds; StallSeconds = $PhaseSeconds
    WatchLogs = @('{res}\logs\shots.log')
    IgnoreErrorRegex = 'StationGodMCP\.LatticeLink|Lattice\.Api'
    PhaseLimitJson = '{"bepinex":' + $PhaseSeconds + ',"stationgod":' + $PhaseSeconds + '}'
}
if ($SettingFrom) { $runArgs.SettingFrom = $SettingFrom }
foreach ($pair in @(@('Why', $Why), @('WhyNote', $WhyNote), @('Prev', $Prev))) { if ($pair[1]) { $runArgs[$pair[0]] = $pair[1] } }
# RigVM runs in its own pwsh child process (Invoke-RigVMEntry), so its exit ends that child, not this script.
try { $code = Invoke-RigVMEntry -Script $clientRun -Arguments $runArgs } finally { Remove-Item $ctxFile -Force -ErrorAction SilentlyContinue }
exit $code
