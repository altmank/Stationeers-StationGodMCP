"""What build.ps1 checks before it builds, for a machine without PowerShell; run from the repo's root.

    python3 -I tools/tests/check_package.py              one version in five places, the Workshop's limits, line endings
    python3 -I tools/tests/check_package.py --version    also: the package is whole and the version is written up

The second is for the check before a version is made. Exit 0: all of it holds.
"""
import json
import re
import subprocess
import sys
import xml.etree.ElementTree as ET

LIMIT = 8000            # characters; the Workshop refuses a description or a change note as long as this
VERSIONS = {
    'StationGodMCP.csproj': r'<Version>([^<]+)</Version>',
    'src/StationGodMCP.Mod/StationGodMod.cs': r'const string Version = "([^"]+)"',
    'About/About.xml': r'<Version>([^<]+)</Version>',
    'src/StationGodMCP.Server/StationGodMCP.Server.csproj': r'<Version>([^<]+)</Version>',
    'src/StationGodMCP.Server/Program.cs': r'ServerVersion = "([^"]+)"',
}
SIDECARS = ('StationGodMCP.Server-portable.zip', 'StationGodMCP.Server-win-x64.zip')
faults = []


def need(holds, says):
    print(('ok    ' if holds else 'FAIL  ') + says)
    if not holds:
        faults.append(says)


def text(path):
    with open(path, encoding='utf-8-sig') as file:
        return file.read()


found = {path: (re.search(pattern, text(path)) or [None, None])[1] for path, pattern in VERSIONS.items()}
version = found['StationGodMCP.csproj']
need(version and set(found.values()) == {version}, f'one version in five places: {found}')

about = ET.fromstring(text('About/About.xml'))
for tag in ('Description', 'ChangeLog'):
    length = len(about.findtext(tag) or '')
    need(0 < length < LIMIT, f'About.xml {tag}: {length} characters, under {LIMIT}')

# The PDB holds each source file's hash and lint-rules.json is built in: other line endings give another DLL (P47).
wrong = []
listed = subprocess.run(['git', 'ls-files', '--eol'], capture_output=True, text=True)
lines = listed.stdout.splitlines() if listed.returncode == 0 else []
need(lines, f'git lists the files whose line endings are looked at: {len(lines)} {listed.stderr.strip()}')
for line in lines:
    kind, _, path = line.partition('\t')
    here = re.search(r'\bw/(\S+)', kind)
    if here and (re.search(r'\beol=lf\b', kind) and here[1] in ('crlf', 'mixed')
                 or re.search(r'\beol=crlf\b', kind) and here[1] in ('lf', 'mixed')):
        wrong.append(path)
need(lines and not wrong, f'line endings are what .gitattributes asks for {wrong[:10] or ""}')

if '--version' in sys.argv[1:]:
    packed = {entry['to'] for entry in json.loads(text('modsystem.json'))['package']}
    for name in SIDECARS:
        need(f'Sidecar/{name}' in packed, f'the package has Sidecar/{name}, which the install guide sends players to')
    need(re.search(rf'(?m)^## {re.escape(version)}$', text('CHANGELOG.md')), f'CHANGELOG.md has a section {version}')
    need(re.search(rf'(?m)^v{re.escape(version)}$', about.findtext('ChangeLog') or ''), f'the change note has v{version}')

print(f'{len(faults)} fault(s)' if faults else 'all of it holds')
sys.exit(1 if faults else 0)
