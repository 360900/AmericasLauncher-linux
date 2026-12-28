// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>Points saved text (launch option values, arguments) at a runner folder's new location.</summary>
internal static class FolderRelocation
{
    /// <summary>Replaces <paramref name="from"/> only where it is a whole folder, not the start of a longer name.</summary>
    public static string Rewrite(string value, string from, string to) =>
        Regex.Replace(value, Regex.Escape(from) + @"(?=$|[\\/""';\r\n])", _ => to, RegexOptions.IgnoreCase);

    /// <summary>As <see cref="Rewrite"/>, also for a path written with forward slashes or doubled backslashes.</summary>
    public static string RewriteAll(string value, string from, string to)
    {
        value = Rewrite(value, from, to);
        value = Rewrite(value, from.Replace('\\', '/'), to.Replace('\\', '/'));
        return Rewrite(value, from.Replace("\\", "\\\\"), to.Replace("\\", "\\\\"));
    }
}
