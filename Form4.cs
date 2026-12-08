using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FitTrackTPS
{
    public partial class Form4 : Form
    {
        bool filterDay;

        public Form4()
        {
            InitializeComponent();
            AppUi.Prepare(this);
            Text = "FitTrack - Trainer Sessions";
            monthCalendar1.MaxSelectionCount = 1;

            FitTrackShell.Apply(this, FitTrackPage.Sessions, panelSidebar, null, panelTopBar, lblBrand,
                lblWelcomeAdmin, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackNav.Wire(this, FitTrackPage.Sessions, panelSidebar, null, panelTopBar, lblBrand,
                btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackTheme.StyleGroupCardFlush(groupBoxUpcomingSessions);
            FitTrackShell.StylePageHero(panel3, "TRAINER SESSIONS", "Schedule and track");
            HideLegacySessionsChrome();

            AppUi.StyleGrid(dgvSessions);
            btnAddSession.Click += delegate { AddSession(); };
            btnShowAllSessions.Click += delegate
            {
                filterDay = false;
                LoadSessions();
            };

            label5.Text = "Upcoming sessions";

            FitTrackShell.BindLayout(this, delegate
            {
                FitTrackShell.LayoutSessionsPage(this, panel3, groupBoxUpcomingSessions, monthCalendar1,
                    dgvSessions, btnAddSession, btnShowAllSessions, label5, label13);
                HideLegacySessionsChrome();
                FitTrackShell.HideDecorIconPanels(this);
            });

            AppUi.EnableAction(btnAddSession);
            AppUi.EnableAction(btnShowAllSessions);
            AppUi.SendChromeBack(panelTopBar);
            AppUi.AddHeaderTools(this, new Action(LoadSessions));
            lblWelcomeAdmin.BringToFront();

            monthCalendar1.DateSelected += delegate
            {
                filterDay = true;
                LoadSessions();
            };
            dgvSessions.CellDoubleClick += delegate { EditSession(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem editItem = new ToolStripMenuItem("Edit");
            editItem.Click += delegate { EditSession(); };
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += delegate { DeleteSession(); };
            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);
            dgvSessions.ContextMenuStrip = menu;

            LoadSessions();
        }

        void HideLegacySessionsChrome()
        {
            if (label4 != null)
                label4.Visible = false;
            Control[] hide = new Control[] { panel1, panel2, panel5, panel8, panel9 };
            foreach (Control c in hide)
            {
                if (c != null)
                    c.Visible = false;
            }
        }

        void LoadSessions()
        {
            string filter = "";
            if (filterDay)
            {
                DateTime day = monthCalendar1.SelectionStart.Date;
                string start = DataStore.DT(day);
                string end = DataStore.DT(day.AddDays(1));
                filter = "SessionWhen >= '" + start + "' AND SessionWhen < '" + end + "'";
                label5.Text = "Sessions on " + day.ToString("MMM dd, yyyy");
            }
            else
            {
                label5.Text = "Upcoming sessions";
            }

            dgvSessions.Rows.Clear();
            DataRow[] rows = DataStore.Sessions.Select(filter, "SessionWhen");
            foreach (DataRow row in rows)
            {
                int index = dgvSessions.Rows.Add(
                    Convert.ToString(row["MemberName"]),
                    Convert.ToString(row["Trainer"]),
                    DataStore.ShowDateTime(row["SessionWhen"]));
                dgvSessions.Rows[index].Tag = row["SessionId"];
            }
            label13.Text = rows.Length + (rows.Length == 1 ? " session" : " sessions");
        }

        void AddSession()
        {
            if (Prompts.Session(this, null))
                LoadSessions();
        }

        void EditSession()
        {
            int id = AppUi.RowId(dgvSessions);
            if (id == 0)
                return;
            DataRow row = DataStore.Find(DataStore.Sessions, "SessionId", id);
            if (row != null && Prompts.Session(this, row))
                LoadSessions();
        }

        void DeleteSession()
        {
            int id = AppUi.RowId(dgvSessions);
            if (id == 0)
                return;
            if (MessageBox.Show(this, "Delete this session?", "Sessions", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DataRow row = DataStore.Find(DataStore.Sessions, "SessionId", id);
            if (row != null)
                row.Delete();
            DataStore.Save();
            LoadSessions();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}