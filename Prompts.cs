using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class Prompts
    {
        public static string Ask(IWin32Window owner, string title, string prompt, string current)
        {
            Form form = Dialog(title, 420, 160);
            form.Controls.Add(Label(prompt, 16, 16, 380));
            TextBox box = Text(16, 48, 380);
            box.Text = current ?? "";
            form.Controls.Add(box);
            Button ok = OkButton(210, 100);
            Button cancel = CancelButton(310, 100);
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            ok.Click += delegate { form.DialogResult = DialogResult.OK; };
            if (form.ShowDialog(owner) != DialogResult.OK)
                return null;
            return box.Text.Trim();
        }

        public static bool Member(IWin32Window owner, DataRow existing)
        {
            if (DataStore.Plans.Rows.Count == 0)
            {
                MessageBox.Show(owner, "Add a membership plan first.", "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Form form = Dialog(existing == null ? "Add Member" : "Edit Member", 440, 280);
            form.Controls.Add(Label("Full name", 16, 16, 400));
            TextBox name = Text(16, 38, 400);
            form.Controls.Add(name);

            form.Controls.Add(Label("Plan", 16, 70, 190));
            ComboBox plan = Drop(16, 92, 190);
            foreach (DataRow row in DataStore.Plans.Select("", "PlanId"))
                plan.Items.Add(Convert.ToString(row["PlanName"]));
            if (plan.Items.Count > 0)
                plan.SelectedIndex = 0;
            form.Controls.Add(plan);

            form.Controls.Add(Label("Start", 220, 70, 190));
            DateTimePicker start = Date(220, 92, 190);
            form.Controls.Add(start);

            form.Controls.Add(Label("Expiry", 16, 128, 190));
            DateTimePicker expiry = Date(16, 150, 190);
            expiry.Value = DateTime.Today.AddMonths(1);
            form.Controls.Add(expiry);

            Label statusLabel = null;
            Button delete = null;
            if (existing != null)
            {
                DataStore.RefreshStatuses();
                name.Text = Convert.ToString(existing["FullName"]);
                SelectCombo(plan, Convert.ToString(existing["PlanName"]));
                start.Value = DataStore.ParseDate(existing["StartDate"]);
                expiry.Value = DataStore.ParseDate(existing["ExpiryDate"]);
                string status = Convert.ToString(existing["Status"]);
                statusLabel = Label("Status: " + status, 220, 128, 190);
                statusLabel.ForeColor = status == "Expired" ? Color.OrangeRed : Color.Lime;
                form.Controls.Add(statusLabel);
                delete = SideButton("DELETE", 16, 220, 100);
                delete.ForeColor = Color.OrangeRed;
                if (status != "Expired")
                {
                    delete.Enabled = false;
                    delete.Text = "DELETE";
                }
                delete.Click += delegate
                {
                    DataStore.RefreshStatuses();
                    if (Convert.ToString(existing["Status"]) != "Expired")
                    {
                        MessageBox.Show(form, "Only expired (inactive) members can be deleted.", "Members",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (MessageBox.Show(form, "Delete this member and remove related check-ins, payments, and sessions?",
                            "Members", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    DataStore.RemoveMemberAndRelated(existing);
                    DataStore.Save();
                    form.DialogResult = DialogResult.OK;
                };
                form.Controls.Add(delete);
            }

            Button ok = OkButton(220, 220);
            Button cancel = CancelButton(320, 220);
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.CancelButton = cancel;
            ok.Click += delegate
            {
                if (name.Text.Trim().Length == 0)
                {
                    MessageBox.Show(form, "Enter the member name.", "Members");
                    return;
                }
                if (plan.SelectedIndex < 0)
                {
                    MessageBox.Show(form, "Choose a plan.", "Members");
                    return;
                }
                if (expiry.Value.Date < start.Value.Date)
                {
                    MessageBox.Show(form, "Expiry date cannot be before the start date.", "Members");
                    return;
                }

                DataRow row = existing;
                if (row == null)
                {
                    row = DataStore.Members.NewRow();
                    row["MemberId"] = DataStore.NextId(DataStore.Members, "MemberId");
                    DataStore.Members.Rows.Add(row);
                }
                row["FullName"] = name.Text.Trim();
                row["PlanName"] = Convert.ToString(plan.SelectedItem);
                row["StartDate"] = DataStore.D(start.Value);
                row["ExpiryDate"] = DataStore.D(expiry.Value);
                DataStore.Save();
                form.DialogResult = DialogResult.OK;
            };
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool Payment(IWin32Window owner, DataRow existing)
        {
            return Payment(owner, existing, null);
        }

        public static bool Payment(IWin32Window owner, DataRow existing, string preferMember)
        {
            if (DataStore.CountMembers() == 0)
            {
                MessageBox.Show(owner, "Add a member first.", "Payments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Form form = Dialog(existing == null ? "Client payment" : "Edit payment", 440, 320);
            form.Controls.Add(Label("Member", 16, 16, 190));
            ComboBox member = Drop(16, 38, 400);
            foreach (DataRow row in DataStore.Members.Select("", "FullName"))
                member.Items.Add(Convert.ToString(row["FullName"]));
            form.Controls.Add(member);

            form.Controls.Add(Label("Plan", 16, 70, 190));
            ComboBox plan = Drop(16, 92, 190);
            foreach (DataRow row in DataStore.Plans.Select("", "PlanId"))
                plan.Items.Add(Convert.ToString(row["PlanName"]));
            form.Controls.Add(plan);

            form.Controls.Add(Label("Amount", 220, 70, 190));
            TextBox amount = Text(220, 92, 190);
            form.Controls.Add(amount);

            form.Controls.Add(Label("Payment method", 16, 126, 190));
            ComboBox method = Drop(16, 148, 190);
            method.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
            method.SelectedIndex = 0;
            form.Controls.Add(method);

            form.Controls.Add(Label("Paid?", 220, 126, 190));
            ComboBox status = Drop(220, 148, 190);
            status.Items.AddRange(new object[] { "Paid", "Unpaid" });
            status.SelectedIndex = 0;
            form.Controls.Add(status);

            form.Controls.Add(Label("Date", 16, 182, 190));
            DateTimePicker when = Date(16, 204, 190);
            form.Controls.Add(when);

            if (existing != null)
            {
                SelectCombo(member, Convert.ToString(existing["MemberName"]));
                SelectCombo(plan, Convert.ToString(existing["PlanName"]));
                amount.Text = Convert.ToString(existing["Amount"]);
                SelectCombo(method, Convert.ToString(existing["Method"]));
                SelectCombo(status, Convert.ToString(existing["Status"]));
                when.Value = DataStore.ParseDate(existing["PayDate"]);
            }
            else if (member.Items.Count > 0)
            {
                if (preferMember != null && preferMember.Length > 0)
                    SelectCombo(member, preferMember);
                else
                    member.SelectedIndex = 0;
                ApplyPlanPrice(member, plan, amount);
                member.SelectedIndexChanged += delegate { ApplyPlanPrice(member, plan, amount); };
                plan.SelectedIndexChanged += delegate { ApplySelectedPrice(plan, amount); };
            }

            Button ok = OkButton(220, 260);
            Button cancel = CancelButton(320, 260);
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.CancelButton = cancel;
            if (existing != null)
            {
                Button delete = SideButton("DELETE", 100, 260, 100);
                delete.ForeColor = Color.OrangeRed;
                delete.Click += delegate
                {
                    if (MessageBox.Show(form, "Delete this payment?", "Payments", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    existing.Delete();
                    DataStore.Save();
                    form.DialogResult = DialogResult.OK;
                };
                form.Controls.Add(delete);
            }
            ok.Click += delegate
            {
                decimal parsed;
                if (member.SelectedIndex < 0 || plan.SelectedIndex < 0)
                {
                    MessageBox.Show(form, "Choose a member and a plan.", "Payments");
                    return;
                }
                if (!decimal.TryParse(amount.Text.Trim(), out parsed) || parsed < 0)
                {
                    MessageBox.Show(form, "Enter a valid amount.", "Payments");
                    return;
                }
                DataRow row = existing;
                if (row == null)
                {
                    row = DataStore.Payments.NewRow();
                    row["PaymentId"] = DataStore.NextId(DataStore.Payments, "PaymentId");
                    DataStore.Payments.Rows.Add(row);
                }
                row["MemberName"] = Convert.ToString(member.SelectedItem);
                row["PlanName"] = Convert.ToString(plan.SelectedItem);
                row["Amount"] = parsed.ToString("0.##");
                row["Method"] = Convert.ToString(method.SelectedItem);
                row["Status"] = Convert.ToString(status.SelectedItem);
                row["PayDate"] = DataStore.D(when.Value);
                DataStore.Save();
                form.DialogResult = DialogResult.OK;
            };
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool Session(IWin32Window owner, DataRow existing)
        {
            if (DataStore.CountMembers() == 0)
            {
                MessageBox.Show(owner, "Add a member first.", "Sessions", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Form form = Dialog(existing == null ? "Add Session" : "Edit Session", 440, 250);
            form.Controls.Add(Label("Member", 16, 16, 400));
            ComboBox member = Drop(16, 38, 400);
            foreach (DataRow row in DataStore.Members.Select("", "FullName"))
                member.Items.Add(Convert.ToString(row["FullName"]));
            if (member.Items.Count > 0)
                member.SelectedIndex = 0;
            form.Controls.Add(member);

            form.Controls.Add(Label("Trainer", 16, 72, 190));
            TextBox trainer = Text(16, 94, 190);
            trainer.Text = "Coach Mia";
            form.Controls.Add(trainer);

            form.Controls.Add(Label("Date and time", 220, 72, 190));
            DateTimePicker when = Date(220, 94, 190);
            when.Format = DateTimePickerFormat.Custom;
            when.CustomFormat = "MMM dd, yyyy h:mm tt";
            when.ShowUpDown = false;
            when.Value = DateTime.Today.AddDays(1).AddHours(9);
            form.Controls.Add(when);

            if (existing != null)
            {
                SelectCombo(member, Convert.ToString(existing["MemberName"]));
                trainer.Text = Convert.ToString(existing["Trainer"]);
                when.Value = DataStore.ParseDate(existing["SessionWhen"]);
            }

            Button ok = OkButton(220, 180);
            Button cancel = CancelButton(320, 180);
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.CancelButton = cancel;
            if (existing != null)
            {
                Button delete = SideButton("DELETE", 16, 180, 120);
                delete.ForeColor = Color.OrangeRed;
                delete.Click += delegate
                {
                    if (MessageBox.Show(form, "Delete this session?", "Sessions", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    existing.Delete();
                    DataStore.Save();
                    form.DialogResult = DialogResult.OK;
                };
                form.Controls.Add(delete);
            }
            ok.Click += delegate
            {
                if (member.SelectedIndex < 0 || trainer.Text.Trim().Length == 0)
                {
                    MessageBox.Show(form, "Enter the member and trainer.", "Sessions");
                    return;
                }
                DataRow row = existing;
                if (row == null)
                {
                    row = DataStore.Sessions.NewRow();
                    row["SessionId"] = DataStore.NextId(DataStore.Sessions, "SessionId");
                    DataStore.Sessions.Rows.Add(row);
                }
                row["MemberName"] = Convert.ToString(member.SelectedItem);
                row["Trainer"] = trainer.Text.Trim();
                row["SessionWhen"] = DataStore.DT(when.Value);
                DataStore.Save();
                form.DialogResult = DialogResult.OK;
            };
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool CheckIn(IWin32Window owner)
        {
            if (DataStore.CountMembers() == 0)
            {
                MessageBox.Show(owner, "Add a member first.", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Form form = Dialog("Check In", 420, 210);
            form.Controls.Add(Label("Member", 16, 16, 380));
            ComboBox member = Drop(16, 38, 380);
            foreach (DataRow row in DataStore.Members.Select("Status = 'Active'", "FullName"))
                member.Items.Add(Convert.ToString(row["FullName"]));
            if (member.Items.Count == 0)
            {
                MessageBox.Show(owner, "No active members to check in.", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            member.SelectedIndex = 0;
            form.Controls.Add(member);

            form.Controls.Add(Label("Access", 16, 72, 380));
            ComboBox access = Drop(16, 94, 380);
            access.Items.AddRange(new object[] { "Gym Floor", "Class", "Locker", "Walk-in" });
            access.SelectedIndex = 0;
            form.Controls.Add(access);

            Button ok = OkButton(200, 150);
            ok.Text = "CHECK IN";
            Button cancel = CancelButton(310, 150);
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.CancelButton = cancel;
            ok.Click += delegate
            {
                DataRow row = DataStore.CheckIns.NewRow();
                row["CheckInId"] = DataStore.NextId(DataStore.CheckIns, "CheckInId");
                row["MemberName"] = Convert.ToString(member.SelectedItem);
                row["CheckInTime"] = DataStore.DT(DateTime.Now);
                row["AccessType"] = Convert.ToString(access.SelectedItem);
                DataStore.CheckIns.Rows.Add(row);
                DataStore.Save();
                form.DialogResult = DialogResult.OK;
            };
            return form.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool Plans(IWin32Window owner, int selectId)
        {
            Form form = Dialog("Membership Plans", 640, 390);
            ListBox list = new ListBox();
            list.Location = new Point(16, 40);
            list.Size = new Size(200, 280);
            list.BackColor = Color.White;
            form.Controls.Add(Label("Plans", 16, 16, 200));
            form.Controls.Add(list);

            form.Controls.Add(Label("Name", 236, 16, 370));
            TextBox name = Text(236, 38, 370);
            form.Controls.Add(name);

            form.Controls.Add(Label("Price", 236, 70, 160));
            TextBox price = Text(236, 92, 160);
            form.Controls.Add(price);

            form.Controls.Add(Label("Period", 410, 70, 196));
            TextBox period = Text(410, 92, 196);
            period.Text = "month";
            form.Controls.Add(period);

            form.Controls.Add(Label("Features (one per line)", 236, 126, 370));
            TextBox features = Text(236, 148, 370);
            features.Multiline = true;
            features.Height = 120;
            features.ScrollBars = ScrollBars.Vertical;
            form.Controls.Add(features);

            int editingId = 0;
            bool adding = false;

            Action fillList = null;
            fillList = delegate
            {
                list.Items.Clear();
                foreach (DataRow row in DataStore.Plans.Select("", "PlanId"))
                    list.Items.Add(new PlanItem(DataStore.ToInt(row["PlanId"]), Convert.ToString(row["PlanName"])));
            };

            Action readSelected = delegate
            {
                PlanItem item = list.SelectedItem as PlanItem;
                if (item == null)
                {
                    name.Text = "";
                    price.Text = "";
                    period.Text = "month";
                    features.Text = "";
                    editingId = 0;
                    return;
                }
                DataRow row = DataStore.Find(DataStore.Plans, "PlanId", item.Id);
                if (row == null)
                    return;
                editingId = item.Id;
                adding = false;
                name.Text = Convert.ToString(row["PlanName"]);
                price.Text = Convert.ToString(row["Price"]);
                period.Text = Convert.ToString(row["Period"]);
                features.Text = Convert.ToString(row["Features"]);
            };

            list.SelectedIndexChanged += delegate { readSelected(); };
            fillList();

            for (int i = 0; i < list.Items.Count; i++)
            {
                PlanItem item = (PlanItem)list.Items[i];
                if (selectId == 0 || item.Id == selectId)
                {
                    list.SelectedIndex = i;
                    break;
                }
            }
            if (list.SelectedIndex < 0 && list.Items.Count > 0)
                list.SelectedIndex = 0;

            Button create = SideButton("NEW", 236, 290, 90);
            Button save = SideButton("SAVE", 336, 290, 90);
            Button delete = SideButton("DELETE", 436, 290, 90);
            delete.ForeColor = Color.OrangeRed;
            Button close = SideButton("CLOSE", 536, 290, 70);
            form.Controls.Add(create);
            form.Controls.Add(save);
            form.Controls.Add(delete);
            form.Controls.Add(close);
            form.CancelButton = close;

            create.Click += delegate
            {
                adding = true;
                editingId = 0;
                list.ClearSelected();
                name.Text = "";
                price.Text = "";
                period.Text = "month";
                features.Text = "";
                name.Focus();
            };
            save.Click += delegate
            {
                decimal parsed;
                if (name.Text.Trim().Length == 0)
                {
                    MessageBox.Show(form, "Enter the plan name.", "Plans");
                    return;
                }
                if (!decimal.TryParse(price.Text.Trim(), out parsed) || parsed < 0)
                {
                    MessageBox.Show(form, "Enter a valid price.", "Plans");
                    return;
                }
                DataRow row = null;
                if (!adding && editingId > 0)
                    row = DataStore.Find(DataStore.Plans, "PlanId", editingId);
                if (row == null)
                {
                    row = DataStore.Plans.NewRow();
                    row["PlanId"] = DataStore.NextId(DataStore.Plans, "PlanId");
                    DataStore.Plans.Rows.Add(row);
                    editingId = DataStore.ToInt(row["PlanId"]);
                    adding = false;
                }
                string previous = Convert.ToString(row["PlanName"]);
                row["PlanName"] = name.Text.Trim();
                row["Price"] = parsed.ToString("0.##");
                row["Period"] = period.Text.Trim().Length == 0 ? "month" : period.Text.Trim();
                row["Features"] = features.Text.Trim();
                if (previous.Length > 0 && previous != name.Text.Trim())
                    RenamePlan(previous, name.Text.Trim());
                DataStore.Save();
                fillList();
                for (int i = 0; i < list.Items.Count; i++)
                {
                    if (((PlanItem)list.Items[i]).Id == editingId)
                    {
                        list.SelectedIndex = i;
                        break;
                    }
                }
                MessageBox.Show(form, "Plan saved.", "Plans");
            };
            delete.Click += delegate
            {
                if (editingId <= 0)
                    return;
                if (MessageBox.Show(form, "Delete this plan?", "Plans", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                DataRow row = DataStore.Find(DataStore.Plans, "PlanId", editingId);
                if (row != null)
                    row.Delete();
                DataStore.Save();
                adding = false;
                editingId = 0;
                fillList();
                if (list.Items.Count > 0)
                    list.SelectedIndex = 0;
                else
                    create.PerformClick();
            };
            close.Click += delegate { form.DialogResult = DialogResult.OK; };
            form.ShowDialog(owner);
            return true;
        }

        static void RenamePlan(string previous, string current)
        {
            foreach (DataRow row in DataStore.Members.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToString(row["PlanName"]) == previous)
                    row["PlanName"] = current;
            }
            foreach (DataRow row in DataStore.Payments.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToString(row["PlanName"]) == previous)
                    row["PlanName"] = current;
            }
        }

        static void ApplyPlanPrice(ComboBox member, ComboBox plan, TextBox amount)
        {
            string memberName = Convert.ToString(member.SelectedItem);
            DataRow[] rows = DataStore.Members.Select("FullName = '" + memberName.Replace("'", "''") + "'");
            if (rows.Length == 0)
                return;
            SelectCombo(plan, Convert.ToString(rows[0]["PlanName"]));
            ApplySelectedPrice(plan, amount);
        }

        static void ApplySelectedPrice(ComboBox plan, TextBox amount)
        {
            string planName = Convert.ToString(plan.SelectedItem);
            DataRow[] rows = DataStore.Plans.Select("PlanName = '" + planName.Replace("'", "''") + "'");
            if (rows.Length > 0)
                amount.Text = Convert.ToString(rows[0]["Price"]);
        }

        static void SelectCombo(ComboBox combo, string value)
        {
            int index = combo.FindStringExact(value);
            if (index >= 0)
                combo.SelectedIndex = index;
            else if (value != null && value.Length > 0)
            {
                combo.Items.Add(value);
                combo.SelectedIndex = combo.Items.Count - 1;
            }
        }

        static Form Dialog(string title, int width, int height)
        {
            Form form = new Form();
            form.Text = title;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.ClientSize = new Size(width, height);
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.BackColor = Color.Black;
            form.ForeColor = Color.White;
            form.Font = new Font("Segoe UI", 9F);
            return form;
        }

        static Label Label(string text, int x, int y, int width)
        {
            Label label = new Label();
            label.Text = text;
            label.ForeColor = Color.White;
            label.AutoSize = false;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 18);
            return label;
        }

        static TextBox Text(int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(width, 24);
            box.BackColor = Color.White;
            box.ForeColor = Color.Black;
            return box;
        }

        static ComboBox Drop(int x, int y, int width)
        {
            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Location = new Point(x, y);
            box.Size = new Size(width, 24);
            box.BackColor = Color.White;
            box.ForeColor = Color.Black;
            return box;
        }

        static DateTimePicker Date(int x, int y, int width)
        {
            DateTimePicker picker = new DateTimePicker();
            picker.Format = DateTimePickerFormat.Short;
            picker.Location = new Point(x, y);
            picker.Size = new Size(width, 24);
            return picker;
        }

        static Button OkButton(int x, int y)
        {
            Button button = SideButton("SAVE", x, y, 90);
            button.BackColor = Color.FromArgb(128, 255, 128);
            button.ForeColor = Color.Black;
            return button;
        }

        static Button CancelButton(int x, int y)
        {
            return SideButton("CANCEL", x, y, 90);
        }

        static Button SideButton(string text, int x, int y, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 30);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(30, 30, 30);
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = Color.Lime;
            return button;
        }

        class PlanItem
        {
            public int Id;
            public string Name;

            public PlanItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}
