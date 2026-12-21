#if !NET472
using System;
using System.Text;

namespace CupheadUnlockFPS.Installer
{
    /// Text menu for Linux and Steam Deck.
    static class ConsoleMenu
    {
        public static int Run()
        {
            Console.WriteLine("Cuphead Unlock FPS\n");
            string folder = GameFinder.Find();
            while (folder == null)
            {
                Console.WriteLine(UiText.NotFound);
                Console.Write(UiText.AskFolder);
                string typed = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(typed)) return 1;
                typed = typed.Trim().Trim('\'', '"');
                if (Mod.IsGameFolder(typed)) folder = typed;
            }

            Console.WriteLine(UiText.Folder + ": " + folder);
            Mod mod = new Mod(folder);
            try
            {
                bool installed = mod.State() == ModState.Installed;
                Console.WriteLine((installed ? UiText.StateInstalled : UiText.StateOriginal) + "\n");
                Console.WriteLine("1. " + (installed ? UiText.Reinstall : UiText.Install));
                if (installed) Console.WriteLine("2. " + UiText.Uninstall);
                Console.WriteLine("3. " + UiText.Licenses);
                Console.WriteLine("0. " + UiText.Exit + "\n");
                Console.Write(UiText.Choose);
                switch ((Console.ReadLine() ?? "").Trim())
                {
                    case "1":
                        Console.WriteLine(UiText.Working);
                        mod.Install();
                        Console.WriteLine(UiText.Installed);
                        break;
                    case "2":
                        if (!installed) break;
                        mod.Uninstall();
                        Console.WriteLine(UiText.Removed);
                        break;
                    case "3":
                        Console.WriteLine(Encoding.UTF8.GetString(Program.Resource("Notices")));
                        break;
                }
                return 0;
            }
            catch (ModException e)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
        }
    }
}
#endif
