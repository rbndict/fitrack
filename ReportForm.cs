using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FitTrackTPS
{
    public class ReportForm : Form
    {
        RichTextBox preview;
        PrintDocument document;
        int printSection;
        int printRow;
        int pageNumber;
        DataRow[] members;
        DataRow[] payments;
        DataRow[] sessions;
        DataRow[] checkIns;

        public ReportForm()
        {
            Text = "FitTrack Crystal Report";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(860, 640);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            MinimizeBox = false;

            Label title = new Label();
            title.Text = "FITTRACK";
            title.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(0, 120, 40);
            title.Location = new Point(20, 12);
            title.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text = "Membership, Payments, and Sessions Report";
            subtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            subtitle.Location = new Point(24, 52);
            subtitle.AutoSize = true;

            Label stamp = new Label();
            stamp.Text = "Printed data as of " + DateTime.Now.ToString("MMMM dd, yyyy h:mm tt");
            stamp.ForeColor = Color.DimGray;
            stamp.Location = new Point(24, 76);
            stamp.AutoSize = true;

            string summary = "Members: " + DataStore.CountMembers()
                + "    Active: " + DataStore.CountActiveMembers()
                + "    Expired: " + DataStore.CountExpiredMembers()
                + "    Checked in today: " + DataStore.CountCheckedInToday()
                + "    New this month: " + DataStore.CountNewThisMonth();
            Label totals = new Label();
            totals.Text = summary;
            totals.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            totals.Location = new Point(24, 100);
            totals.AutoSize = true;

            preview = new RichTextBox();
            preview.Location = new Point(20, 130);
            preview.Size = new Size(820, 450);
            preview.ReadOnly = true;
            preview.BackColor = Color.White;
            preview.Font = new Font("Consolas", 9F);
            preview.Text = BuildText();
            preview.BorderStyle = BorderStyle.FixedSingle;

            Button print = MakeButton("PRINT", 20, 594);
            Button export = MakeButton("EXPORT", 140, 594);
            Button close = MakeButton("CLOSE", 700, 594);
            print.Click += delegate { Print(); };
            export.Click += delegate { Export(); };
            close.Click += delegate { Close(); };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(stamp);
            Controls.Add(totals);
            Controls.Add(preview);
            Controls.Add(print);
            Controls.Add(export);
            Controls.Add(close);

            document = new PrintDocument();
            document.DocumentName = "FitTrack Report";
            document.BeginPrint += delegate
            {
                printSection = 0;
                printRow = 0;
                pageNumber = 1;
                members = DataStore.Members.Select("", "FullName");
                payments = DataStore.Payments.Select("", "PayDate DESC");
                sessions = DataStore.Sessions.Select("", "SessionWhen");
                checkIns = DataStore.CheckIns.Select("", "CheckInTime DESC");
            };
            document.PrintPage += PrintPage;
        }

        string BuildText()
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("FITTRACK REPORT");
            text.AppendLine("Membership, payments, sessions, and check-ins");
            text.AppendLine("Generated: " + DateTime.Now.ToString("MMMM dd, yyyy h:mm tt"));
            text.AppendLine(new string('-', 88));
            text.AppendLine("SUMMARY");
            text.AppendLine("  Total members     " + DataStore.CountMembers());
            text.AppendLine("  Active members    " + DataStore.CountActiveMembers());
            text.AppendLine("  Expired           " + DataStore.CountExpiredMembers());
            text.AppendLine("  New this month    " + DataStore.CountNewThisMonth());
            text.AppendLine("  Checked in today  " + DataStore.CountCheckedInToday());
            text.AppendLine();
            text.AppendLine("MEMBERS");
            text.AppendLine(Pad("Name", 24) + Pad("Plan", 18) + Pad("Start", 16) + Pad("Expiry", 16) + "Status");
            foreach (DataRow row in DataStore.Members.Select("", "FullName"))
            {
                text.AppendLine(Pad(Convert.ToString(row["FullName"]), 24)
                    + Pad(Convert.ToString(row["PlanName"]), 18)
                    + Pad(DataStore.ShowDate(row["StartDate"]), 16)
                    + Pad(DataStore.ShowDate(row["ExpiryDate"]), 16)
                    + Convert.ToString(row["Status"]));
            }
            text.AppendLine();
            text.AppendLine("PLANS");
            foreach (DataRow row in DataStore.Plans.Select("", "PlanId"))
            {
                text.AppendLine("  " + Convert.ToString(row["PlanName"]) + "  " + DataStore.Money(row["Price"]) + " / " + Convert.ToString(row["Period"]));
                string features = Convert.ToString(row["Features"]);
                if (features.Length > 0)
                    text.AppendLine("    " + features.Replace("\n", " | "));
            }
            text.AppendLine();
            text.AppendLine("PAYMENTS");
            text.AppendLine(Pad("Member", 22) + Pad("Plan", 16) + Pad("Amount", 12) + Pad("Method", 16) + Pad("Date", 16) + "Status");
            foreach (DataRow row in DataStore.Payments.Select("", "PayDate DESC"))
            {
                text.AppendLine(Pad(Convert.ToString(row["MemberName"]), 22)
                    + Pad(Convert.ToString(row["PlanName"]), 16)
                    + Pad(DataStore.Money(row["Amount"]), 12)
                    + Pad(Convert.ToString(row["Method"]), 16)
                    + Pad(DataStore.ShowDate(row["PayDate"]), 16)
                    + Convert.ToString(row["Status"]));
            }
            text.AppendLine();
            text.AppendLine("TRAINER SESSIONS");
            foreach (DataRow row in DataStore.Sessions.Select("", "SessionWhen"))
            {
                text.AppendLine("  " + Pad(DataStore.ShowDateTime(row["SessionWhen"]), 28)
                    + Pad(Convert.ToString(row["MemberName"]), 22)
                    + Convert.ToString(row["Trainer"]));
            }
            text.AppendLine();
            text.AppendLine("CHECK-INS");
            foreach (DataRow row in DataStore.CheckIns.Select("", "CheckInTime DESC"))
            {
                text.AppendLine("  " + Pad(DataStore.ShowDateTime(row["CheckInTime"]), 28)
                    + Pad(Convert.ToString(row["MemberName"]), 22)
                    + Convert.ToString(row["AccessType"]));
            }
            text.AppendLine();
            text.AppendLine("Data file: " + DataStore.FilePath);
            return text.ToString();
        }

        static string Pad(string value, int width)
        {
            if (value == null)
                value = "";
            if (value.Length > width - 1)
                value = value.Substring(0, width - 1);
            return value.PadRight(width);
        }

        void Print()
        {
            PrintPreviewDialog viewer = new PrintPreviewDialog();
            viewer.Document = document;
            viewer.Width = 900;
            viewer.Height = 700;
            viewer.ShowDialog(this);
        }

        void Export()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Export report";
            dialog.Filter = "Text report (*.txt)|*.txt";
            dialog.FileName = "FitTrackReport_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            File.WriteAllText(dialog.FileName, preview.Text);
            MessageBox.Show(this, "Report exported:\n" + dialog.FileName, "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Font headerFont = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font sectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9F);
            float left = e.MarginBounds.Left;
            float top = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;
            float y = top;

            graphics.DrawString("FITTRACK", headerFont, Brushes.DarkGreen, left, y);
            y += 28;
            graphics.DrawString("Membership Report    " + DateTime.Now.ToString("MMM dd, yyyy h:mm tt"), bodyFont, Brushes.Black, left, y);
            y += 18;
            graphics.DrawLine(Pens.DarkGreen, left, y, left + width, y);
            y += 12;

            string[] titles = new string[] { "MEMBERS", "PAYMENTS", "TRAINER SESSIONS", "CHECK-INS" };
            DataRow[][] groups = new DataRow[][] { members, payments, sessions, checkIns };

            while (printSection < groups.Length)
            {
                if (y > e.MarginBounds.Bottom - 60)
                {
                    graphics.DrawString("Page " + pageNumber, bodyFont, Brushes.Gray, left, e.MarginBounds.Bottom - 16);
                    e.HasMorePages = true;
                    pageNumber++;
                    return;
                }
                if (printRow == 0)
                {
                    graphics.DrawString(titles[printSection], sectionFont, Brushes.Black, left, y);
                    y += 20;
                    graphics.DrawString(SectionHeader(printSection), bodyFont, Brushes.DimGray, left, y);
                    y += 16;
                }
                DataRow[] rows = groups[printSection];
                while (printRow < rows.Length)
                {
                    if (y > e.MarginBounds.Bottom - 40)
                    {
                        graphics.DrawString("Page " + pageNumber, bodyFont, Brushes.Gray, left, e.MarginBounds.Bottom - 16);
                        e.HasMorePages = true;
                        pageNumber++;
                        return;
                    }
                    graphics.DrawString(SectionLine(printSection, rows[printRow]), bodyFont, Brushes.Black, left, y);
                    y += 16;
                    printRow++;
                }
                if (rows.Length == 0)
                {
                    graphics.DrawString("  No records.", bodyFont, Brushes.Gray, left, y);
                    y += 16;
                }
                y += 12;
                printSection++;
                printRow = 0;
            }

            graphics.DrawString("Page " + pageNumber, bodyFont, Brushes.Gray, left, e.MarginBounds.Bottom - 16);
            e.HasMorePages = false;
        }

        static string SectionHeader(int section)
        {
            if (section == 0)
                return "Name                         Plan                  Start            Expiry           Status";
            if (section == 1)
                return "Member                    Plan              Amount     Method          Date             Status";
            if (section == 2)
                return "When                          Member                  Trainer";
            return "When                          Member                  Access";
        }

        static string SectionLine(int section, DataRow row)
        {
            if (section == 0)
            {
                return Fit(Convert.ToString(row["FullName"]), 28)
                    + Fit(Convert.ToString(row["PlanName"]), 22)
                    + Fit(DataStore.ShowDate(row["StartDate"]), 17)
                    + Fit(DataStore.ShowDate(row["ExpiryDate"]), 17)
                    + Convert.ToString(row["Status"]);
            }
            if (section == 1)
            {
                return Fit(Convert.ToString(row["MemberName"]), 26)
                    + Fit(Convert.ToString(row["PlanName"]), 18)
                    + Fit(DataStore.Money(row["Amount"]), 11)
                    + Fit(Convert.ToString(row["Method"]), 16)
                    + Fit(DataStore.ShowDate(row["PayDate"]), 17)
                    + Convert.ToString(row["Status"]);
            }
            if (section == 2)
            {
                return Fit(DataStore.ShowDateTime(row["SessionWhen"]), 30)
                    + Fit(Convert.ToString(row["MemberName"]), 24)
                    + Convert.ToString(row["Trainer"]);
            }
            return Fit(DataStore.ShowDateTime(row["CheckInTime"]), 30)
                + Fit(Convert.ToString(row["MemberName"]), 24)
                + Convert.ToString(row["AccessType"]);
        }

        static string Fit(string value, int width)
        {
            if (value == null)
                value = "";
            if (value.Length > width - 1)
                value = value.Substring(0, width - 1);
            return value.PadRight(width);
        }

        static Button MakeButton(string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(110, 32);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.Black;
            button.ForeColor = Color.White;
            return button;
        }
    }
}
