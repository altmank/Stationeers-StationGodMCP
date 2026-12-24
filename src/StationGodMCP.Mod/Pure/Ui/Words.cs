#nullable enable

using System;
using System.Collections.Generic;

namespace StationGodMCP.Pure.Ui;

/// <summary>
/// The words of "Save As", "_saveAsButton", "exit_game" or "UIQuit": one ends at a sign, where a capital starts the
/// next, and where capitals run into a word of their own (UI|Quit, QUIT|Button). What only says that it is a button is
/// left off a word (quitbtn).
/// </summary>
internal static class Words
{
    private static readonly string[] Trims = { "button", "btn", "ui" };

    internal static bool Any(string text, HashSet<string> wanted)
    {
        int start = 0;
        for (int index = 0; index <= text.Length; index++)
        {
            bool end = index == text.Length || !char.IsLetter(text[index]);
            bool next = !end && index > start && char.IsUpper(text[index]) &&
                        (!char.IsUpper(text[index - 1]) || (index + 1 < text.Length && char.IsLower(text[index + 1])));
            if (!end && !next)
            {
                continue;
            }

            if (index > start && Is(text.Substring(start, index - start), wanted))
            {
                return true;
            }

            start = end ? index + 1 : index;
        }

        return false;
    }

    private static bool Is(string word, HashSet<string> wanted)
    {
        if (wanted.Contains(word))
        {
            return true;
        }

        foreach (string trim in Trims)
        {
            if ((word.StartsWith(trim, StringComparison.OrdinalIgnoreCase) && wanted.Contains(word.Substring(trim.Length))) ||
                (word.EndsWith(trim, StringComparison.OrdinalIgnoreCase) &&
                 wanted.Contains(word.Substring(0, word.Length - trim.Length))))
            {
                return true;
            }
        }

        return false;
    }
}
