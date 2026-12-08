using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace FitTrackTPS
{
    public partial class Form3 : Form
    {
        string payFilter = "";
        Panel panelPlansHost;

        public Form3()
        {
            InitializeComponent();
            AppUi.Prepare(this);
            Text = "FitTrack - Plans and Payments";
            Screen screen = Screen.FromControl(this);
            if (Height > screen.WorkingArea.Height - 40)
                Height = screen.WorkingArea.Height - 40;

            FitTrackShell.Apply(this, FitTrackPage.Plans, panelSidebar, null, panelTopBar, lblBrand,
                lblWelcomeAdmin, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackNav.Wire(this, FitTrackPage.Plans, panelSidebar, null, panelTopBar, lblBrand,
                btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            FitTrackTheme.StyleGroupCardFlush(groupBoxMembershipPlans);
            FitTrackTheme.StyleGroupCard(groupBoxRecentPayments);
            FitTrackTheme.StylePrimaryButton(btnAddPlan);
            FitTrackTheme.StyleGhostButton(btnManageMeals);
            FitTrackTheme.StyleGhostButton(btnSearchPayments);
            FitTrackShell.StylePageHero(panel3, "PLANS PAYMENTS", "Membership pricing");
            HideLegacyPlanChrome();
            FitTrackShell.HideDecorIconPanels(this);
            AppUi.EnableAction(btnAddPlan);
            AppUi.EnableAction(btnManageMeals);
            AppUi.EnableAction(btnSearchPayments);

            panelPlansHost = new Panel();
            panelPlansHost.Name = "panelPlansHost";
            panelPlansHost.BackColor = Color.Transparent;
            groupBoxMembershipPlans.Controls.Add(panelPlansHost);

            AppUi.StyleGrid(dataGridView1);
            Member_Name.HeaderText = "Member";
            Plan.HeaderText = "Plan";
            Amount.HeaderText = "Amount";
            Payment_Method.HeaderText = "Payment method";
            Date.HeaderText = "Date";
            Status.HeaderText = "Paid";
            Action.HeaderText = "Action";

            btnRecordPayment.Text = "Edit";
            btnRecordPayment.Cursor = Cursors.Hand;
            btnRecordPayment.Click += delegate { EditPayment(); };
            FitTrackTheme.StylePrimaryButton(btnRecordPayment);

            FitTrackShell.BindLayout(this, delegate
            {
                FitTrackShell.LayoutPlansPage(this, panel3, groupBoxMembershipPlans, panelPlansHost,
                    groupBoxRecentPayments, dataGridView1, btnAddPlan, btnManageMeals, btnSearchPayments, btnRecordPayment);
                HideLegacyPlanChrome();
                FitTrackShell.HideDecorIconPanels(this);
            });

            AppUi.SendChromeBack(panelTopBar);
            AppUi.AddHeaderTools(this, new Action(LoadPlans));
            lblWelcomeAdmin.BringToFront();

            btnAddPlan.Click += delegate { AddPayment(); };
            btnManageMeals.Click += delegate { ManageMeals(); };
            btnSearchPayments.Click += delegate { SearchPayments(); };

            dataGridView1.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex == Action.Index)
                    return;
                EditPayment();
            };
            dataGridView1.CellClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == Action.Index)
                    EditPayment();
            };
            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem editItem = new ToolStripMenuItem("Edit");
            editItem.Click += delegate { EditPayment(); };
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += delegate { DeletePayment(); };
            menu.Items.Add(editItem);
            menu.Items.Add(deleteItem);
            dataGridView1.ContextMenuStrip = menu;

            Activated += delegate { LoadPlans(); };
            LoadPlans();
        }

        void HideLegacyPlanChrome()
        {
            if (label23 != null)
                label23.Visible = false;
            if (label9 != null)
                label9.Visible = false;
            Control[] hide = new Control[] {
                panel1, panel2, panel4, panel5, panel6, panel7, panel8, panel9, panel10,
                panelPlanBasicCard, panelPlanPremiumCard, panelPlanEliteCard,
                label4, label5, label6, label7, label8, label9, label10, label11, label12, label13,
                label15, label16, label17, label18, label19, label20, label21, label22,
                btnEditBasicPlan, btnEditPremiumPlan, btnEditElitePlan
            };
            foreach (Control c in hide)
            {
                if (c != null)
                    c.Visible = false;
            }
        }

        void RebuildPlanCards()
        {
            if (panelPlansHost == null)
                return;
            panelPlansHost.Controls.Clear();
            DataRow[] plans = DataStore.Plans.Select("", "PlanId");
            int index = 0;
            foreach (DataRow row in plans)
            {
                string name = Convert.ToString(row["PlanName"]);
                Image img = FitTrackImages.PlanCardLandscape(name, index);
                Panel card = FitTrackTheme.CreateGymPlanAboutCard(row, img, 240, 320, OpenPlans);
                panelPlansHost.Controls.Add(card);
                index++;
            }
            FitTrackShell.ArrangePlanCardsHost(panelPlansHost);
        }

        void LoadPlans()
        {
            RebuildPlanCards();

            dataGridView1.Rows.Clear();
            string needle = payFilter.Trim().ToLower();
            foreach (DataRow member in DataStore.Members.Select("", "FullName"))
            {
                if (member.RowState == DataRowState.Deleted)
                    continue;
                string name = Convert.ToString(member["FullName"]);
                string planName = Convert.ToString(member["PlanName"]);
                if (needle.Length > 0
                    && name.ToLower().IndexOf(needle) < 0
                    && planName.ToLower().IndexOf(needle) < 0)
                    continue;

                DataRow pay = LatestPayment(name);
                string paid = "Unpaid";
                string method = "-";
                string when = "-";
                string amount = PlanAmount(planName);
                string action = "Edit";
                int paymentId = 0;
                if (pay != null)
                {
                    string status = Convert.ToString(pay["Status"]);
                    paid = string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase) ? "Paid" : (status.Length == 0 ? "Unpaid" : status);
                    method = ShowMethod(Convert.ToString(pay["Method"]));
                    when = DataStore.ShowDate(pay["PayDate"]);
                    amount = DataStore.Money(pay["Amount"]);
                    paymentId = DataStore.ToInt(pay["PaymentId"]);
                }

                int gridIndex = dataGridView1.Rows.Add(name, planName, amount, method, when, paid, action);
                dataGridView1.Rows[gridIndex].Tag = paymentId;
                Color back = string.Equals(paid, "Paid", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(220, 252, 231)
                    : Color.FromArgb(254, 226, 226);
                dataGridView1.Rows[gridIndex].DefaultCellStyle.BackColor = back;
                dataGridView1.Rows[gridIndex].Cells[Status.Index].Style.ForeColor = string.Equals(paid, "Paid", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(22, 101, 52)
                    : Color.FromArgb(153, 27, 27);
                dataGridView1.Rows[gridIndex].Cells[Status.Index].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        DataRow LatestPayment(string memberName)
        {
            DataRow best = null;
            DateTime bestDate = DateTime.MinValue;
            foreach (DataRow row in DataStore.Payments.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                if (!string.Equals(Convert.ToString(row["MemberName"]), memberName, StringComparison.OrdinalIgnoreCase))
                    continue;
                DateTime when = DataStore.ParseDate(row["PayDate"]);
                if (best == null || when >= bestDate)
                {
                    best = row;
                    bestDate = when;
                }
            }
            return best;
        }

        string PlanAmount(string planName)
        {
            foreach (DataRow row in DataStore.Plans.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                if (string.Equals(Convert.ToString(row["PlanName"]), planName, StringComparison.OrdinalIgnoreCase))
                    return DataStore.Money(row["Price"]);
            }
            return "-";
        }

        string ShowMethod(string method)
        {
            if (method == null)
                return "-";
            string value = method.Trim();
            if (value.Length == 0)
                return "-";
            if (string.Equals(value, "cash", StringComparison.OrdinalIgnoreCase))
                return "Cash";
            if (string.Equals(value, "gcash", StringComparison.OrdinalIgnoreCase))
                return "GCash";
            if (string.Equals(value, "card", StringComparison.OrdinalIgnoreCase))
                return "Card";
            return value;
        }

        void OpenPlans(int id)
        {
            if (Prompts.Plans(this, id))
                LoadPlans();
        }

        void AddPayment()
        {
            if (Prompts.Payment(this, null))
                LoadPlans();
        }

        void EditPayment()
        {
            int id = AppUi.RowId(dataGridView1);
            if (id == 0)
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show(this, "Select a client from the list first.", "Payments",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string name = Convert.ToString(dataGridView1.CurrentRow.Cells[0].Value);
                if (Prompts.Payment(this, null, name))
                    LoadPlans();
                return;
            }
            DataRow row = DataStore.Find(DataStore.Payments, "PaymentId", id);
            if (row != null && Prompts.Payment(this, row))
                LoadPlans();
        }

        void DeletePayment()
        {
            int id = AppUi.RowId(dataGridView1);
            if (id == 0)
                return;
            if (MessageBox.Show(this, "Delete this payment?", "Payments", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DataRow row = DataStore.Find(DataStore.Payments, "PaymentId", id);
            if (row != null)
                row.Delete();
            DataStore.Save();
            LoadPlans();
        }

        void ManageMeals()
        {
            if (DataStore.CountMembers() == 0)
            {
                MessageBox.Show(this, "Add a member first.", "Manage Meal and Macro Tracking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form form = new Form();
            form.Text = "Manage Meal and Macro Tracking";
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.ClientSize = new Size(760, 480);
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.BackColor = FitTrackTheme.PageBg;
            form.Font = FitTrackTheme.FontBody;

            Label heading = new Label();
            heading.Text = "Manage Meal and Macro Tracking";
            heading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            heading.ForeColor = FitTrackTheme.Navy;
            heading.AutoSize = true;
            heading.Location = new Point(20, 16);
            form.Controls.Add(heading);

            Label totals = new Label();
            totals.AutoSize = true;
            totals.ForeColor = FitTrackTheme.TextMuted;
            totals.Font = FitTrackTheme.FontSmall;
            totals.Location = new Point(20, 46);
            form.Controls.Add(totals);

            DataGridView grid = new DataGridView();
            grid.Location = new Point(20, 74);
            grid.Size = new Size(720, 330);
            grid.Columns.Add("Member", "Member");
            grid.Columns.Add("Meal", "Meal");
            grid.Columns.Add("Calories", "Calories");
            grid.Columns.Add("Protein", "Protein (g)");
            grid.Columns.Add("Carbs", "Carbs (g)");
            grid.Columns.Add("Fat", "Fat (g)");
            AppUi.StyleGrid(grid);
            form.Controls.Add(grid);

            Button add = new Button();
            add.Text = "Add meal";
            add.Size = new Size(110, 34);
            add.Location = new Point(20, 422);
            FitTrackTheme.StylePrimaryButton(add);
            add.Click += delegate
            {
                if (EditMeal(form, null))
                    FillMeals(grid, totals);
            };
            form.Controls.Add(add);

            Button edit = new Button();
            edit.Text = "Edit";
            edit.Size = new Size(90, 34);
            edit.Location = new Point(140, 422);
            FitTrackTheme.StyleGhostButton(edit);
            edit.Click += delegate
            {
                int id = AppUi.RowId(grid);
                if (id == 0)
                    return;
                DataRow row = DataStore.Find(DataStore.Meals, "MealId", id);
                if (row != null && EditMeal(form, row))
                    FillMeals(grid, totals);
            };
            form.Controls.Add(edit);

            Button delete = new Button();
            delete.Text = "Delete";
            delete.Size = new Size(90, 34);
            delete.Location = new Point(240, 422);
            FitTrackTheme.StyleGhostButton(delete);
            delete.Click += delegate
            {
                int id = AppUi.RowId(grid);
                if (id == 0)
                    return;
                if (MessageBox.Show(form, "Delete this meal?", "Manage Meal and Macro Tracking",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                DataRow row = DataStore.Find(DataStore.Meals, "MealId", id);
                if (row != null)
                    row.Delete();
                DataStore.Save();
                FillMeals(grid, totals);
            };
            form.Controls.Add(delete);

            Button close = new Button();
            close.Text = "Close";
            close.Size = new Size(90, 34);
            close.Location = new Point(650, 422);
            FitTrackTheme.StyleGhostButton(close);
            close.Click += delegate { form.Close(); };
            form.Controls.Add(close);
            form.CancelButton = close;

            FillMeals(grid, totals);
            form.ShowDialog(this);
        }

        void FillMeals(DataGridView grid, Label totals)
        {
            grid.Rows.Clear();
            int calories = 0;
            int protein = 0;
            int carbs = 0;
            int fat = 0;
            foreach (DataRow row in DataStore.Meals.Select("", "MealId"))
            {
                int index = grid.Rows.Add(
                    Convert.ToString(row["MemberName"]),
                    Convert.ToString(row["MealName"]),
                    Convert.ToString(row["Calories"]),
                    Convert.ToString(row["Protein"]),
                    Convert.ToString(row["Carbs"]),
                    Convert.ToString(row["Fat"]));
                grid.Rows[index].Tag = row["MealId"];
                calories += DataStore.ToInt(row["Calories"]);
                protein += DataStore.ToInt(row["Protein"]);
                carbs += DataStore.ToInt(row["Carbs"]);
                fat += DataStore.ToInt(row["Fat"]);
            }
            totals.Text = "Totals: " + calories + " kcal    Protein " + protein
                + " g    Carbs " + carbs + " g    Fat " + fat + " g";
        }

        bool EditMeal(IWin32Window owner, DataRow existing)
        {
            Form form = new Form();
            form.Text = existing == null ? "Add meal" : "Edit meal";
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.ClientSize = new Size(440, 300);
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.BackColor = FitTrackTheme.PageBg;
            form.Font = FitTrackTheme.FontBody;

            Label memberLabel = new Label();
            memberLabel.Text = "Member";
            memberLabel.ForeColor = FitTrackTheme.TextMuted;
            memberLabel.AutoSize = true;
            memberLabel.Location = new Point(16, 16);
            form.Controls.Add(memberLabel);

            ComboBox member = new ComboBox();
            member.DropDownStyle = ComboBoxStyle.DropDownList;
            member.Location = new Point(16, 36);
            member.Size = new Size(400, 24);
            foreach (DataRow row in DataStore.Members.Select("", "FullName"))
            {
                if (row.RowState != DataRowState.Deleted)
                    member.Items.Add(Convert.ToString(row["FullName"]));
            }
            if (member.Items.Count > 0)
                member.SelectedIndex = 0;
            form.Controls.Add(member);

            Label mealLabel = new Label();
            mealLabel.Text = "Meal";
            mealLabel.ForeColor = FitTrackTheme.TextMuted;
            mealLabel.AutoSize = true;
            mealLabel.Location = new Point(16, 70);
            form.Controls.Add(mealLabel);

            TextBox meal = new TextBox();
            meal.Location = new Point(16, 90);
            meal.Size = new Size(400, 24);
            form.Controls.Add(meal);

            TextBox calories = MacroBox(form, "Calories", 16, 124);
            TextBox protein = MacroBox(form, "Protein (g)", 118, 124);
            TextBox carbs = MacroBox(form, "Carbs (g)", 220, 124);
            TextBox fat = MacroBox(form, "Fat (g)", 322, 124);

            if (existing != null)
            {
                int memberIndex = member.FindStringExact(Convert.ToString(existing["MemberName"]));
                if (memberIndex >= 0)
                    member.SelectedIndex = memberIndex;
                meal.Text = Convert.ToString(existing["MealName"]);
                calories.Text = Convert.ToString(existing["Calories"]);
                protein.Text = Convert.ToString(existing["Protein"]);
                carbs.Text = Convert.ToString(existing["Carbs"]);
                fat.Text = Convert.ToString(existing["Fat"]);
            }

            Button save = new Button();
            save.Text = "Save";
            save.Size = new Size(100, 34);
            save.Location = new Point(210, 246);
            FitTrackTheme.StylePrimaryButton(save);
            form.Controls.Add(save);
            form.AcceptButton = save;

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.Size = new Size(100, 34);
            cancel.Location = new Point(318, 246);
            FitTrackTheme.StyleGhostButton(cancel);
            cancel.DialogResult = DialogResult.Cancel;
            form.Controls.Add(cancel);
            form.CancelButton = cancel;

            save.Click += delegate
            {
                int calorieValue;
                int proteinValue;
                int carbValue;
                int fatValue;
                if (member.SelectedIndex < 0)
                {
                    MessageBox.Show(form, "Choose a member.", "Manage Meal and Macro Tracking");
                    return;
                }
                if (meal.Text.Trim().Length == 0)
                {
                    MessageBox.Show(form, "Enter the meal name.", "Manage Meal and Macro Tracking");
                    return;
                }
                if (!int.TryParse(calories.Text.Trim(), out calorieValue) || calorieValue < 0
                    || !int.TryParse(protein.Text.Trim(), out proteinValue) || proteinValue < 0
                    || !int.TryParse(carbs.Text.Trim(), out carbValue) || carbValue < 0
                    || !int.TryParse(fat.Text.Trim(), out fatValue) || fatValue < 0)
                {
                    MessageBox.Show(form, "Enter calories, protein, carbs, and fat as numbers.", "Manage Meal and Macro Tracking");
                    return;
                }

                DataRow row = existing;
                if (row == null)
                {
                    row = DataStore.Meals.NewRow();
                    row["MealId"] = DataStore.NextId(DataStore.Meals, "MealId");
                    DataStore.Meals.Rows.Add(row);
                }
                row["MemberName"] = Convert.ToString(member.SelectedItem);
                row["MealName"] = meal.Text.Trim();
                row["Calories"] = calorieValue.ToString();
                row["Protein"] = proteinValue.ToString();
                row["Carbs"] = carbValue.ToString();
                row["Fat"] = fatValue.ToString();
                DataStore.Save();
                form.DialogResult = DialogResult.OK;
            };
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        static TextBox MacroBox(Form form, string caption, int x, int y)
        {
            Label label = new Label();
            label.Text = caption;
            label.ForeColor = FitTrackTheme.TextMuted;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            form.Controls.Add(label);

            TextBox box = new TextBox();
            box.Location = new Point(x, y + 20);
            box.Size = new Size(90, 24);
            box.Text = "0";
            form.Controls.Add(box);
            return box;
        }

        void SearchPayments()
        {
            string typed = Prompts.Ask(this, "Search payments", "Type a member or plan. Leave it blank to show every payment.", payFilter);
            if (typed == null)
                return;
            payFilter = typed;
            btnSearchPayments.Text = payFilter.Length == 0 ? "Search" : payFilter;
            LoadPlans();
        }

        private void groupBoxMembershipPlans_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label18_Click(object sender, EventArgs e)
        {
        }
    }
}