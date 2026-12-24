"""What build.ps1 checks before it builds, for a machine without PowerShell; run from the repo's root.

    python3 -I tools/tests/check_package.py              one version in five places, the Workshop's limits, line endings
    python3 -I tools/tests/check_package.py --version    also: the package is whole and the version is written up

The second is for the check before a version is made. Exit 0: all of it holds.
"""
import json
import os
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


def line_endings_by_git():
    """(what .gitattributes asks for, what the file has, its path) of every file git knows."""
    listed = subprocess.run(['git', 'ls-files', '--eol'], capture_output=True, text=True)
    lines = []
    for line in listed.stdout.splitlines() if listed.returncode == 0 else []:
        kind, _, path = line.partition('\t')
        asked, here = re.search(r'\beol=(lf|crlf)\b', kind), re.search(r'\bw/(\S+)', kind)
        lines.append((asked and asked[1], here and here[1], path))
    return lines, f'files git lists to look at their line endings {listed.stderr.strip()}'.strip()


def line_endings_by_hand():
    """The same for a tree without .git (ModSystem checks one): every file but bin, obj and what .gitignore names."""
    ignores, attributes, lines = [], [], []
    for folder, folders, names in os.walk('.'):
        at = '' if folder == '.' else folder[2:].replace(os.sep, '/') + '/'
        for name, rules in (('.gitignore', ignores), ('.gitattributes', attributes)):
            if name in names:
                rules += [(pattern_of(at, line.split()[0]), line) for line in text(at + name).splitlines()
                          if line.strip() and not line.startswith('#')]
        folders[:] = [name for name in folders
                      if name not in ('bin', 'obj', '.git') and not ignored(ignores, at + name, True)]
        lines += [(asked_of(attributes, at + name), ending_of(at + name), at + name) for name in names
                  if not ignored(ignores, at + name, False) and not os.path.islink(at + name)]
    return lines, 'no .git here; files found to look at their line endings'


def pattern_of(at, pattern):
    """A pattern of a rule file in the folder at: with a / inside it starts there, else it holds anywhere below."""
    pattern = pattern.lstrip('!')
    signs = {'**/': '(?:.*/)?', '**': '.*', '*': '[^/]*', '?': '[^/]'}
    body = ''.join(signs.get(part, re.escape(part)) for part in re.split(r'(\*\*/|\*\*|\*|\?)', pattern.strip('/')))
    return re.compile(re.escape(at) + ('' if '/' in pattern.rstrip('/') else '(?:.*/)?') + body)


def ignored(rules, path, is_folder):
    """The last line that names it decides; one that ends with / names folders only."""
    named = [line for pattern, line in rules
             if (is_folder or not line.rstrip().endswith('/')) and pattern.fullmatch(path)]
    return bool(named) and not named[-1].startswith('!')


def asked_of(rules, path):
    is_text, asked = True, None
    for pattern, line in rules:
        for word in line.split()[1:] if pattern.fullmatch(path) else []:
            if word in ('binary', '-text'):
                is_text = False
            elif word.partition('=')[0] == 'text':
                is_text = True
            elif word.startswith('eol='):
                asked = word[4:]
    return asked if is_text else None


def ending_of(path):
    with open(path, 'rb') as file:
        content = file.read()
    windows = content.count(b'\r\n')
    unix = content.count(b'\n') - windows
    if b'\0' in content:
        return '-text'
    return 'mixed' if windows and unix else 'crlf' if windows else 'lf' if unix else 'none'


found = {path: (re.search(pattern, text(path)) or [None, None])[1] for path, pattern in VERSIONS.items()}
version = found['StationGodMCP.csproj']
need(version and set(found.values()) == {version}, f'one version in five places: {found}')

about = ET.fromstring(text('About/About.xml'))
for tag in ('Description', 'ChangeLog'):
    length = len(about.findtext(tag) or '')
    need(0 < length < LIMIT, f'About.xml {tag}: {length} characters, under {LIMIT}')

# The PDB holds each source file's hash and lint-rules.json is built in: other line endings give another DLL (P47).
wrong = []
lines, says = line_endings_by_git() if os.path.exists('.git') else line_endings_by_hand()
need(lines, f'{says}: {len(lines)}')
for asked, here, path in lines:
    if asked == 'lf' and here in ('crlf', 'mixed') or asked == 'crlf' and here in ('lf', 'mixed'):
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
