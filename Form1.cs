using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FitTrackTPS.Properties;

namespace FitTrackTPS
{
    public partial class Form1 : Form
    {
        FlowLayoutPanel flowPlans;
        Label lblPlansKicker;
        Label lblPlansTitle;
        Button btnHeroMembers;
        Button btnHeroPlans;
        Panel shellCheckIns;
        Panel shellSessions;

        public Form1()
        {
            InitializeComponent();
            AppUi.Prepare(this);
            Text = "FitTrack - Dashboard";

            FitTrackShell.Apply(this, FitTrackPage.Dashboard, panelSidebar, groupBoxNavigation, panelTopBar,
                lblBrand, label14, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackNav.Wire(this, FitTrackPage.Dashboard, panelSidebar, groupBoxNavigation, panelTopBar, lblBrand,
                btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);

            HideChrome(panelSidebar, groupBoxNavigation, panelTopBar, panel2, panel3, panel4, panel5,
                btnDesignExplore, btnDesignViewPlans,
                lblDesignPlansKicker, lblDesignPlansTitle,
                picDesignBasic, picDesignPremium, picDesignElite,
                lblDesignBasicName, lblDesignPremiumName, lblDesignEliteName,
                lblDesignBasicPrice, lblDesignPremiumPrice, lblDesignElitePrice);
            panel1.BackgroundImage = null;
            BackColor = FitTrackTheme.PageBg;

            FitTrackShell.StylePageHero(panel1, "A BETTER WAY TO TRAIN", "Discover strength.\r\nTrain with ease.");
            label2.Text = "Discover strength.\r\nTrain with ease.";
            label4.Text = "Manage members, track check-ins, record payments,\r\nand schedule trainer sessions — all in FitTrack.";
            label4.Font = new Font("Segoe UI", 10.5F);
            label4.ForeColor = FitTrackTheme.TextMuted;
            label4.BackColor = Color.Transparent;
            label4.AutoSize = true;

            btnHeroMembers = new Button();
            btnHeroMembers.Name = "btnHeroMembers";
            btnHeroMembers.Text = "Explore Members  \u2192";
            btnHeroMembers.Size = new Size(188, 36);
            btnHeroMembers.Cursor = Cursors.Hand;
            btnHeroMembers.Click += delegate { AppUi.Open(this, new Form2()); };
            FitTrackTheme.StylePrimaryButton(btnHeroMembers);

            btnHeroPlans = new Button();
            btnHeroPlans.Name = "btnHeroPlans";
            btnHeroPlans.Text = "View Plans";
            btnHeroPlans.Size = new Size(128, 36);
            btnHeroPlans.Cursor = Cursors.Hand;
            btnHeroPlans.Click += delegate { AppUi.Open(this, new Form3()); };
            FitTrackTheme.StyleSecondaryButton(btnHeroPlans);

            FitTrackShell.StyleDashboard(this, panel1, groupBoxMembershipOverview,
                new Label[] { label6, label8, label10 },
                new Label[] { label7, label9, label11 });

            lblPlansKicker = FitTrackShell.AddDestinationSection(this, out lblPlansTitle, out flowPlans);

            AppUi.StyleGrid(dataGridView1);
            AppUi.StyleGrid(dataGridView2);
            shellCheckIns = FitTrackTheme.WrapGridCard(dataGridView1, "Recent check-ins");
            shellSessions = FitTrackTheme.WrapGridCard(dataGridView2, "Upcoming sessions");
            label12.Visible = false;
            label13.Visible = false;
            FitTrackShell.ContentHost.Controls.Add(shellCheckIns);
            FitTrackShell.ContentHost.Controls.Add(shellSessions);

            AppUi.AddHeaderTools(this, new Action(LoadDashboard));

            Member_Name.HeaderText = "Member";
            Check_In_Time.HeaderText = "Check-in time";
            Access_Type.HeaderText = "Access";
            Member.HeaderText = "Member";
            Trainer.HeaderText = "Trainer";
            Date_and_Time.HeaderText = "Date & time";

            FitTrackShell.BindLayout(this, delegate { RefreshDashboardLayout(); });

            ContextMenuStrip checkMenu = MenuFor(dataGridView1, "CheckInId", DataStore.CheckIns, null);
            dataGridView1.ContextMenuStrip = checkMenu;
            ContextMenuStrip sessionMenu = MenuFor(dataGridView2, "SessionId", DataStore.Sessions, delegate(DataRow row) { return Prompts.Session(this, row); });
            dataGridView2.ContextMenuStrip = sessionMenu;
            dataGridView2.CellDoubleClick += delegate { EditSession(); };
            Activated += delegate { LoadDashboard(); };

            LoadDashboard();
        }

        void RefreshDashboardLayout()
        {
            FitTrackShell.LayoutDashboard(this, panel1, groupBoxMembershipOverview,
                lblPlansKicker, lblPlansTitle, flowPlans,
                shellCheckIns, shellSessions,
                label3, label2, label4, btnHeroMembers, btnHeroPlans);
        }

        static void HideChrome(params Control[] controls)
        {
            for (int i = 0; i < controls.Length; i++)
            {
                if (controls[i] != null)
                    controls[i].Visible = false;
            }
        }

        void LoadDashboard()
        {
            DataStore.RefreshStatuses();
            label6.Text = DataStore.CountMembers().ToString();
            label8.Text = DataStore.CountCheckedInToday().ToString();
            label10.Text = DataStore.CountNewThisMonth().ToString();

            flowPlans.Controls.Clear();
            int i = 0;
            int planCount = DataStore.Plans.Rows.Count;
            int cardW = Math.Max(200, (FitTrackShell.InnerWidth(this) - 48) / Math.Max(1, Math.Min(4, planCount)));
            foreach (DataRow row in DataStore.Plans.Select("", "PlanId"))
            {
                string name = Convert.ToString(row["PlanName"]);
                string price = DataStore.Money(row["Price"]) + " / " + Convert.ToString(row["Period"]);
                Image img = FitTrackImages.ForPlan(name, i);
                Panel card = FitTrackTheme.CreateDestinationCard(name, price, img, cardW, FitTrackTheme.PlanCardHeight);
                card.Cursor = Cursors.Hand;
                card.Click += delegate { AppUi.Open(this, new Form3()); };
                flowPlans.Controls.Add(card);
                i++;
            }

            dataGridView1.Rows.Clear();
            DataRow[] checkIns = DataStore.CheckIns.Select("", "CheckInTime DESC");
            int shown = 0;
            for (int c = 0; c < checkIns.Length && shown < 8; c++)
            {
                int index = dataGridView1.Rows.Add(
                    Convert.ToString(checkIns[c]["MemberName"]),
                    DataStore.ShowDateTime(checkIns[c]["CheckInTime"]),
                    Convert.ToString(checkIns[c]["AccessType"]));
                dataGridView1.Rows[index].Tag = checkIns[c]["CheckInId"];
                shown++;
            }

            dataGridView2.Rows.Clear();
            DataRow[] sessions = DataStore.Sessions.Select("SessionWhen >= '" + DataStore.DT(DateTime.Today) + "'", "SessionWhen");
            if (sessions.Length == 0)
                sessions = DataStore.Sessions.Select("", "SessionWhen DESC");
            shown = 0;
            for (int s = 0; s < sessions.Length && shown < 8; s++)
            {
                int index = dataGridView2.Rows.Add(
                    Convert.ToString(sessions[s]["MemberName"]),
                    Convert.ToString(sessions[s]["Trainer"]),
                    DataStore.ShowDateTime(sessions[s]["SessionWhen"]));
                dataGridView2.Rows[index].Tag = sessions[s]["SessionId"];
                shown++;
            }

            RefreshDashboardLayout();
        }

        void EditSession()
        {
            int id = AppUi.RowId(dataGridView2);
            if (id == 0)
                return;
            DataRow row = DataStore.Find(DataStore.Sessions, "SessionId", id);
            if (row != null && Prompts.Session(this, row))
                LoadDashboard();
        }

        ContextMenuStrip MenuFor(DataGridView grid, string idColumn, DataTable table, Func<DataRow, bool> edit)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            if (edit != null)
            {
                ToolStripMenuItem editItem = new ToolStripMenuItem("Edit");
                editItem.Click += delegate
                {
                    int id = AppUi.RowId(grid);
                    DataRow row = DataStore.Find(table, idColumn, id);
                    if (row != null && edit(row))
                        LoadDashboard();
                };
                menu.Items.Add(editItem);
            }
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += delegate
            {
                int id = AppUi.RowId(grid);
                if (id == 0)
                    return;
                if (MessageBox.Show(this, "Delete this record?", "FitTrack", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                DataRow row = DataStore.Find(table, idColumn, id);
                if (row != null)
                    row.Delete();
                DataStore.Save();
                LoadDashboard();
            };
            menu.Items.Add(deleteItem);
            return menu;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}