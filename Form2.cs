using System;
using System.Data;
using System.Windows.Forms;

namespace FitTrackTPS
{
    public partial class Form2 : Form
    {
        string nameFilter = "";
        string statusFilter = "";

        public Form2()
        {
            InitializeComponent();
            AppUi.Prepare(this);
            Text = "FitTrack - Members";
            FitTrackShell.Apply(this, FitTrackPage.Members, panelSidebar, null, panelTopBar, lblBrand,
                lblWelcomeAdmin, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackNav.Wire(this, FitTrackPage.Members, panelSidebar, null, panelTopBar, lblBrand,
                btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackTheme.StyleGroupCard(groupBoxMemberList);
            FitTrackTheme.StylePrimaryButton(btnAddMember);
            FitTrackTheme.StyleGhostButton(btnSearchMembers);
            FitTrackTheme.StyleGhostButton(btnDeleteMember);
            FitTrackShell.StylePageHero(panel3, "YOUR MEMBERS", "Manage membership");
            btnShowAllMembers.Text = "Show all";
            btnFilterActiveMembers.Text = "Active only";
            btnFilterExpiredMembers.Text = "Expired only";
            if (label4 != null)
                label4.Text = "Expired members";
            FitTrackShell.BindLayout(this, delegate
            {
                FitTrackShell.LayoutMembersPage(this, panel3, groupBoxMemberList, dataGridView1,
                    btnSearchMembers, btnAddMember, btnDeleteMember, label6, label8, label5,
                    btnShowAllMembers, btnFilterActiveMembers, btnFilterExpiredMembers,
                    label7, label9, label4);
            });
            if (label10 != null)
                label10.Visible = false;
            foreach (Control c in new Control[] { panel1, panel2, panel4, panel5, panel6, panel7, panel8, panel9 })
            {
                if (c != null)
                    c.Visible = false;
            }
            AppUi.EnableAction(btnSearchMembers);
            AppUi.EnableAction(btnAddMember);
            AppUi.EnableAction(btnDeleteMember);
            AppUi.EnableAction(btnShowAllMembers);
            AppUi.EnableAction(btnFilterActiveMembers);
            AppUi.EnableAction(btnFilterExpiredMembers);
            AppUi.StyleGrid(dataGridView1);
            AppUi.SendChromeBack(panelTopBar, groupBoxMemberList);
            AppUi.AddHeaderTools(this, new Action(LoadMembers));
            lblWelcomeAdmin.BringToFront();

            btnAddMember.Click += delegate { AddMember(); };
            btnDeleteMember.Click += delegate { DeleteMember(); };
            btnSearchMembers.Click += delegate { SearchMembers(); };
            btnShowAllMembers.Click += delegate { statusFilter = ""; LoadMembers(); };
            btnFilterActiveMembers.Click += delegate { statusFilter = "Active"; LoadMembers(); };
            btnFilterExpiredMembers.Click += delegate { statusFilter = "Expired"; LoadMembers(); };
            label6.Click += delegate { statusFilter = ""; LoadMembers(); };
            label7.Click += delegate { statusFilter = ""; LoadMembers(); };
            label8.Click += delegate { statusFilter = "Active"; LoadMembers(); };
            label9.Click += delegate { statusFilter = "Active"; LoadMembers(); };
            label5.Click += delegate { statusFilter = "Expired"; LoadMembers(); };
            label4.Click += delegate { statusFilter = "Expired"; LoadMembers(); };

            dataGridView1.CellDoubleClick += delegate { EditMember(); };
            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem editItem = new ToolStripMenuItem("Edit");
            editItem.Click += delegate { EditMember(); };
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += delegate { DeleteMember(); };
            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);
            dataGridView1.ContextMenuStrip = menu;

            LoadMembers();
        }

        void LoadMembers()
        {
            DataStore.RefreshStatuses();
            label6.Text = DataStore.CountMembers().ToString();
            label8.Text = DataStore.CountActiveMembers().ToString();
            label5.Text = DataStore.CountExpiredMembers().ToString();

            string filter = "";
            if (statusFilter.Length > 0)
                filter = "Status = '" + statusFilter + "'";
            if (nameFilter.Length > 0)
            {
                string safe = nameFilter.Replace("'", "''");
                string namePart = "FullName LIKE '%" + safe + "%'";
                filter = filter.Length == 0 ? namePart : filter + " AND " + namePart;
            }

            dataGridView1.Rows.Clear();
            foreach (DataRow row in DataStore.Members.Select(filter, "FullName"))
            {
                int index = dataGridView1.Rows.Add(
                    AppUi.Initials(Convert.ToString(row["FullName"])),
                    Convert.ToString(row["FullName"]),
                    Convert.ToString(row["PlanName"]),
                    DataStore.ShowDate(row["StartDate"]),
                    DataStore.ShowDate(row["ExpiryDate"]),
                    Convert.ToString(row["Status"]));
                dataGridView1.Rows[index].Tag = row["MemberId"];
            }
        }

        void AddMember()
        {
            if (Prompts.Member(this, null))
                LoadMembers();
        }

        void EditMember()
        {
            int id = AppUi.RowId(dataGridView1);
            if (id == 0)
                return;
            DataRow row = DataStore.Find(DataStore.Members, "MemberId", id);
            if (row != null && Prompts.Member(this, row))
                LoadMembers();
        }

        void DeleteMember()
        {
            int id = AppUi.RowId(dataGridView1);
            if (id == 0)
            {
                MessageBox.Show(this, "Select a member from the list first.", "Members", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            DataStore.RefreshStatuses();
            DataRow row = DataStore.Find(DataStore.Members, "MemberId", id);
            if (row == null)
                return;
            if (Convert.ToString(row["Status"]) != "Expired")
            {
                MessageBox.Show(this,
                    "Only expired (inactive) members can be deleted. When membership is no longer active, use Delete.",
                    "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, "Delete \"" + Convert.ToString(row["FullName"])
                    + "\" and remove related check-ins, payments, and sessions?",
                    "Members", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DataStore.RemoveMemberAndRelated(row);
            DataStore.Save();
            LoadMembers();
        }

        void SearchMembers()
        {
            string typed = Prompts.Ask(this, "Search members", "Type a name. Leave it blank to show everyone.", nameFilter);
            if (typed == null)
                return;
            nameFilter = typed;
            btnSearchMembers.Text = nameFilter.Length == 0 ? "search members" : nameFilter;
            LoadMembers();
        }

        private void btnShowAllMembers_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}