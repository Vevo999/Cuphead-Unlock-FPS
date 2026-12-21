using System;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CupheadUnlockFPS.Installer
{
    class MainForm : Form
    {
        private readonly TextBox folder = new TextBox { ReadOnly = true, Dock = DockStyle.Fill, TabStop = false };
        private readonly Button browse = new Button { Text = UiText.Browse, AutoSize = true };
        private readonly Label status = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Button install = new Button { Text = UiText.Install, Dock = DockStyle.Fill };
        private readonly Button uninstall = new Button { Text = UiText.Uninstall, Dock = DockStyle.Fill };
        private readonly ProgressBar progress = new ProgressBar { Style = ProgressBarStyle.Marquee, Dock = DockStyle.Fill, Visible = false };

        private Mod mod;
        private bool busy;

        public MainForm()
        {
            base.Text = "Cuphead Unlock FPS";
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Font;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(480, 250);
            Padding = new Padding(12);

            LinkLabel licenses = new LinkLabel { Text = UiText.Licenses, AutoSize = true, Anchor = AnchorStyles.Right };
            TableLayoutPanel grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel path = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, Margin = Padding.Empty };
            path.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            path.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            path.Controls.Add(folder, 0, 0);
            path.Controls.Add(browse, 1, 0);

            grid.Controls.Add(new Label { Text = UiText.Folder, AutoSize = true }, 0, 0);
            grid.Controls.Add(path, 0, 1);
            grid.Controls.Add(status, 0, 2);
            grid.Controls.Add(progress, 0, 3);
            grid.Controls.Add(install, 0, 4);
            grid.Controls.Add(uninstall, 1, 4);
            grid.Controls.Add(licenses, 1, 5);
            grid.SetColumnSpan(path, 2);
            grid.SetColumnSpan(status, 2);
            grid.SetColumnSpan(progress, 2);
            Controls.Add(grid);

            browse.Click += delegate { Browse(); };
            install.Click += delegate { Work(m => m.Install(), UiText.Installed); };
            uninstall.Click += delegate { Work(m => m.Uninstall(), UiText.Removed); };
            licenses.LinkClicked += delegate { ShowLicenses(); };
            Shown += delegate { Select(GameFinder.Find()); };
            FormClosing += (s, e) => e.Cancel = busy;
        }

        private void Browse()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog { Description = UiText.PickFolder, ShowNewFolderButton = false })
                if (dialog.ShowDialog(this) == DialogResult.OK) Select(dialog.SelectedPath);
        }

        private void Select(string gameFolder)
        {
            mod = Mod.IsGameFolder(gameFolder) ? new Mod(gameFolder) : null;
            folder.Text = gameFolder ?? "";
            Refresh(null);
        }

        /// Shows the current state, or the given message instead of it.
        private void Refresh(string message)
        {
            ModState state = ModState.NotFound;
            try
            {
                if (mod != null) state = mod.State();
            }
            catch (ModException e)
            {
                message = e.Message;
            }
            install.Enabled = state != ModState.NotFound;
            install.Text = state == ModState.Installed ? UiText.Reinstall : UiText.Install;
            uninstall.Enabled = state == ModState.Installed;
            status.Text = message ?? (state == ModState.NotFound ? UiText.NotFound
                : state == ModState.Installed ? UiText.StateInstalled : UiText.StateOriginal);
        }

        private async void Work(Action<Mod> action, string success)
        {
            busy = true;
            browse.Enabled = install.Enabled = uninstall.Enabled = false;
            progress.Visible = true;
            status.Text = UiText.Working;
            string message = success;
            try
            {
                await Task.Run(() => action(mod));
            }
            catch (Exception e)
            {
                message = e is ModException ? e.Message : e.ToString();
                MessageBox.Show(this, message, base.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                message = null;
            }
            busy = false;
            progress.Visible = false;
            browse.Enabled = true;
            Refresh(message);
        }

        private void ShowLicenses()
        {
            using (Form window = new Form { Text = UiText.Licenses, ClientSize = new Size(620, 440), StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false })
            {
                string notices = Encoding.UTF8.GetString(Program.Resource("Notices")).Replace("\r", "").Replace("\n", "\r\n");
                TextBox box = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Text = notices };
                box.Select(0, 0);
                window.Controls.Add(box);
                window.ShowDialog(this);
            }
        }
    }
}
