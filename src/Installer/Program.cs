using System;
using System.IO;
using System.Reflection;
#if NET472
using System.Windows.Forms;
#endif

namespace CupheadUnlockFPS.Installer
{
    static class Program
    {
        /// No arguments: opens the window on Windows, or a menu in the terminal on Linux.
        /// "--install [folder]" or "--uninstall [folder]": runs without a window; exit code 0 means success.
        [STAThread]
        private static int Main(string[] args)
        {
#if NET472
            AppDomain.CurrentDomain.AssemblyResolve += LoadEmbedded;
            if (args.Length > 0) return Run(args);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
#else
            return args.Length > 0 ? Run(args) : ConsoleMenu.Run();
#endif
        }

        private static int Run(string[] args)
        {
            try
            {
                string folder = args.Length > 1 ? args[1] : GameFinder.Find();
                if (folder == null) throw new ModException(UiText.NotFound);
                Mod mod = new Mod(folder);
                if (args[0] == "--install") mod.Install();
                else if (args[0] == "--uninstall") mod.Uninstall();
                else throw new ModException("--install [folder] | --uninstall [folder]");
                return 0;
            }
            catch (ModException e)
            {
                Console.Error.WriteLine(e.InnerException == null ? e.Message : e.ToString());
                return 1;
            }
        }

#if NET472
        private static Assembly LoadEmbedded(object sender, ResolveEventArgs args)
        {
            byte[] data = Resource(new AssemblyName(args.Name).Name + ".dll");
            return data == null ? null : Assembly.Load(data);
        }
#endif

        public static byte[] Resource(string name)
        {
            using (Stream stream = typeof(Program).Assembly.GetManifestResourceStream(name))
            {
                if (stream == null) return null;
                using (MemoryStream copy = new MemoryStream())
                {
                    stream.CopyTo(copy);
                    return copy.ToArray();
                }
            }
        }
    }
}
