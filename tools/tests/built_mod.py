"""The tests that read the built StationGodMCP.dll: every game member it names is in this game, and none of its classes
has a field, base type or interface of Lattice's, which would stop it from loading without Lattice. It is read, not loaded.

    python3 -I tools/tests/built_mod.py <StationGodMCP.dll> <what dotnet test takes...>

Run by themselves those tests pass without a DLL to read, so this names it (SG_MOD_DLL) and fails when it is not there.
The game is found by STATIONEERS_DIR.
"""
import os
import subprocess
import sys

dll = os.path.abspath(sys.argv[1])
if not os.path.isfile(dll):
    sys.exit(f'no built mod at {dll}: build StationGodMCP.csproj with -p:StationGodPackage=true first')
wanted = 'FullyQualifiedName~GameCallsTests|FullyQualifiedName~LatticeFieldsTests'
sys.exit(subprocess.run(['dotnet', 'test', *sys.argv[2:], '--filter', wanted], env={**os.environ, 'SG_MOD_DLL': dll}).returncode)
