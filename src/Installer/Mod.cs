using System;
using System.IO;
using ILRepacking;

namespace CupheadUnlockFPS.Installer
{
    enum ModState { NotFound, Original, Installed }

    /// An error whose message is meant for the player.
    class ModException : Exception
    {
        public ModException(string message, Exception inner = null) : base(message, inner) { }
    }

    class QuietLogger : ILogger
    {
        public bool ShouldLogVerbose { get; set; }
        public void Error(string message) { }
        public void Warn(string message) { }
        public void Info(string message) { }
        public void Verbose(string message) { }
    }

    /// Installs and removes the mod in one game folder.
    class Mod
    {
        private const string DllName = "Assembly-CSharp.dll";

        private readonly string managed;
        private readonly string dll;
        private readonly string backup;

        public Mod(string gameFolder)
        {
            managed = Path.Combine(gameFolder, "Cuphead_Data", "Managed");
            dll = Path.Combine(managed, DllName);
            backup = dll + ".bak";
        }

        public static bool IsGameFolder(string folder)
        {
            return !string.IsNullOrEmpty(folder) && File.Exists(Path.Combine(folder, "Cuphead_Data", "Managed", DllName));
        }

        public ModState State()
        {
            if (!File.Exists(dll)) return ModState.NotFound;
            return Guard(() => Patcher.IsPatched(dll) ? ModState.Installed : ModState.Original);
        }

        public void Install()
        {
            Guard(() =>
            {
                RequireGame();
                bool installed = Patcher.IsPatched(dll);
                if (installed) RequireBackup();

                string temp = Path.Combine(Path.GetTempPath(), "CupheadUnlockFPS-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(temp);
                try
                {
                    string built = Build(installed ? backup : dll, temp);
                    if (!installed) MakeBackup();
                    Replace(built);
                }
                finally
                {
                    try { Directory.Delete(temp, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                }
                return true;
            });
        }

        public void Uninstall()
        {
            Guard(() =>
            {
                RequireGame();
                if (!Patcher.IsPatched(dll)) return false;
                RequireBackup();
                Replace(backup);
                File.Delete(backup);
                return true;
            });
        }

        private string Build(string original, string temp)
        {
            // ILRepack finds the game's other assemblies through SearchDirectories.
            string input = Path.Combine(temp, DllName);
            string helper = Path.Combine(temp, "CupheadFps.dll");
            string merged = Path.Combine(temp, "merged", DllName);
            string output = Path.Combine(temp, "out", DllName);
            Directory.CreateDirectory(Path.GetDirectoryName(merged));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.Copy(original, input);
            File.WriteAllBytes(helper, Program.Resource("CupheadFps.dll"));
            try
            {
                new ILRepack(new RepackOptions
                {
                    InputAssemblies = new[] { input, helper },
                    SearchDirectories = new[] { managed },
                    OutputFile = merged,
                    DebugInfo = false
                }, new QuietLogger()).Repack();
                Patcher.Apply(managed, merged, output);
            }
            catch (Exception e) when (!(e is IOException) && !(e is UnauthorizedAccessException))
            {
                throw new ModException(UiText.Unsupported, e);
            }
            return output;
        }

        private void MakeBackup()
        {
            // An older backup may come from another game version, so it is kept under a new name.
            if (File.Exists(backup) && !SameContent(backup, dll))
                File.Move(backup, backup + "." + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            File.Copy(dll, backup, true);
        }

        private void Replace(string source)
        {
            // Copy first, then swap, so an interrupted copy never leaves a broken game file.
            string staged = dll + ".new";
            File.Copy(source, staged, true);
            try
            {
                File.Replace(staged, dll, null);
            }
            catch
            {
                File.Delete(staged);
                throw;
            }
        }

        private void RequireGame()
        {
            if (!File.Exists(dll)) throw new ModException(UiText.NotFound);
        }

        private void RequireBackup()
        {
            if (!File.Exists(backup) || Patcher.IsPatched(backup)) throw new ModException(UiText.NoBackup);
        }

        private static bool SameContent(string a, string b)
        {
            byte[] x = File.ReadAllBytes(a), y = File.ReadAllBytes(b);
            if (x.Length != y.Length) return false;
            for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) return false;
            return true;
        }

        private static T Guard<T>(Func<T> action)
        {
            try { return action(); }
            catch (UnauthorizedAccessException e) { throw new ModException(UiText.NoAccess, e); }
            catch (IOException e) { throw new ModException(UiText.InUse + "\n\n" + e.Message, e); }
            catch (BadImageFormatException e) { throw new ModException(UiText.Unsupported, e); }
        }
    }
}
