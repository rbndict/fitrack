using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitTrackTPS
{
    public class LoginForm : Form
    {
        bool registerMode;
        Panel header;
        Panel userPanel;
        Button btnModeLogin;
        Button btnModeRegister;
        Panel card;
        Label lblTitle;
        Label lblError;
        TextBox txtUser;
        TextBox txtPass;
        TextBox txtConfirm;
        Label lblConfirm;
        Button btnSubmit;

        public LoginForm()
        {
            Text = "FitTrack - Sign in";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(720, 480);
            MinimumSize = new Size(640, 440);
            BackColor = FitTrackTheme.PageBg;
            Font = FitTrackTheme.FontBody;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 84;
            header.BackColor = Color.White;
            header.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(226, 232, 240)))
                    e.Graphics.DrawLine(line, 0, header.Height - 1, header.Width, header.Height - 1);
            };
            Controls.Add(header);

            Label brand = new Label();
            brand.Text = "FitTrack";
            brand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            brand.ForeColor = FitTrackTheme.Navy;
            brand.AutoSize = true;
            brand.Location = new Point(24, 22);
            header.Controls.Add(brand);

            Label tag = new Label();
            tag.Text = "Every rep, a better experience";
            tag.Font = new Font("Segoe UI", 9F);
            tag.ForeColor = FitTrackTheme.TextMuted;
            tag.AutoSize = true;
            tag.Location = new Point(24, 48);
            header.Controls.Add(tag);

            userPanel = new Panel();
            userPanel.BackColor = Color.White;
            userPanel.Height = 84;
            header.Controls.Add(userPanel);

            btnModeLogin = new Button();
            btnModeLogin.Text = "Log in";
            btnModeLogin.Size = new Size(84, 32);
            btnModeLogin.Cursor = Cursors.Hand;
            btnModeLogin.Click += delegate { SetRegisterMode(false); };

            btnModeRegister = new Button();
            btnModeRegister.Text = "Register";
            btnModeRegister.Size = new Size(92, 32);
            btnModeRegister.Cursor = Cursors.Hand;
            btnModeRegister.Click += delegate { SetRegisterMode(true); };

            userPanel.Controls.Add(btnModeLogin);
            userPanel.Controls.Add(btnModeRegister);

            card = new Panel();
            card.BackColor = Color.White;
            card.Size = new Size(380, 300);
            card.Paint += delegate(object s, PaintEventArgs e)
            {
                Panel p = (Panel)s;
                Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (GraphicsPath path = FitTrackTheme.RoundedRect(r, 12))
                using (Pen pen = new Pen(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            };
            Controls.Add(card);
            card.BringToFront();

            lblTitle = new Label();
            lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitle.ForeColor = FitTrackTheme.Navy;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 20);
            card.Controls.Add(lblTitle);

            lblError = new Label();
            lblError.ForeColor = Color.FromArgb(185, 28, 28);
            lblError.Font = FitTrackTheme.FontSmall;
            lblError.AutoSize = false;
            lblError.Size = new Size(332, 32);
            lblError.Location = new Point(24, 48);
            card.Controls.Add(lblError);

            Label lblUser = FieldLabel("Username", 24, 86);
            card.Controls.Add(lblUser);
            txtUser = FieldBox(24, 106, 332);
            card.Controls.Add(txtUser);

            Label lblPass = FieldLabel("Password", 24, 142);
            card.Controls.Add(lblPass);
            txtPass = FieldBox(24, 162, 332);
            txtPass.UseSystemPasswordChar = true;
            card.Controls.Add(txtPass);

            lblConfirm = FieldLabel("Confirm password", 24, 198);
            txtConfirm = FieldBox(24, 218, 332);
            txtConfirm.UseSystemPasswordChar = true;
            card.Controls.Add(lblConfirm);
            card.Controls.Add(txtConfirm);

            btnSubmit = new Button();
            btnSubmit.Size = new Size(332, 36);
            btnSubmit.Location = new Point(24, 252);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Click += delegate { Submit(); };
            card.Controls.Add(btnSubmit);

            AcceptButton = btnSubmit;
            Resize += delegate { LayoutChrome(); };
            Shown += delegate { LayoutChrome(); txtUser.Focus(); };
            SetRegisterMode(false);
        }

        static Label FieldLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.ForeColor = FitTrackTheme.TextMuted;
            label.Font = FitTrackTheme.FontSmall;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            return label;
        }

        static TextBox FieldBox(int x, int y, int w)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Width = w;
            return box;
        }

        void LayoutChrome()
        {
            int gap = 8;
            int panelW = btnModeLogin.Width + gap + btnModeRegister.Width;
            userPanel.Width = panelW;
            userPanel.Location = new Point(header.Width - 24 - panelW, 0);
            btnModeLogin.Location = new Point(0, 26);
            btnModeRegister.Location = new Point(btnModeLogin.Right + gap, 26);

            card.Location = new Point(Math.Max(24, (ClientSize.Width - card.Width) / 2),
                header.Bottom + Math.Max(24, (ClientSize.Height - header.Height - card.Height) / 2));
        }

        void SetRegisterMode(bool register)
        {
            registerMode = register;
            lblError.Text = "";
            lblTitle.Text = registerMode ? "Create your account" : "Sign in to FitTrack";
            btnSubmit.Text = registerMode ? "Create account" : "Log in";
            lblConfirm.Visible = registerMode;
            txtConfirm.Visible = registerMode;
            if (registerMode)
            {
                FitTrackTheme.StylePrimaryButton(btnModeRegister);
                FitTrackTheme.StyleGhostButton(btnModeLogin);
                card.Height = 300;
                btnSubmit.Location = new Point(24, 252);
            }
            else
            {
                FitTrackTheme.StylePrimaryButton(btnModeLogin);
                FitTrackTheme.StyleGhostButton(btnModeRegister);
                card.Height = 260;
                btnSubmit.Location = new Point(24, 212);
            }
            FitTrackTheme.StylePrimaryButton(btnSubmit);
            LayoutChrome();
        }

        void Submit()
        {
            lblError.Text = "";
            string error;
            bool ok;
            if (registerMode)
                ok = UserAccount.TryRegister(txtUser.Text, txtPass.Text, txtConfirm.Text, out error);
            else
                ok = UserAccount.TryLogin(txtUser.Text, txtPass.Text, out error);
            if (!ok)
            {
                lblError.Text = error;
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}