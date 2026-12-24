"""tools/tests/check_package.py looks at the same line endings in a git checkout and in a copy without .git."""
import pathlib
import shutil
import subprocess
import sys
import tempfile
import unittest

REPO = pathlib.Path(__file__).resolve().parents[3]
CHECK = pathlib.Path("tools", "tests", "check_package.py")
NEEDED = ("StationGodMCP.csproj", "About/About.xml", "src/StationGodMCP.Mod/StationGodMod.cs",
          "src/StationGodMCP.Server/StationGodMCP.Server.csproj", "src/StationGodMCP.Server/Program.cs",
          ".gitattributes", ".gitignore", "clients/python/.gitattributes")
WINDOWS = b"one\r\ntwo\r\n"
WRONG = ("src/Wrong.cs", "catalogue/deep/wrong.txt", "clients/python/stationgod/_methods.py")
NOT_ASKED = ("notes.md", "bin/Built.cs", "src/obj/Built.cs", "release/Left.cs")


class PackageCheckTests(unittest.TestCase):
    def test_line_endings_are_judged_alike_with_git_and_without(self):
        for way in ("without git", "with git"):
            with self.subTest(way), tempfile.TemporaryDirectory() as made:
                tree = pathlib.Path(made)
                for name in NEEDED:
                    self.write(tree, name, (REPO / name).read_bytes().replace(b"\r\n", b"\n"))
                if way == "with git":
                    if not shutil.which("git"):
                        self.skipTest("no git on this machine")
                    self.git(tree, "init", "-q")
                    code, said = self.check(tree)
                    self.assertEqual(1, code, "git that lists no file is a fault: " + said)

                for name in NOT_ASKED:
                    self.write(tree, name, WINDOWS)
                self.write(tree, "picture.png", b"\0" + WINDOWS)
                code, said = self.check(tree, way)
                self.assertEqual(0, code, said)

                for name in WRONG:
                    self.write(tree, name, WINDOWS)
                self.write(tree, "src/Mixed.cs", b"one\r\ntwo\n")
                code, said = self.check(tree, way)
                self.assertEqual(1, code, said)
                for name in (*WRONG, "src/Mixed.cs"):
                    self.assertIn(repr(name), said)
                for name in (*NOT_ASKED, "picture.png"):
                    self.assertNotIn(name, said)

    @staticmethod
    def write(tree, name, content):
        path = tree / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(content)

    @staticmethod
    def git(tree, *words):
        subprocess.run(["git", "-c", "core.autocrlf=false", "-c", "core.safecrlf=false", *words], cwd=tree, check=True,
                       capture_output=True)

    def check(self, tree, way=""):
        if way == "with git":
            self.git(tree, "add", "-A")
        done = subprocess.run([sys.executable, "-I", str(REPO / CHECK)], cwd=tree, capture_output=True, text=True)
        return done.returncode, done.stdout + done.stderr


if __name__ == "__main__":
    unittest.main()
