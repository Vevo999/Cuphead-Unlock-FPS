using System;
#if NET472
using System.Globalization;
#endif

namespace CupheadUnlockFPS.Installer
{
    /// Interface text: Portuguese on Portuguese systems, English elsewhere.
    static class UiText
    {
        private static readonly bool pt = Language().StartsWith("pt", StringComparison.OrdinalIgnoreCase);

        private static string Language()
        {
#if NET472
            return CultureInfo.CurrentUICulture.Name;
#else
            foreach (string name in new[] { "LC_ALL", "LC_MESSAGES", "LANG" })
            {
                string value = Environment.GetEnvironmentVariable(name);
                if (!string.IsNullOrEmpty(value)) return value;
            }
            return "";
#endif
        }

        private static string L(string english, string portuguese) { return pt ? portuguese : english; }

#if ULTRAWIDE
        public const string Title = "Cuphead Unlock FPS Ultrawide";
#else
        public const string Title = "Cuphead Unlock FPS";
#endif
        public static readonly string Folder = L("Cuphead folder", "Pasta do Cuphead");
        public static readonly string Browse = L("Change...", "Alterar...");
        public static readonly string Install = L("Install mod", "Instalar mod");
        public static readonly string Reinstall = L("Install again", "Instalar de novo");
        public static readonly string Uninstall = L("Remove mod", "Remover mod");
        public static readonly string Licenses = L("Credits and licenses", "Créditos e licenças");
        public static readonly string Working = L("Working. This can take a minute...", "Trabalhando. Isso pode levar um minuto...");
        public static readonly string StateOriginal = L("The mod is not installed.", "O mod não está instalado.");
        public static readonly string StateInstalled = L("The mod is installed.", "O mod está instalado.");
        public static readonly string Installed = L("Done! Open Cuphead normally.", "Pronto! Abra o Cuphead normalmente.");
        public static readonly string Removed = L("Mod removed. The original file is back.", "Mod removido. O arquivo original voltou.");
        public static readonly string PickFolder = L("Choose the folder that contains Cuphead.exe", "Escolha a pasta que contém o Cuphead.exe");
        public static readonly string NotFound = L("Cuphead was not found. Choose the folder that contains Cuphead.exe.",
            "O Cuphead não foi encontrado. Escolha a pasta que contém o Cuphead.exe.");
        public static readonly string InUse = L("The game file could not be changed. Close Cuphead and try again.",
            "Não foi possível alterar o arquivo do jogo. Feche o Cuphead e tente de novo.");
#if NET472
        public static readonly string NoAccess = L("Windows denied access to the game folder. Close Cuphead, right-click this program and choose Run as administrator.",
            "O Windows negou acesso à pasta do jogo. Feche o Cuphead, clique com o botão direito neste programa e escolha Executar como administrador.");
#else
        public static readonly string NoAccess = L("This user cannot write to the game folder. Check its permissions and try again.",
            "Este usuário não pode gravar na pasta do jogo. Confira as permissões e tente de novo.");
        public static readonly string AskFolder = L("Type the full path of the folder that contains Cuphead.exe: ", "Digite o caminho completo da pasta que contém o Cuphead.exe: ");
        public static readonly string Choose = L("Choose an option: ", "Escolha uma opção: ");
        public static readonly string Exit = L("Exit", "Sair");
#endif
        public static readonly string Unsupported = L("This game version is not supported, or its file was changed by another mod. Nothing was changed.",
            "Esta versão do jogo não é compatível, ou o arquivo dela foi alterado por outro mod. Nada foi modificado.");
        public static readonly string NoBackup = L("The original file backup is missing. In Steam, use Properties > Installed Files > Verify integrity of game files, then try again.",
            "A cópia do arquivo original não foi encontrada. Na Steam, use Propriedades > Arquivos instalados > Verificar integridade dos arquivos do jogo e tente de novo.");
    }
}
