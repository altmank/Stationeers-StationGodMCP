#nullable enable

using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StationGodMCP.Pure;

/// <summary>
/// The ghost board's file: read once when a world runs, written after changes. A file that did not read whole is put
/// aside (renamed) before the first write over it, so the ghosts it holds are not lost with it.
/// </summary>
internal sealed class GhostBoardFile
{
    /// <summary>The file whose last read failed or left something out, until it has been put aside.</summary>
    internal string? Unread { get; private set; }

    /// <summary>The board in the file; skipped counts the ghosts that did not read. Throws when it cannot be read.</summary>
    internal GhostBoard Read(string file, out int skipped)
    {
        Unread = file;
        JObject json = JObject.Parse(File.ReadAllText(file));
        GhostBoard board = GhostBoard.FromJson(json, out skipped);
        if (skipped == 0 && json["ghosts"] is JArray)
        {
            Unread = null;
        }

        return board;
    }

    /// <summary>
    /// Writes the board over the file (an empty one deletes it). A file that did not read whole is renamed first, and its
    /// new name returned; when that fails this throws and the file stays as it is.
    /// </summary>
    internal string? Write(string file, GhostBoard board)
    {
        string? kept = null;
        if (string.Equals(Unread, file, StringComparison.OrdinalIgnoreCase))
        {
            if (File.Exists(file))
            {
                kept = FreeName(file + ".unread-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
                File.Move(file, kept);
            }

            Unread = null;
        }

        if (board.Count == 0)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }

            return kept;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        string temporary = file + ".tmp";
        File.WriteAllText(temporary, board.ToJson().ToString(Formatting.Indented));
        if (File.Exists(file))
        {
            File.Delete(file);
        }

        File.Move(temporary, file);
        return kept;
    }

    private static string FreeName(string name)
    {
        string free = name;
        for (int number = 2; File.Exists(free); number++)
        {
            free = name + "-" + number.ToString(CultureInfo.InvariantCulture);
        }

        return free;
    }
}
