using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class AppUi
    {
        public static void Prepare(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormClosed += delegate
            {
                if (Application.OpenForms.Count == 0)
                    Application.Exit();
            };
        }

        public static void Open(Form current, Form next)
        {
            if (next == null)
                return;
            NavigateTo(current, delegate { return next; });
        }

        public static void NavigateTo(Form current, Func<Form> createForm)
        {
            if (createForm == null || current == null)
                return;
            Form next = null;
            try
            {
                next = createForm();
                if (next == null)
                    return;
                next.Show();
                current.Close();
            }
            catch (Exception ex)
            {
                if (next != null && !next.IsDisposed)
                    next.Dispose();
                current.Show();
                MessageBox.Show(current, "Could not open that page.\n" + ex.Message, "FitTrack",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static void Logout(IWin32Window owner)
        {
            DialogResult answer = MessageBox.Show(owner, "Log out of your account?", "Log out", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;
            UserAccount.SignOut();
            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog(owner) != DialogResult.OK)
                {
                    Application.Exit();
                    return;
                }
            }
            Form[] open = new Form[Application.OpenForms.Count];
            for (int i = 0; i < open.Length; i++)
                open[i] = Application.OpenForms[i];
            new Form1().Show();
            for (int i = 0; i < open.Length; i++)
            {
                if (open[i] != null && !open[i].IsDisposed)
                    open[i].Close();
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = FitTrackTheme.CardBg;
            grid.BorderStyle = BorderStyle.None;
            FitTrackTheme.StyleDataGrid(grid);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        public static void SendBack(params Control[] controls)
        {
            for (int i = 0; i < controls.Length; i++)
            {
                if (controls[i] != null)
                    controls[i].SendToBack();
            }
        }

        public static void BringFront(params Control[] controls)
        {
            for (int i = 0; i < controls.Length; i++)
            {
                if (controls[i] != null)
                    controls[i].BringToFront();
            }
        }

        public static void EnableAction(Button button)
        {
            if (button == null)
                return;
            button.Enabled = true;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>Puts sidebar background panels behind nav buttons (designer z-order).</summary>
        public static void LayerSidebar(Control sidebarBackground, params Control[] sidebarForeground)
        {
            if (sidebarBackground != null)
                sidebarBackground.SendToBack();
            if (sidebarForeground == null)
                return;
            for (int i = 0; i < sidebarForeground.Length; i++)
            {
                if (sidebarForeground[i] != null)
                    sidebarForeground[i].BringToFront();
            }
        }

        public static void SendChromeBack(params Control[] backgrounds)
        {
            for (int i = 0; i < backgrounds.Length; i++)
            {
                if (backgrounds[i] != null)
                    backgrounds[i].SendToBack();
            }
        }

        /// <summary>Small green links on the top bar (keeps sidebar clean like the original UI).</summary>
        public static void AddHeaderTools(Form form, Action refresh)
        {
            Panel bar = new Panel();
            bar.Height = 28;
            bar.BackColor = Color.FromArgb(248, 250, 252);
            if (FitTrackShell.ToolbarStrip != null)
            {
                bar.Parent = FitTrackShell.ToolbarStrip;
                bar.Dock = DockStyle.Fill;
            }
            else if (FitTrackShell.Header != null)
            {
                bar.Parent = FitTrackShell.Header;
                bar.Dock = DockStyle.Bottom;
                bar.Height = 28;
            }
            else
            {
                bar.Location = new Point(300, 14);
                bar.Size = new Size(560, 28);
                bar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                form.Controls.Add(bar);
            }

            string[] captions = new string[] { "Check In", "Crystal Report", "Backup", "Restore" };
            EventHandler[] actions = new EventHandler[] {
                delegate { DoCheckIn(form, refresh); },
                delegate { DoReport(form); },
                delegate { DoBackup(form); },
                delegate { DoRestore(form, refresh); }
            };

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.AutoSize = true;
            flow.WrapContents = false;
            flow.BackColor = bar.BackColor;
            flow.Anchor = AnchorStyles.None;
            bar.Controls.Add(flow);
            bar.Resize += delegate
            {
                flow.Location = new Point(Math.Max(0, (bar.Width - flow.Width) / 2), 4);
            };

            Font font = FitTrackTheme.FontToolbar;
            for (int i = 0; i < captions.Length; i++)
            {
                LinkLabel link = new LinkLabel();
                link.Text = captions[i];
                link.Font = font;
                link.LinkColor = FitTrackTheme.TextOnLight;
                link.ActiveLinkColor = FitTrackTheme.GoldDark;
                link.VisitedLinkColor = FitTrackTheme.Navy;
                link.LinkBehavior = LinkBehavior.HoverUnderline;
                link.BackColor = bar.BackColor;
                link.AutoSize = true;
                link.Margin = new Padding(8, 0, 8, 0);
                link.Cursor = Cursors.Hand;
                link.Click += actions[i];
                flow.Controls.Add(link);
                if (i < captions.Length - 1)
                {
                    Label sep = new Label();
                    sep.Text = "\u00b7";
                    sep.ForeColor = FitTrackTheme.TextMuted;
                    sep.BackColor = bar.BackColor;
                    sep.AutoSize = true;
                    sep.Font = font;
                    sep.Margin = new Padding(0, 2, 0, 0);
                    flow.Controls.Add(sep);
                }
            }
            flow.PerformLayout();
            flow.Location = new Point(Math.Max(0, (bar.Width - flow.Width) / 2), 4);
            bar.BringToFront();
        }

        public static void DoCheckIn(IWin32Window owner, Action refresh)
        {
            if (!UserAccount.RequireLogin(owner))
                return;
            if (Prompts.CheckIn(owner))
            {
                if (refresh != null)
                    refresh();
            }
        }

        public static void DoReport(IWin32Window owner)
        {
            if (!UserAccount.RequireLogin(owner))
                return;
            DataStore.Save();
            ReportForm report = new ReportForm();
            report.ShowDialog(owner);
        }

        public static void DoBackup(IWin32Window owner)
        {
            if (!UserAccount.RequireLogin(owner))
                return;
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Backup FitTrack data";
            dialog.Filter = "FitTrack backup (*.xml)|*.xml";
            dialog.FileName = "FitTrackBackup_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xml";
            if (dialog.ShowDialog(owner) != DialogResult.OK)
                return;
            try
            {
                DataStore.BackupTo(dialog.FileName);
                MessageBox.Show(owner, "Backup saved:\n" + dialog.FileName, "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Backup failed.\n" + ex.Message, "Backup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static void DoRestore(IWin32Window owner, Action refresh)
        {
            if (!UserAccount.RequireLogin(owner))
                return;
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Restore FitTrack data";
            dialog.Filter = "FitTrack backup (*.xml)|*.xml|All files (*.*)|*.*";
            if (dialog.ShowDialog(owner) != DialogResult.OK)
                return;

            string error;
            if (!DataStore.IsBackup(dialog.FileName, out error))
            {
                MessageBox.Show(owner, "Cannot use that file.\n" + error, "Restore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(owner, "Replace the current data with this backup?", "Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                DataStore.RestoreFrom(dialog.FileName);
                if (refresh != null)
                    refresh();
                MessageBox.Show(owner, "Data restored. Members, plans, payments, sessions, and check-ins are back.", "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Restore failed.\n" + ex.Message, "Restore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "?";
            string[] parts = name.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Substring(0, 1).ToUpper();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        public static int RowId(DataGridView grid)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Tag == null)
                return 0;
            return DataStore.ToInt(grid.CurrentRow.Tag);
        }
    }
}
