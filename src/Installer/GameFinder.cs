using System;
using System.Collections.Generic;
using System.IO;
#if NET472
using System.Security;
using Microsoft.Win32;
#endif
using System.Text.RegularExpressions;

namespace CupheadUnlockFPS.Installer
{
    /// Looks for Cuphead beside the program and in the Steam libraries.
    static class GameFinder
    {
        public static string Find()
        {
            foreach (string folder in Candidates())
                if (Mod.IsGameFolder(folder)) return Path.GetFullPath(folder);
            return null;
        }

        private static IEnumerable<string> Candidates()
        {
            for (DirectoryInfo d = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); d != null; d = d.Parent)
                yield return d.FullName;
            foreach (string library in SteamLibraries())
                yield return Path.Combine(library, "steamapps", "common", "Cuphead");
        }

        private static IEnumerable<string> SteamLibraries()
        {
            foreach (string steam in SteamFolders())
            {
                if (steam == null) continue;
                yield return steam;
                foreach (Match match in Regex.Matches(LibraryList(steam), "\"path\"\\s+\"([^\"]+)\""))
                    yield return match.Groups[1].Value.Replace(@"\\", @"\");
            }
        }

        private static string LibraryList(string steam)
        {
            try { return File.ReadAllText(Path.Combine(steam, "steamapps", "libraryfolders.vdf")); }
            catch (IOException) { return ""; }
            catch (UnauthorizedAccessException) { return ""; }
        }

#if NET472
        private static IEnumerable<string> SteamFolders()
        {
            string steam = null;
            try { steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string; }
            catch (IOException) { }
            catch (SecurityException) { }
            yield return steam;
        }
#else
        private static IEnumerable<string> SteamFolders()
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            yield return Path.Combine(home, ".local/share/Steam");
            yield return Path.Combine(home, ".steam/steam");
            yield return Path.Combine(home, ".var/app/com.valvesoftware.Steam/.local/share/Steam");
            yield return Path.Combine(home, "snap/steam/common/.local/share/Steam");
        }
#endif
    }
}
