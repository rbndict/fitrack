using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class FitTrackTheme
    {
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);
        public static readonly Color NavySoft = Color.FromArgb(30, 41, 59);
        public static readonly Color Gold = Color.FromArgb(234, 179, 8);
        public static readonly Color GoldDark = Color.FromArgb(202, 138, 4);
        public static readonly Color PageBg = Color.FromArgb(248, 250, 252);
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextMuted = Color.FromArgb(71, 85, 105);
        public static readonly Color TextOnLight = Color.FromArgb(30, 41, 59);

        public static readonly Font FontTitle = new Font("Segoe UI", 26F, FontStyle.Bold);
        public static readonly Font FontHero = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 10F);
        public static readonly Font FontSmall = new Font("Segoe UI", 9F);
        public static readonly Font FontCaption = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        public static readonly Font FontToolbar = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        public static readonly Font FontNav = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        public static void StylePrimaryButton(Button button)
        {
            if (button == null)
                return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Gold;
            button.ForeColor = Navy;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Height = Math.Max(button.Height, 38);
            RoundButton(button, 10);
        }

        public static void StyleSecondaryButton(Button button)
        {
            if (button == null)
                return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Navy;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = NavySoft;
            button.ForeColor = Color.White;
            button.Font = FontNav;
            button.Cursor = Cursors.Hand;
            RoundButton(button, 10);
        }

        public static void StyleGhostButton(Button button)
        {
            if (button == null)
                return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Color.White;
            button.ForeColor = Navy;
            button.Font = FontNav;
            button.Cursor = Cursors.Hand;
            RoundButton(button, 8);
        }

        public static void StyleNavTab(Button button, bool active)
        {
            if (button == null)
                return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            button.FlatAppearance.BorderSize = active ? 0 : 1;
            button.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.AutoSize = false;
            int textWidth = TextRenderer.MeasureText(button.Text, button.Font).Width;
            button.Size = new Size(Math.Max(96, textWidth + 20), 32);
            button.Padding = new Padding(0);
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.TabStop = true;
            button.UseVisualStyleBackColor = false;
            if (active)
            {
                button.BackColor = Gold;
                button.ForeColor = Navy;
                button.FlatAppearance.MouseOverBackColor = Gold;
                button.FlatAppearance.MouseDownBackColor = GoldDark;
            }
            else
            {
                // Transparent WinForms buttons often ignore clicks; match header background.
                button.BackColor = Color.White;
                button.ForeColor = Navy;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            }
        }

        public static void EnsurePlanCardShell(Panel card, Image image)
        {
            if (card == null)
                return;
            card.BackgroundImage = null;
            card.BackColor = CardBg;
            if (!object.Equals(card.Tag, "planShell"))
            {
                card.Tag = "planShell";
                card.Paint += delegate(object s, PaintEventArgs e)
                {
                    Panel p = (Panel)s;
                    Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                    using (GraphicsPath path = RoundedRect(r, 12))
                    using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.DrawPath(pen, path);
                    }
                };
            }
            PictureBox pic = null;
            foreach (Control c in card.Controls)
            {
                if (c.Name == "planCardImage")
                    pic = c as PictureBox;
            }
            if (pic == null)
            {
                pic = new PictureBox();
                pic.Name = "planCardImage";
                card.Controls.Add(pic);
            }
            bool landscape = image != null && image.Width >= image.Height;
            pic.SizeMode = landscape ? PictureBoxSizeMode.StretchImage : PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.FromArgb(30, 41, 59);
            pic.Image = image;
        }

        public static Panel CreateGymPlanAboutCard(DataRow plan, Image image, int width, int height, Action<int> onEdit)
        {
            Panel card = new Panel();
            card.Size = new Size(Math.Max(160, width), Math.Max(220, height));
            card.BackColor = CardBg;
            if (plan != null)
                card.Tag = DataStore.ToInt(plan["PlanId"]);
            EnsurePlanCardShell(card, image);
            if (plan == null)
                return card;

            string planName = Convert.ToString(plan["PlanName"]);
            string priceText = DataStore.Money(plan["Price"]);
            string period = Convert.ToString(plan["Period"]);
            string features = Convert.ToString(plan["Features"]);
            if (features == null)
                features = "";
            features = features.Replace("\r\n", "\n");

            Label lblName = new Label();
            lblName.Name = "planName";
            lblName.Text = planName;
            lblName.ForeColor = Navy;
            lblName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblName.BackColor = Color.Transparent;
            lblName.AutoSize = false;

            Label lblPrice = new Label();
            lblPrice.Name = "planPrice";
            lblPrice.Text = priceText;
            lblPrice.ForeColor = Navy;
            lblPrice.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPrice.BackColor = Color.Transparent;
            lblPrice.AutoSize = false;
            lblPrice.UseCompatibleTextRendering = true;

            Label lblPeriod = new Label();
            lblPeriod.Name = "planPeriod";
            lblPeriod.Text = "per " + (period.Length > 0 ? period : "month");
            lblPeriod.ForeColor = TextMuted;
            lblPeriod.Font = FontSmall;
            lblPeriod.BackColor = Color.Transparent;
            lblPeriod.AutoSize = false;
            lblPeriod.UseCompatibleTextRendering = true;

            Label lblHead = new Label();
            lblHead.Name = "planIncludedHead";
            lblHead.Text = "What's included";
            lblHead.ForeColor = GoldDark;
            lblHead.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblHead.BackColor = Color.Transparent;
            lblHead.AutoSize = false;

            Label lblFeatures = new Label();
            lblFeatures.Name = "planFeatures";
            lblFeatures.Text = features;
            lblFeatures.ForeColor = TextOnLight;
            lblFeatures.Font = FontSmall;
            lblFeatures.BackColor = Color.Transparent;
            lblFeatures.AutoSize = false;
            lblFeatures.UseCompatibleTextRendering = true;

            Button btnEdit = new Button();
            btnEdit.Name = "planEdit";
            btnEdit.Text = "Edit plan";
            StyleGhostButton(btnEdit);
            if (onEdit != null)
            {
                int planId = DataStore.ToInt(plan["PlanId"]);
                btnEdit.Click += delegate { onEdit(planId); };
            }

            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblPeriod);
            card.Controls.Add(lblHead);
            card.Controls.Add(lblFeatures);
            card.Controls.Add(btnEdit);
            LayoutGymPlanAboutCard(card);
            return card;
        }

        public static void LayoutGymPlanAboutCard(Panel card)
        {
            if (card == null)
                return;
            int pad = 10;
            int w = card.Width;
            int h = card.Height;
            int innerW = Math.Max(60, w - pad * 2);
            int imgH = (int)Math.Round(innerW * 9f / 16f);
            int imgMax = Math.Max(88, (int)Math.Round(h * 0.26));
            if (imgMax > 118)
                imgMax = 118;
            if (imgH > imgMax)
                imgH = imgMax;
            if (imgH < 72)
                imgH = 72;

            PictureBox pic = null;
            foreach (Control c in card.Controls)
            {
                PictureBox pb = c as PictureBox;
                if (pb != null && pb.Name == "planCardImage")
                    pic = pb;
            }
            if (pic != null)
            {
                pic.SetBounds(0, 0, w, imgH);
                Image img = pic.Image;
                bool landscape = img != null && img.Width >= img.Height;
                pic.SizeMode = landscape ? PictureBoxSizeMode.StretchImage : PictureBoxSizeMode.Zoom;
                pic.SendToBack();
            }

            Label lblName = card.Controls["planName"] as Label;
            Label lblPrice = card.Controls["planPrice"] as Label;
            Label lblPeriod = card.Controls["planPeriod"] as Label;
            Label lblHead = card.Controls["planIncludedHead"] as Label;
            Label lblFeatures = card.Controls["planFeatures"] as Label;
            Button btnEdit = card.Controls["planEdit"] as Button;

            int y = imgH + 6;
            if (lblName != null)
            {
                lblName.SetBounds(pad, y, innerW, 22);
                lblName.BringToFront();
            }
            y += 24;
            if (lblPrice != null)
            {
                lblPrice.SetBounds(pad, y, innerW, 28);
                lblPrice.TextAlign = ContentAlignment.MiddleLeft;
                lblPrice.BringToFront();
            }
            y += 30;
            if (lblPeriod != null)
            {
                lblPeriod.SetBounds(pad, y, innerW, 18);
                lblPeriod.TextAlign = ContentAlignment.MiddleLeft;
                lblPeriod.BringToFront();
            }
            y += 22;
            if (lblHead != null)
            {
                lblHead.SetBounds(pad, y, innerW, 18);
                lblHead.BringToFront();
            }
            y += 18;
            int editH = 30;
            int featTop = y;
            int featBottom = h - pad - editH - 6;
            if (lblFeatures != null)
            {
                int featH = Math.Max(48, featBottom - featTop);
                int textNeed = MeasureMultilineHeight(lblFeatures.Text, lblFeatures.Font, innerW);
                if (textNeed > featH)
                    featH = Math.Min(textNeed + 4, featBottom - featTop);
                lblFeatures.SetBounds(pad, featTop, innerW, featH);
                lblFeatures.BringToFront();
            }
            if (btnEdit != null)
            {
                btnEdit.SetBounds(pad, h - pad - editH, innerW, editH);
                btnEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                btnEdit.BringToFront();
            }
        }

        static int MeasureMultilineHeight(string text, Font font, int maxWidth)
        {
            if (string.IsNullOrEmpty(text))
                return 18;
            Size size = TextRenderer.MeasureText(text, font, new Size(maxWidth, 800),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            return size.Height;
        }

        public static void StylePlanAboutLabel(Label label, bool heading)
        {
            if (label == null)
                return;
            label.BackColor = Color.Transparent;
            if (heading)
            {
                label.ForeColor = GoldDark;
                label.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }
            else if (label.Font.Size >= 16F)
            {
                label.ForeColor = Navy;
                label.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            }
            else if (label.Font != null && label.Font.Size >= 12F && label.Font.Size < 16F)
            {
                label.ForeColor = Navy;
                label.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            }
            else
            {
                label.ForeColor = TextOnLight;
                label.Font = FontBody;
            }
        }

        public static Panel CreateStatCard()
        {
            Panel card = new Panel();
            card.BackColor = CardBg;
            card.Paint += delegate(object s, PaintEventArgs e)
            {
                Panel p = (Panel)s;
                Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (GraphicsPath path = RoundedRect(r, 10))
                using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            };
            return card;
        }

        public static void StyleGroupCard(GroupBox box)
        {
            if (box == null)
                return;
            box.BackColor = CardBg;
            box.ForeColor = Navy;
            box.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            box.Paint += CardPaint;
        }

        /// <summary>Group card without caption band (no title strip at top).</summary>
        public static void StyleGroupCardFlush(GroupBox box)
        {
            if (box == null)
                return;
            box.BackColor = PageBg;
            box.ForeColor = Navy;
            box.Font = FontBody;
            box.Text = "";
            box.Paint += CardPaintFlush;
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            if (grid == null)
                return;
            grid.BackgroundColor = CardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.DefaultCellStyle.Font = FontBody;
            grid.DefaultCellStyle.ForeColor = TextOnLight;
            grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 243, 199);
            grid.DefaultCellStyle.SelectionForeColor = Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.GridColor = Color.FromArgb(203, 213, 225);
            grid.RowTemplate.Height = 34;
            grid.ScrollBars = ScrollBars.Vertical;
        }

        public static Panel WrapGridCard(DataGridView grid, string title)
        {
            if (grid != null && grid.Parent != null)
                grid.Parent.Controls.Remove(grid);
            Panel shell = new Panel();
            shell.BackColor = CardBg;
            shell.Padding = new Padding(1);
            shell.Paint += delegate(object s, PaintEventArgs e)
            {
                Panel p = (Panel)s;
                Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (GraphicsPath path = RoundedRect(r, 12))
                using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            };
            if (title != null && title.Length > 0)
            {
                Label hdr = new Label();
                hdr.Text = title;
                hdr.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                hdr.ForeColor = Navy;
                hdr.Dock = DockStyle.Top;
                hdr.Height = 32;
                hdr.Padding = new Padding(12, 8, 0, 0);
                shell.Controls.Add(hdr);
            }
            if (grid != null)
            {
                grid.Dock = DockStyle.Fill;
                shell.Controls.Add(grid);
            }
            return shell;
        }

        /// <summary>Reuses or creates the rounded outline shell that hosts a grid on parent.</summary>
        public static Panel EnsureGridOutlineHost(Control parent, Panel existing, DataGridView grid)
        {
            if (grid == null)
                return existing;
            Panel shell = existing;
            if (shell == null || shell.Parent != parent)
            {
                if (shell != null)
                    shell.Dispose();
                shell = WrapGridCard(grid, null);
                if (parent != null)
                    parent.Controls.Add(shell);
            }
            else if (grid.Parent != shell)
            {
                if (grid.Parent != null)
                    grid.Parent.Controls.Remove(grid);
                grid.Dock = DockStyle.Fill;
                shell.Controls.Add(grid);
            }
            return shell;
        }

        public static void DrawImageCover(Graphics graphics, Image image, Rectangle dest)
        {
            if (image == null || dest.Width <= 0 || dest.Height <= 0)
                return;
            float scale = Math.Max((float)dest.Width / image.Width, (float)dest.Height / image.Height);
            int w = (int)Math.Ceiling(image.Width * scale);
            int h = (int)Math.Ceiling(image.Height * scale);
            int x = dest.X + (dest.Width - w) / 2;
            int y = dest.Y + (dest.Height - h) / 2;
            graphics.DrawImage(image, new Rectangle(x, y, w, h));
        }

        public static void StyleLabelHero(Label label, bool light)
        {
            if (label == null)
                return;
            label.ForeColor = light ? Color.White : Navy;
        }

        static void RoundButton(Button button, int radius)
        {
            button.Resize += delegate
            {
                using (GraphicsPath path = RoundedRect(button.ClientRectangle, radius))
                {
                    button.Region = new Region(path);
                }
            };
            button.PerformLayout();
            using (GraphicsPath path = RoundedRect(button.ClientRectangle, radius))
                button.Region = new Region(path);
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        static void CardPaint(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 10, box.Width - 1, box.Height - 12);
            using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
            using (GraphicsPath path = RoundedRect(r, 12))
            using (SolidBrush fill = new SolidBrush(CardBg))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        static void CardPaintFlush(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
            using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
            using (GraphicsPath path = RoundedRect(r, 12))
            using (SolidBrush fill = new SolidBrush(CardBg))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        public const int PlanCardHeight = 228;
        const int PlanCardImageMin = 130;

        public static Panel CreateDestinationCard(string title, string subtitle, Image image, int width, int height)
        {
            if (height < 180)
                height = PlanCardHeight;

            int imageHeight = Math.Max(PlanCardImageMin, height - 72);
            bool landscape = image != null && image.Width > image.Height;
            if (landscape)
                imageHeight = Math.Max(108, Math.Min(imageHeight, (int)(width * 9f / 16f) + 4));

            Panel card = new Panel();
            card.Size = new Size(width, height);
            card.Margin = new Padding(8, 4, 8, 4);
            card.BackColor = CardBg;
            card.Cursor = Cursors.Hand;

            PictureBox pic = new PictureBox();
            pic.Dock = DockStyle.Top;
            pic.Height = imageHeight;
            pic.BackColor = Color.FromArgb(30, 41, 59);
            pic.SizeMode = landscape ? PictureBoxSizeMode.StretchImage : PictureBoxSizeMode.Zoom;
            pic.WaitOnLoad = true;
            if (image != null)
                pic.Image = image;

            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = CardBg;
            footer.Padding = new Padding(12, 8, 12, 8);
            Label lbl = new Label();
            lbl.Text = title;
            lbl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lbl.ForeColor = Navy;
            lbl.Dock = DockStyle.Top;
            lbl.Height = 22;
            Label sub = new Label();
            sub.Text = subtitle;
            sub.Font = FontCaption;
            sub.ForeColor = TextOnLight;
            sub.Dock = DockStyle.Top;
            sub.Height = 20;
            footer.Controls.Add(sub);
            footer.Controls.Add(lbl);

            card.Controls.Add(footer);
            card.Controls.Add(pic);

            card.Paint += delegate(object s, PaintEventArgs e)
            {
                Panel p = (Panel)s;
                Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (GraphicsPath path = RoundedRect(r, 12))
                using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            };
            return card;
        }

        public static void ApplyHeroBackground(Panel hero, Image image)
        {
            ApplyHeroBackground(hero, image, ImageLayout.Zoom);
        }

        public static void ApplyHeroBackground(Panel hero, Image image, ImageLayout layout)
        {
            if (hero == null)
                return;
            if (image != null)
            {
                hero.BackgroundImage = image;
                hero.BackgroundImageLayout = layout;
            }
            hero.BackColor = Navy;
        }

        /// <summary>Full image visible inside hero (SizeMode.Zoom); use with height from BannerHeightForWidth.</summary>
        public static void ApplyHeroPicture(Panel hero, Image image)
        {
            if (hero == null)
                return;
            hero.BackgroundImage = null;
            hero.BackColor = Navy;
            PictureBox pic = null;
            foreach (Control c in hero.Controls)
            {
                if (c.Name == "heroPicture")
                    pic = c as PictureBox;
            }
            if (pic == null)
            {
                pic = new PictureBox();
                pic.Name = "heroPicture";
                pic.Dock = DockStyle.Fill;
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = Navy;
                hero.Controls.Add(pic);
                pic.SendToBack();
            }
            pic.Image = image;
        }
    }
}