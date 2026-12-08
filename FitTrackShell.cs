using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitTrackTPS
{
    /// <summary>AeroEase-style shell: full-width header + scrollable content area.</summary>
    static class FitTrackShell
    {
        public static Panel Header;
        public static Panel ToolbarStrip;
        public static Panel ContentHost;
        public static Label lblTagline;
        static Panel brandPanel;
        static Panel userPanel;
        static Label headerBrand;
        static Panel headerLogo;

        public const int PageMargin = 24;
        public const int HeroHeight = 312;
        const int HeaderMainHeight = 84;
        const int BrandReserveWidth = 292;
        const int RightReserveWidth = 268;
        const int HeaderSidePadding = 20;
        const int NavButtonHeight = 32;
        public const int PageHeroHeight = 192;
        const int MemberStatRowHeight = 132;
        const int MemberFilterHeight = 32;
        static Panel[] memberStatCards;
        static GroupBox memberStatsGroup;
        static Label memberListTitle;
        static Label plansSectionTitle;
        static Label paymentsSectionTitle;
        static Panel sessionsCalendarHost;
        static Panel sessionsGridHost;
        static Panel memberGridHost;
        static Panel paymentsGridHost;

        static readonly string[] NavButtonNames = new string[]
        {
            "btnDashboard", "btnMembers", "btnPlansPayments", "btnTrainerSessions"
        };
        static readonly string[] NavHeaderCaptions = new string[]
        {
            "Dashboard", "Members", "Plans", "Sessions"
        };

        public static void Apply(Form form, FitTrackPage page, Control legacySidebar, GroupBox legacyNav,
            Panel legacyTopBar, Label brand, Label welcome, Button btnDashboard, Button btnMembers,
            Button btnPlansPayments, Button btnTrainerSessions, Button btnLogout)
        {
            form.BackColor = FitTrackTheme.PageBg;
            form.Font = FitTrackTheme.FontBody;
            form.MinimumSize = new Size(1024, 640);
            form.AutoScroll = false;

            if (legacySidebar != null)
                legacySidebar.Visible = false;
            if (legacyTopBar != null)
            {
                legacyTopBar.Visible = false;
                legacyTopBar.SendToBack();
            }
            if (legacyNav != null)
                legacyNav.Visible = false;

            Header = new Panel();
            Header.Name = "panelModernHeader";
            Header.Dock = DockStyle.Top;
            Header.Height = 118;
            Header.BackColor = Color.White;
            form.Controls.Add(Header);
            Header.BringToFront();

            Header.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(226, 232, 240)))
                    e.Graphics.DrawLine(line, 0, Header.Height - 1, Header.Width, Header.Height - 1);
            };

            brandPanel = new Panel();
            brandPanel.Name = "panelBrand";
            brandPanel.BackColor = Color.White;
            brandPanel.Size = new Size(BrandReserveWidth, HeaderMainHeight);
            brandPanel.Location = new Point(HeaderSidePadding, 4);
            Header.Controls.Add(brandPanel);

            headerLogo = new Panel();
            headerLogo.Size = new Size(40, 40);
            headerLogo.BackColor = FitTrackTheme.Navy;
            headerLogo.Paint += PaintBarbellLogo;
            brandPanel.Controls.Add(headerLogo);

            headerBrand = brand;
            if (brand != null)
            {
                brand.Parent = brandPanel;
                brand.Visible = true;
                brand.Location = new Point(50, 4);
                brand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                brand.ForeColor = FitTrackTheme.Navy;
                brand.Text = "FitTrack";
                brand.AutoSize = true;
                brand.MaximumSize = new Size(240, 0);
            }

            lblTagline = new Label();
            lblTagline.Text = "Every rep, a better experience";
            lblTagline.Font = new Font("Segoe UI", 9F);
            lblTagline.ForeColor = FitTrackTheme.TextMuted;
            lblTagline.MaximumSize = new Size(236, 36);
            lblTagline.AutoSize = true;
            lblTagline.UseCompatibleTextRendering = true;
            brandPanel.Controls.Add(lblTagline);

            userPanel = new Panel();
            userPanel.Name = "panelUser";
            userPanel.BackColor = Color.White;
            userPanel.Height = HeaderMainHeight;
            userPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Header.Controls.Add(userPanel);

            Panel navHost = new Panel();
            navHost.Name = "panelNavHost";
            navHost.Height = NavButtonHeight;
            navHost.BackColor = Color.White;
            navHost.Anchor = AnchorStyles.Top;
            Header.Controls.Add(navHost);

            Button[] navButtons = PrepareHeaderNavButtons(navHost, page, btnDashboard, btnMembers,
                btnPlansPayments, btnTrainerSessions);
            WireMainNavigation(form, page, navButtons, btnLogout);

            if (welcome != null)
            {
                welcome.Parent = userPanel;
                welcome.Visible = true;
                welcome.Text = UserAccount.WelcomeText;
                welcome.Font = FitTrackTheme.FontCaption;
                welcome.ForeColor = FitTrackTheme.TextOnLight;
                welcome.AutoSize = true;
                welcome.TextAlign = ContentAlignment.MiddleRight;
            }

            if (btnLogout != null)
            {
                btnLogout.Parent = userPanel;
                btnLogout.Visible = true;
                btnLogout.Text = "Log out";
                btnLogout.Size = new Size(84, 32);
                FitTrackTheme.StylePrimaryButton(btnLogout);
            }

            EnableFullAccessForSession(navButtons, btnLogout);

            ToolbarStrip = new Panel();
            ToolbarStrip.Name = "panelToolbar";
            ToolbarStrip.Dock = DockStyle.Bottom;
            ToolbarStrip.Height = 34;
            ToolbarStrip.BackColor = Color.FromArgb(241, 245, 249);
            Header.Controls.Add(ToolbarStrip);

            ContentHost = new Panel();
            ContentHost.Name = "panelContentHost";
            ContentHost.Dock = DockStyle.Fill;
            ContentHost.AutoScroll = true;
            ContentHost.BackColor = FitTrackTheme.PageBg;
            memberStatCards = null;
            memberStatsGroup = null;
            memberListTitle = null;
            plansSectionTitle = null;
            paymentsSectionTitle = null;
            sessionsCalendarHost = null;
            sessionsGridHost = null;
            memberGridHost = null;
            paymentsGridHost = null;
            form.Controls.Add(ContentHost);
            ContentHost.BringToFront();
            Header.BringToFront();

            ReparentToContent(form);
            NormalizeContentPositions();

            EventHandler headerLayout = delegate
            {
                LayoutBrandBlock();
                LayoutHeader(navHost, navButtons, welcome, btnLogout);
            };
            form.Resize += headerLayout;
            Header.Resize += headerLayout;
            headerLayout(null, EventArgs.Empty);
        }

        static void LayoutBrandBlock()
        {
            if (brandPanel == null || lblTagline == null)
                return;
            int textLeft = 50;
            if (headerBrand != null)
            {
                headerBrand.Location = new Point(textLeft, 4);
                lblTagline.Location = new Point(textLeft, headerBrand.Bottom + 4);
            }
            else
                lblTagline.Location = new Point(textLeft, 28);

            int blockBottom = lblTagline.Bottom + 2;
            brandPanel.Height = Math.Max(HeaderMainHeight, blockBottom);
            if (headerLogo != null)
            {
                int blockTop = headerBrand != null ? headerBrand.Top : lblTagline.Top;
                int blockH = blockBottom - blockTop;
                headerLogo.Location = new Point(0, blockTop + Math.Max(0, (blockH - headerLogo.Height) / 2));
            }
            lblTagline.BringToFront();
            if (headerBrand != null)
                headerBrand.BringToFront();
            if (headerLogo != null)
                headerLogo.BringToFront();
        }

        static void LayoutHeader(Panel navHost, Button[] navButtons, Label welcome, Button btnLogout)
        {
            Panel headerBar = navHost != null ? navHost.Parent as Panel : null;
            if (headerBar == null)
                headerBar = Header;
            if (headerBar == null || navHost == null)
                return;
            int x = 0;
            int gap = 2;
            int navH = NavButtonHeight;
            for (int i = 0; i < navButtons.Length; i++)
            {
                Button b = navButtons[i];
                if (b == null)
                    continue;
                int buttonWidth = NavButtonWidthFor(b);
                b.Size = new Size(buttonWidth, navH);
                b.Location = new Point(x, 0);
                if (b.Parent != navHost)
                    navHost.Controls.Add(b);
                x += buttonWidth + gap;
            }
            navHost.Width = Math.Max(1, x);
            navHost.Height = navH;
            int navY = (HeaderMainHeight - navH) / 2;
            int headerW = headerBar.Width;
            int navX = (headerW - navHost.Width) / 2;
            if (navX < BrandReserveWidth)
                navX = BrandReserveWidth;
            if (navHost.Width > headerW - BrandReserveWidth - RightReserveWidth)
                navX = BrandReserveWidth;
            else if (navX + navHost.Width > headerW - RightReserveWidth)
                navX = headerW - RightReserveWidth - navHost.Width;
            navHost.Location = new Point(Math.Max(BrandReserveWidth, navX), navY);

            Panel brand = FindHeaderChild(headerBar, "panelBrand");
            Panel user = FindHeaderChild(headerBar, "panelUser");
            if (user != null)
            {
                int logoutW = btnLogout != null ? btnLogout.Width : 92;
                int logoutH = btnLogout != null ? btnLogout.Height : 34;
                int welcomeW = 0;
                int welcomeH = 20;
                if (welcome != null)
                {
                    welcomeW = welcome.PreferredWidth;
                    welcomeH = welcome.Height;
                }
                int userGap = 14;
                int panelW = welcomeW + userGap + logoutW;
                user.Width = panelW;
                user.Location = new Point(headerW - HeaderSidePadding - panelW, 6);
                int midY = (HeaderMainHeight - Math.Max(logoutH, welcomeH)) / 2;
                if (welcome != null)
                {
                    welcome.Location = new Point(0, midY + 2);
                    welcome.BringToFront();
                }
                if (btnLogout != null)
                {
                    btnLogout.Location = new Point(panelW - logoutW, midY);
                    btnLogout.BringToFront();
                }
            }
            if (brand != null)
                brand.BringToFront();
            navHost.BringToFront();
            for (int i = 0; i < navButtons.Length; i++)
            {
                if (navButtons[i] != null)
                    navButtons[i].BringToFront();
            }
        }

        static Panel FindHeaderChild(Panel headerBar, string name)
        {
            if (headerBar == null || name == null)
                return null;
            foreach (Control c in headerBar.Controls)
            {
                if (c.Name == name)
                    return c as Panel;
            }
            return null;
        }

        static Button[] PrepareHeaderNavButtons(Panel navHost, FitTrackPage page, Button btnDashboard,
            Button btnMembers, Button btnPlansPayments, Button btnTrainerSessions)
        {
            Button[] navButtons = new Button[]
            {
                btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions
            };
            FitTrackPage[] pages = new FitTrackPage[]
            {
                FitTrackPage.Dashboard,
                FitTrackPage.Members,
                FitTrackPage.Plans,
                FitTrackPage.Sessions
            };
            if (navHost != null)
                navHost.Controls.Clear();
            for (int i = 0; i < navButtons.Length; i++)
            {
                Button button = navButtons[i];
                if (button == null)
                    continue;
                button.Name = NavButtonNames[i];
                bool active = page == pages[i];
                ReparentNav(button, navHost, NavHeaderCaptions[i], active);
            }
            return navButtons;
        }

        static void WireMainNavigation(Form owner, FitTrackPage page, Button[] navButtons, Button btnLogout)
        {
            if (navButtons == null || navButtons.Length < 4)
                return;
            WireNavTarget(owner, page, navButtons[0], FitTrackPage.Dashboard, delegate { return new Form1(); });
            WireNavTarget(owner, page, navButtons[1], FitTrackPage.Members, delegate { return new Form2(); });
            WireNavTarget(owner, page, navButtons[2], FitTrackPage.Plans, delegate { return new Form3(); });
            WireNavTarget(owner, page, navButtons[3], FitTrackPage.Sessions, delegate { return new Form4(); });
            if (btnLogout != null && !object.Equals(btnLogout.Tag, "logoutWired"))
            {
                btnLogout.Tag = "logoutWired";
                btnLogout.Click += LogoutClickHandler;
                AppUi.EnableAction(btnLogout);
            }
        }

        static void LogoutClickHandler(object sender, EventArgs e)
        {
            Form owner = (sender as Control) != null ? (sender as Control).FindForm() : null;
            if (owner != null)
                AppUi.Logout(owner);
        }

        static void WireNavTarget(Form owner, FitTrackPage current, Button button, FitTrackPage target,
            Func<Form> createForm)
        {
            if (button == null || createForm == null || owner == null)
                return;
            NavClickInfo info = button.Tag as NavClickInfo;
            if (info == null)
            {
                info = new NavClickInfo();
                button.Tag = info;
                button.Click += NavButtonClickHandler;
            }
            info.Owner = owner;
            info.Current = current;
            info.Target = target;
            info.CreateForm = createForm;
            AppUi.EnableAction(button);
        }

        sealed class NavClickInfo
        {
            public Form Owner;
            public FitTrackPage Current;
            public FitTrackPage Target;
            public Func<Form> CreateForm;
        }

        static void NavButtonClickHandler(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;
            NavClickInfo info = button.Tag as NavClickInfo;
            if (info == null)
                return;
            if (info.Current == info.Target)
                return;
            Form owner = info.Owner != null && !info.Owner.IsDisposed ? info.Owner : button.FindForm();
            if (owner == null)
                return;
            AppUi.NavigateTo(owner, info.CreateForm);
        }

        static void PaintBarbellLogo(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Graphics g = e.Graphics;
            int w = ((Control)sender).Width;
            int cy = ((Control)sender).Height / 2;
            using (Pen bar = new Pen(FitTrackTheme.Gold, 3f))
            {
                g.DrawLine(bar, 14, cy, w - 14, cy);
            }
            using (SolidBrush plate = new SolidBrush(FitTrackTheme.Gold))
            {
                g.FillEllipse(plate, 6, cy - 8, 10, 16);
                g.FillEllipse(plate, w - 16, cy - 8, 10, 16);
                g.FillRectangle(plate, 10, cy - 5, 6, 10);
                g.FillRectangle(plate, w - 16, cy - 5, 6, 10);
            }
        }

        public static int InnerWidth(Form form)
        {
            int hostW = ContentHost != null ? ContentHost.ClientSize.Width : form.ClientSize.Width;
            return Math.Max(320, hostW - PageMargin * 2);
        }

        public static void BindLayout(Form form, EventHandler layout)
        {
            if (layout == null)
                return;
            layout(form, EventArgs.Empty);
            form.Resize += layout;
            if (ContentHost != null)
                ContentHost.Resize += layout;
        }

        public static void StyleHero(Panel hero, Image banner)
        {
            if (hero == null)
                return;
            FitTrackTheme.ApplyHeroPicture(hero, banner);
            if (!object.Equals(hero.Tag, "heroStyled"))
            {
                hero.Tag = "heroStyled";
                Panel shade = new Panel();
                shade.Name = "heroShade";
                shade.BackColor = Color.FromArgb(110, 15, 23, 42);
                shade.Dock = DockStyle.Left;
                shade.Width = 300;
                hero.Controls.Add(shade);
                shade.BringToFront();
                hero.Resize += delegate
                {
                    foreach (Control c in hero.Controls)
                    {
                        if (c.Name == "heroPicture")
                            c.SendToBack();
                    }
                    shade.Width = Math.Min(320, Math.Max(220, (int)(hero.Width * 0.34)));
                    foreach (Control c in hero.Controls)
                    {
                        if (c.Name == "heroPicture" || c.Name == "heroShade")
                            continue;
                        c.BringToFront();
                    }
                };
            }
        }

        public static void LayoutHeroText(Panel hero, Label kicker, Label title, Label body, Button btnA, Button btnB)
        {
            if (hero == null)
                return;
            int pad = 40;
            int maxText = Math.Min(520, (int)(hero.Width * 0.5));
            int y = 36;
            if (kicker != null)
            {
                kicker.BackColor = Color.Transparent;
                kicker.Location = new Point(pad, y);
                kicker.AutoSize = true;
                y += kicker.Height + 10;
            }
            if (title != null)
            {
                title.BackColor = Color.Transparent;
                title.Location = new Point(pad, y);
                title.MaximumSize = new Size(maxText, 0);
                title.AutoSize = true;
                y += title.Height + 14;
            }
            if (body != null)
            {
                body.BackColor = Color.Transparent;
                body.Location = new Point(pad, y);
                body.MaximumSize = new Size(maxText, 0);
                body.AutoSize = true;
                y += body.Height + 20;
            }
            int btnH = 36;
            if (btnA != null)
            {
                btnA.Size = new Size(Math.Min(188, btnA.Width), btnH);
                btnA.Location = new Point(pad, y);
            }
            if (btnB != null)
            {
                btnB.Size = new Size(Math.Min(128, btnB.Width), btnH);
                btnB.Location = new Point(btnA != null ? btnA.Right + 10 : pad, y);
            }
            Panel shade = null;
            foreach (Control c in hero.Controls)
            {
                if (c.Name == "heroShade")
                    shade = c as Panel;
                if (c.Name == "heroPicture")
                    c.SendToBack();
                else if (c.Name != "heroShade")
                    c.BringToFront();
            }
            if (shade != null)
                shade.Width = Math.Min(320, Math.Max(220, (int)(hero.Width * 0.34)));
        }

        static void ReparentToContent(Form form)
        {
            List<Control> move = new List<Control>();
            foreach (Control c in form.Controls)
            {
                if (ShouldStayOnForm(c))
                    continue;
                move.Add(c);
            }
            for (int i = 0; i < move.Count; i++)
                move[i].Parent = ContentHost;
        }

        public static void HideDecorIconPanels(Form form)
        {
            if (form == null)
                return;
            HideDecorIconPanelsRecursive(form);
            if (ContentHost != null)
                HideDecorIconPanelsRecursive(ContentHost);
        }

        static void HideDecorIconPanelsRecursive(Control root)
        {
            foreach (Control c in root.Controls)
            {
                Panel p = c as Panel;
                if (p != null && p.BackgroundImage != null && IsDecorScreenshotPanel(p))
                {
                    p.Visible = false;
                    p.BackgroundImage = null;
                }
                if (c.HasChildren)
                    HideDecorIconPanelsRecursive(c);
            }
        }

        static bool IsDecorScreenshotPanel(Panel panel)
        {
            string n = panel.Name ?? "";
            if (n == "panel3" || n == "panelContentHost" || n == "panelPlansHost")
                return false;
            if (n.StartsWith("panelPlan") && n.EndsWith("Card"))
                return true;
            if (n == "panel1" || n == "panel2" || n == "panel4" || n == "panel5"
                || n == "panel6" || n == "panel7" || n == "panel8" || n == "panel9"
                || n == "panel10")
                return true;
            if (panel.Width <= 56 && panel.Height <= 52)
                return true;
            return false;
        }

        static bool ShouldStayOnForm(Control c)
        {
            if (c == null)
                return true;
            string n = c.Name ?? "";
            if (c == Header || c == ContentHost)
                return true;
            if (n == "panelModernHeader" || n == "panelContentHost")
                return true;
            if (n == "panelSidebar" || n == "panelTopBar")
                return true;
            if (n == "groupBoxNavigation")
                return true;
            return false;
        }

        static void NormalizeContentPositions()
        {
            if (ContentHost == null || ContentHost.Controls.Count == 0)
                return;
            int minX = int.MaxValue;
            int minY = int.MaxValue;
            foreach (Control c in ContentHost.Controls)
            {
                if (!c.Visible)
                    continue;
                if (c.Left < minX)
                    minX = c.Left;
                if (c.Top < minY)
                    minY = c.Top;
            }
            if (minX == int.MaxValue)
                return;
            int shiftX = PageMargin - minX;
            int shiftY = PageMargin - minY;
            foreach (Control c in ContentHost.Controls)
            {
                if (!c.Visible)
                    continue;
                c.Left += shiftX;
                c.Top += shiftY;
            }
        }

        static int NavButtonWidthFor(Button button)
        {
            if (button == null)
                return 96;
            int textWidth = TextRenderer.MeasureText(button.Text, button.Font).Width;
            return Math.Max(96, textWidth + 20);
        }

        static void ReparentNav(Button button, Control navHost, string caption, bool active)
        {
            if (button == null)
                return;
            button.Parent = navHost;
            button.Text = caption;
            button.Margin = Padding.Empty;
            button.UseVisualStyleBackColor = false;
            button.Region = null;
            button.Visible = true;
            FitTrackTheme.StyleNavTab(button, active);
            button.Size = new Size(NavButtonWidthFor(button), NavButtonHeight);
            AppUi.EnableAction(button);
        }

        /// <summary>Logged-in users can use every page and tool (no role locks).</summary>
        static void EnableFullAccessForSession(Button[] navButtons, Button btnLogout)
        {
            if (!UserAccount.IsLoggedIn)
                return;
            if (navButtons != null)
            {
                for (int i = 0; i < navButtons.Length; i++)
                    AppUi.EnableAction(navButtons[i]);
            }
            AppUi.EnableAction(btnLogout);
            if (Header != null)
                Header.Enabled = true;
            if (ToolbarStrip != null)
                ToolbarStrip.Enabled = true;
            if (ContentHost != null)
            {
                ContentHost.Enabled = true;
                ContentHost.Visible = true;
            }
        }

        public static void StyleDashboard(Form form, Panel heroPanel, GroupBox statsBox, Label[] statValues, Label[] statCaptions)
        {
            if (statsBox != null)
            {
                FitTrackTheme.StyleGroupCard(statsBox);
                statsBox.BackColor = FitTrackTheme.CardBg;
            }
            for (int i = 0; i < statValues.Length; i++)
            {
                if (statValues[i] != null)
                {
                    statValues[i].ForeColor = FitTrackTheme.Navy;
                    statValues[i].Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                }
                if (i < statCaptions.Length && statCaptions[i] != null)
                {
                    statCaptions[i].ForeColor = FitTrackTheme.TextOnLight;
                    statCaptions[i].Font = FitTrackTheme.FontCaption;
                }
            }
        }

        public static void LayoutDashboard(Form form, Panel hero, GroupBox stats, Label plansKicker, Label plansTitle,
            FlowLayoutPanel plansRow, Panel gridShellA, Panel gridShellB,
            Label heroKicker, Label heroTitle, Label heroBody, Button heroBtnA, Button heroBtnB)
        {
            int y = PageMargin;
            int w = InnerWidth(form);
            int heroH = FitTrackImages.BannerHeightForWidth(w);
            if (hero != null)
            {
                hero.SetBounds(PageMargin, y, w, heroH);
                hero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                LayoutPageHeroBlock(hero, heroKicker, heroTitle, w);
            }
            int belowHero = y + heroH + 16;
            if (heroBody != null)
            {
                if (ContentHost != null && heroBody.Parent != ContentHost)
                    heroBody.Parent = ContentHost;
                heroBody.Location = new Point(PageMargin, belowHero);
                heroBody.MaximumSize = new Size(Math.Max(200, w), 0);
                heroBody.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                belowHero = heroBody.Bottom + 12;
            }
            int btnH = 36;
            if (heroBtnA != null)
            {
                if (ContentHost != null && heroBtnA.Parent != ContentHost)
                    ContentHost.Controls.Add(heroBtnA);
                heroBtnA.Location = new Point(PageMargin, belowHero);
                heroBtnA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            if (heroBtnB != null)
            {
                if (ContentHost != null && heroBtnB.Parent != ContentHost)
                    ContentHost.Controls.Add(heroBtnB);
                int btnBX = heroBtnA != null ? heroBtnA.Right + 10 : PageMargin;
                heroBtnB.Location = new Point(btnBX, belowHero);
                heroBtnB.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            if (heroBtnA != null || heroBtnB != null)
                belowHero += btnH + 16;
            y = belowHero;
            if (stats != null)
            {
                stats.Text = " ";
                stats.SetBounds(PageMargin, y, w, 118);
                stats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                LayoutStatsColumns(stats, w);
            }
            y += 118 + 32;
            if (plansKicker != null)
            {
                plansKicker.Location = new Point(PageMargin, y);
                plansKicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            if (plansTitle != null)
            {
                plansTitle.Location = new Point(PageMargin, y + 22);
                plansTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            y += 56;
            if (plansRow != null)
            {
                plansRow.SetBounds(PageMargin, y, w, FitTrackTheme.PlanCardHeight + 8);
                plansRow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }
            y += FitTrackTheme.PlanCardHeight + 24;
            int half = (w - 16) / 2;
            int gridH = 238;
            if (gridShellA != null)
            {
                gridShellA.SetBounds(PageMargin, y, half, gridH);
                gridShellA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            if (gridShellB != null)
            {
                gridShellB.SetBounds(PageMargin + half + 16, y, half, gridH);
                gridShellB.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            if (ContentHost != null)
                ContentHost.AutoScrollMinSize = new Size(0, y + gridH + 40);
        }

        static void LayoutStatsColumns(GroupBox stats, int totalWidth)
        {
            foreach (Control c in stats.Controls)
            {
                Panel p = c as Panel;
                if (p != null)
                    p.Visible = false;
            }
            List<Label> vals = new List<Label>();
            List<Label> caps = new List<Label>();
            foreach (Control c in stats.Controls)
            {
                Label l = c as Label;
                if (l == null)
                    continue;
                if (l.Font.Size >= 14)
                    vals.Add(l);
                else
                    caps.Add(l);
            }
            int colW = totalWidth / 3;
            for (int i = 0; i < 3 && i < vals.Count; i++)
            {
                int colX = i * colW;
                vals[i].SetBounds(colX + 8, 28, colW - 16, 40);
                vals[i].TextAlign = ContentAlignment.MiddleCenter;
                vals[i].AutoSize = false;
                if (i < caps.Count)
                {
                    caps[i].SetBounds(colX + 8, 72, colW - 16, 36);
                    caps[i].TextAlign = ContentAlignment.TopCenter;
                    caps[i].AutoSize = false;
                    caps[i].ForeColor = FitTrackTheme.TextOnLight;
                    caps[i].Font = FitTrackTheme.FontCaption;
                }
            }
        }

        public static Label AddDestinationSection(Form form, out Label titleLabel, out FlowLayoutPanel row)
        {
            Label kicker = new Label();
            kicker.Name = "lblPlansKicker";
            kicker.Text = "EXPLORE YOUR FITNESS";
            kicker.Font = FitTrackTheme.FontHero;
            kicker.ForeColor = FitTrackTheme.GoldDark;
            kicker.AutoSize = true;

            titleLabel = new Label();
            titleLabel.Name = "lblPlansTitle";
            titleLabel.Text = "Membership plans";
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = FitTrackTheme.Navy;
            titleLabel.AutoSize = true;

            row = new FlowLayoutPanel();
            row.Name = "flowPlans";
            row.WrapContents = false;
            row.AutoScroll = true;
            row.BackColor = Color.Transparent;

            ContentHost.Controls.Add(kicker);
            ContentHost.Controls.Add(titleLabel);
            ContentHost.Controls.Add(row);
            return kicker;
        }

        public static void StylePageHero(Panel hero, string kicker, string title)
        {
            if (hero == null)
                return;
            FitTrackTheme.ApplyHeroPicture(hero, FitTrackImages.HeroBanner());
            if (!object.Equals(hero.Tag, "heroStyled"))
            {
                hero.Tag = "heroStyled";
                Panel shade = new Panel();
                shade.Name = "heroShade";
                shade.BackColor = Color.FromArgb(110, 15, 23, 42);
                shade.Dock = DockStyle.Left;
                shade.Width = 300;
                hero.Controls.Add(shade);
                shade.BringToFront();
                hero.Resize += delegate
                {
                    foreach (Control c in hero.Controls)
                    {
                        if (c.Name == "heroPicture")
                            c.SendToBack();
                    }
                    shade.Width = Math.Min(320, Math.Max(220, (int)(hero.Width * 0.34)));
                    foreach (Control c in hero.Controls)
                    {
                        if (c.Name == "heroPicture" || c.Name == "heroShade")
                            continue;
                        c.BringToFront();
                    }
                };
            }
            foreach (Control c in hero.Controls)
            {
                Label l = c as Label;
                if (l == null)
                    continue;
                if (l.Name == "label3" || l.Font.Size < 20)
                {
                    l.Text = kicker;
                    l.Font = FitTrackTheme.FontHero;
                    l.ForeColor = FitTrackTheme.Gold;
                    l.BackColor = Color.Transparent;
                }
                else
                {
                    l.Text = title;
                    l.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                    l.ForeColor = Color.White;
                    l.BackColor = Color.Transparent;
                }
            }
        }

        public static int PageHeroHeightFor(Form form)
        {
            return FitTrackImages.BannerHeightForWidth(InnerWidth(form));
        }

        static void LayoutPageHeroBlock(Panel hero, Label kicker, Label title, int w)
        {
            if (hero == null)
                return;
            int heroH = FitTrackImages.BannerHeightForWidth(w);
            hero.SetBounds(PageMargin, hero.Top, w, heroH);
            hero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LayoutPageHeroText(hero, kicker, title);
            Panel shade = null;
            foreach (Control c in hero.Controls)
            {
                if (c.Name == "heroShade")
                    shade = c as Panel;
            }
            if (shade != null)
                shade.Width = Math.Min(320, Math.Max(220, (int)(hero.Width * 0.34)));
        }

        static void LayoutPageHeroText(Panel hero, Label kicker, Label title)
        {
            if (hero == null)
                return;
            int pad = 28;
            int maxText = Math.Min(400, Math.Max(220, (int)(hero.Width * 0.32)));
            int blockH = 0;
            if (kicker != null)
                blockH += kicker.PreferredHeight + 6;
            if (title != null)
                blockH += title.PreferredHeight;
            int y = Math.Max(16, (hero.Height - blockH) / 2);
            if (kicker != null)
            {
                kicker.BackColor = Color.Transparent;
                kicker.Location = new Point(pad, y);
                kicker.AutoSize = true;
                y += kicker.Height + 6;
            }
            if (title != null)
            {
                title.BackColor = Color.Transparent;
                title.Location = new Point(pad, y);
                title.MaximumSize = new Size(maxText, 0);
                title.AutoSize = true;
            }
            foreach (Control c in hero.Controls)
            {
                if (c.Name == "heroPicture")
                    c.SendToBack();
                else if (c.Name != "heroShade")
                    c.BringToFront();
            }
        }

        static GroupBox GetMemberStatsGroup()
        {
            if (memberStatsGroup == null || memberStatsGroup.Parent != ContentHost)
            {
                if (memberStatsGroup != null)
                    memberStatsGroup.Dispose();
                memberStatsGroup = new GroupBox();
                memberStatsGroup.Name = "groupBoxMemberStats";
                memberStatsGroup.Text = " ";
                FitTrackTheme.StyleGroupCard(memberStatsGroup);
                ContentHost.Controls.Add(memberStatsGroup);
            }
            return memberStatsGroup;
        }

        static Panel GetMemberStatCard(int index, Control parent)
        {
            if (memberStatCards == null)
                memberStatCards = new Panel[3];
            if (memberStatCards[index] == null || memberStatCards[index].Parent != parent)
            {
                if (memberStatCards[index] != null)
                    memberStatCards[index].Dispose();
                memberStatCards[index] = FitTrackTheme.CreateStatCard();
                memberStatCards[index].Name = "memberStatCard" + index;
                parent.Controls.Add(memberStatCards[index]);
            }
            return memberStatCards[index];
        }

        static void LayoutMemberStatColumn(int index, Label value, Label caption, Button filterBtn,
            int colX, int statsTop, int colW, int filterTop)
        {
            GroupBox row = GetMemberStatsGroup();
            int gap = 8;
            int cardW = Math.Max(80, colW - gap);
            int cardH = MemberStatRowHeight - 18;
            int cardX = colX + gap / 2;
            int cardY = 8;

            Panel card = GetMemberStatCard(index, row);
            card.SetBounds(cardX, cardY, cardW, cardH);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            card.BringToFront();

            int captionTop = 58;
            if (value != null)
            {
                if (value.Parent != card)
                    value.Parent = card;
                value.BackColor = Color.Transparent;
                value.ForeColor = FitTrackTheme.Navy;
                value.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
                value.UseCompatibleTextRendering = true;
                value.Padding = Padding.Empty;
                value.Margin = Padding.Empty;
                value.AutoSize = true;
                value.MaximumSize = new Size(cardW - 8, 0);
                value.TextAlign = ContentAlignment.TopCenter;
                int valW = Math.Min(value.PreferredWidth, cardW - 8);
                int valH = value.PreferredHeight;
                value.SetBounds((cardW - valW) / 2, 6, valW, valH);
                captionTop = value.Bottom + 4;
            }
            if (caption != null)
            {
                if (caption.Parent != card)
                    caption.Parent = card;
                caption.BackColor = Color.Transparent;
                caption.ForeColor = FitTrackTheme.TextMuted;
                caption.Font = FitTrackTheme.FontSmall;
                caption.UseCompatibleTextRendering = true;
                int capH = Math.Max(24, cardH - captionTop - 4);
                caption.SetBounds(6, captionTop, cardW - 12, capH);
                caption.TextAlign = ContentAlignment.TopCenter;
                caption.AutoSize = false;
            }
            if (filterBtn != null)
            {
                if (filterBtn.Parent != ContentHost)
                    filterBtn.Parent = ContentHost;
                int btnW = Math.Min(160, cardW);
                int btnX = PageMargin + colX + (colW - btnW) / 2;
                filterBtn.SetBounds(btnX, filterTop, btnW, MemberFilterHeight);
                filterBtn.FlatStyle = FlatStyle.Flat;
                filterBtn.Font = FitTrackTheme.FontSmall;
                FitTrackTheme.StyleGhostButton(filterBtn);
            }
        }

        public static void LayoutMembersPage(Form form, Panel hero, GroupBox listBox, DataGridView grid,
            Button btnSearch, Button btnAdd, Button btnDelete, Label statTotal, Label statActive, Label statExpired,
            Button btnAll, Button btnActive, Button btnExpired, Label capTotal, Label capActive, Label capExpired)
        {
            int y = PageMargin;
            int w = InnerWidth(form);
            int heroH = FitTrackImages.BannerHeightForWidth(w);
            if (hero != null)
            {
                hero.SetBounds(PageMargin, y, w, heroH);
                Label hk = null;
                Label ht = null;
                foreach (Control c in hero.Controls)
                {
                    Label l = c as Label;
                    if (l == null)
                        continue;
                    if (l.Name == "label3" || l.ForeColor == FitTrackTheme.Gold)
                        hk = l;
                    else
                        ht = l;
                }
                LayoutPageHeroBlock(hero, hk, ht, w);
            }
            y += heroH + 16;
            GroupBox statsRow = GetMemberStatsGroup();
            statsRow.SetBounds(PageMargin, y, w, MemberStatRowHeight);
            statsRow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statsRow.BringToFront();

            int third = w / 3;
            int filterTop = y + MemberStatRowHeight + 10;
            LayoutMemberStatColumn(0, statTotal, capTotal, btnAll, 0, y, third, filterTop);
            LayoutMemberStatColumn(1, statActive, capActive, btnActive, third, y, third, filterTop);
            LayoutMemberStatColumn(2, statExpired, capExpired, btnExpired, third * 2, y, third, filterTop);
            y = filterTop + MemberFilterHeight + 16;

            int hostH = ContentHost != null ? ContentHost.ClientSize.Height : form.ClientSize.Height;
            int listH = Math.Max(300, hostH - y - PageMargin);
            const int innerPad = 12;

            if (listBox != null)
            {
                listBox.SetBounds(PageMargin, y, w, listH);
                listBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                listBox.Text = " ";
                listBox.Padding = Padding.Empty;
            }
            Rectangle listInner = listBox != null ? listBox.DisplayRectangle : new Rectangle(innerPad, 28, w - innerPad * 2, listH - 40);
            if (listBox != null)
            {
                if (memberListTitle == null || memberListTitle.Parent != listBox)
                {
                    if (memberListTitle != null)
                        memberListTitle.Dispose();
                    memberListTitle = new Label();
                    memberListTitle.Name = "lblMemberListTitle";
                    memberListTitle.Text = "Member list";
                    memberListTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                    memberListTitle.ForeColor = FitTrackTheme.Navy;
                    memberListTitle.AutoSize = true;
                    listBox.Controls.Add(memberListTitle);
                }
                memberListTitle.Location = new Point(listInner.X + 2, listInner.Y + 2);
                memberListTitle.BringToFront();
            }
            int toolbarY = listInner.Y + 4;
            int gridTop = listInner.Y + 44;
            int btnH = 34;
            int btnAddW = 88;
            int btnDeleteW = 88;
            int btnSearchW = 148;
            if (btnAdd != null)
            {
                if (listBox != null && btnAdd.Parent != listBox)
                    btnAdd.Parent = listBox;
                btnAdd.Size = new Size(btnAddW, btnH);
                btnAdd.Location = new Point(listInner.Right - btnAddW, toolbarY);
                btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnAdd.Text = "Add";
                btnAdd.BringToFront();
            }
            if (btnDelete != null)
            {
                if (listBox != null && btnDelete.Parent != listBox)
                    btnDelete.Parent = listBox;
                btnDelete.Size = new Size(btnDeleteW, btnH);
                btnDelete.Location = new Point(listInner.Right - btnAddW - 10 - btnDeleteW, toolbarY);
                btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnDelete.Text = "Delete";
                FitTrackTheme.StyleGhostButton(btnDelete);
                btnDelete.BringToFront();
            }
            if (btnSearch != null)
            {
                if (listBox != null && btnSearch.Parent != listBox)
                    btnSearch.Parent = listBox;
                btnSearch.Size = new Size(btnSearchW, btnH);
                int searchX = listInner.Right - btnAddW - 10 - btnDeleteW - 10 - btnSearchW;
                if (btnDelete == null)
                    searchX = listInner.Right - btnAddW - 10 - btnSearchW;
                btnSearch.Location = new Point(searchX, toolbarY);
                btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnSearch.Text = "Search";
                btnSearch.BringToFront();
            }
            if (grid != null)
            {
                int gridW = Math.Max(120, listInner.Width - innerPad);
                int gridH = Math.Max(140, listInner.Bottom - gridTop - innerPad);
                PositionOutlinedGrid(listBox, ref memberGridHost, grid, listInner.X, gridTop, gridW, gridH);
            }
            if (ContentHost != null)
                ContentHost.AutoScrollMinSize = new Size(0, y + listH + 24);
        }

        static void PositionOutlinedGrid(Control parent, ref Panel host, DataGridView grid, int x, int y, int w, int h)
        {
            if (grid == null)
                return;
            FitTrackTheme.StyleDataGrid(grid);
            host = FitTrackTheme.EnsureGridOutlineHost(parent, host, grid);
            if (host != null)
            {
                host.SetBounds(x, y, w, h);
                host.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                host.BringToFront();
                return;
            }
            grid.SetBounds(x, y, w, h);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        static void PositionStatBlock(Label value, Label caption, int x, int y, int width)
        {
            if (value != null)
            {
                value.Location = new Point(x + width / 2 - 30, y);
                value.ForeColor = FitTrackTheme.Navy;
                value.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            }
            if (caption != null)
            {
                caption.Location = new Point(x + 12, y + 44);
                caption.ForeColor = FitTrackTheme.TextMuted;
                caption.Font = FitTrackTheme.FontSmall;
                caption.MaximumSize = new Size(width - 24, 0);
            }
        }

        static void LayoutPlanCard(Panel card, Image image, Label name, Label price, Label period,
            Label included, Label features, Button edit, Rectangle bounds)
        {
            if (card == null)
                return;
            FitTrackTheme.EnsurePlanCardShell(card, image);
            card.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            int pad = 10;
            int innerW = Math.Max(60, bounds.Width - pad * 2);
            int imgH = Math.Max(96, Math.Min(150, (int)(innerW * 9f / 16f)));
            PictureBox pic = null;
            foreach (Control c in card.Controls)
            {
                PictureBox pb = c as PictureBox;
                if (pb != null && pb.Name == "planCardImage")
                    pic = pb;
            }
            if (pic != null)
                pic.SetBounds(pad, pad, innerW, imgH);

            int textY = pad + imgH + 8;
            if (name != null)
            {
                name.Parent = card;
                FitTrackTheme.StylePlanAboutLabel(name, false);
                name.AutoSize = false;
                name.SetBounds(pad, textY, innerW, 24);
            }
            textY += 26;
            if (price != null)
            {
                price.Parent = card;
                FitTrackTheme.StylePlanAboutLabel(price, false);
                price.AutoSize = false;
                price.SetBounds(pad, textY, 90, 28);
            }
            if (period != null)
            {
                period.Parent = card;
                period.ForeColor = FitTrackTheme.TextMuted;
                period.Font = FitTrackTheme.FontSmall;
                period.BackColor = Color.Transparent;
                period.AutoSize = false;
                period.SetBounds(pad + 92, textY + 8, innerW - 92, 20);
            }
            textY += 34;
            if (included != null)
            {
                included.Parent = card;
                included.Text = "What's included";
                FitTrackTheme.StylePlanAboutLabel(included, true);
                included.AutoSize = false;
                included.SetBounds(pad, textY, innerW, 18);
            }
            textY += 22;
            int editH = 32;
            if (features != null)
            {
                features.Parent = card;
                features.ForeColor = FitTrackTheme.TextOnLight;
                features.Font = FitTrackTheme.FontBody;
                features.BackColor = Color.Transparent;
                features.AutoSize = false;
                features.SetBounds(pad, textY, innerW, Math.Max(48, bounds.Height - textY - editH - pad));
            }
            if (edit != null)
            {
                edit.Parent = card;
                edit.SetBounds(pad, bounds.Height - pad - editH, innerW, editH);
                edit.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                edit.Text = "Edit plan";
                FitTrackTheme.StyleGhostButton(edit);
            }
            card.BringToFront();
        }

        public static void ArrangePlanCardsHost(Panel host)
        {
            if (host == null || host.Controls.Count == 0)
                return;
            int gap = 12;
            int n = host.Controls.Count;
            int colW = (host.Width - gap * (n + 1)) / n;
            for (int i = 0; i < n; i++)
            {
                Panel card = host.Controls[i] as Panel;
                if (card == null)
                    continue;
                card.SetBounds(gap + i * (colW + gap), 0, colW, host.Height);
                FitTrackTheme.LayoutGymPlanAboutCard(card);
            }
        }

        public static void LayoutPlansPage(Form form, Panel hero, GroupBox plansBox, Panel plansHost,
            GroupBox paymentsBox, DataGridView paymentsGrid,
            Button btnAddPlan, Button btnManageMeals, Button btnSearchPayments, Button btnRecordPayment)
        {
            int y = PageMargin;
            int w = InnerWidth(form);
            int heroH = FitTrackImages.BannerHeightForWidth(w);
            if (hero != null)
            {
                hero.SetBounds(PageMargin, y, w, heroH);
                Label hk = null;
                Label ht = null;
                foreach (Control c in hero.Controls)
                {
                    Label l = c as Label;
                    if (l == null)
                        continue;
                    if (l.Name == "label3" || l.ForeColor == FitTrackTheme.Gold)
                        hk = l;
                    else
                        ht = l;
                }
                LayoutPageHeroBlock(hero, hk, ht, w);
            }
            int plansTop = y + heroH + 12;
            int plansH = 468;
            if (plansBox != null)
            {
                plansBox.SetBounds(PageMargin, plansTop, w, plansH);
                plansBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                plansBox.Text = "";
                plansBox.Padding = new Padding(8, 6, 8, 8);
            }
            y = plansTop;
            Rectangle plansInner = plansBox != null ? plansBox.DisplayRectangle : new Rectangle(12, 8, w - 24, plansH - 16);
            if (plansSectionTitle != null)
                plansSectionTitle.Visible = false;

            const int planCols = 3;
            const int planGap = 12;
            int planColW = (plansInner.Width - planGap * (planCols + 1)) / planCols;
            int eliteColX = plansInner.X + planGap + 2 * (planColW + planGap);
            int btnW = 96;
            int btnH = 32;
            int addX = eliteColX + planColW - btnW - 4;
            int addY = plansInner.Y + 4;
            if (btnAddPlan != null)
            {
                if (plansBox != null)
                    btnAddPlan.Parent = plansBox;
                btnAddPlan.Size = new Size(btnW, btnH);
                btnAddPlan.Location = new Point(addX, addY);
                btnAddPlan.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                btnAddPlan.Text = "Add plan";
                FitTrackTheme.StylePrimaryButton(btnAddPlan);
                btnAddPlan.BringToFront();
            }
            if (btnManageMeals != null)
            {
                if (plansBox != null)
                    btnManageMeals.Parent = plansBox;
                btnManageMeals.Text = "Manage Meal and Macro Tracking";
                FitTrackTheme.StyleGhostButton(btnManageMeals);
                int mealW = TextRenderer.MeasureText(btnManageMeals.Text, btnManageMeals.Font).Width + 28;
                btnManageMeals.Size = new Size(mealW, 38);
                int mealX = addX - 8 - mealW;
                if (mealX < plansInner.X)
                    mealX = plansInner.X;
                btnManageMeals.Location = new Point(mealX, addY);
                btnManageMeals.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                btnManageMeals.BringToFront();
            }

            int cardTop = addY + 38 + 16;
            int cardH = plansInner.Bottom - cardTop - 8;
            if (plansHost != null)
            {
                if (plansBox != null && plansHost.Parent != plansBox)
                    plansHost.Parent = plansBox;
                plansHost.SetBounds(plansInner.X, cardTop, plansInner.Width, Math.Max(200, cardH));
                plansHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                plansHost.BackColor = Color.Transparent;
                ArrangePlanCardsHost(plansHost);
            }
            y += plansH + 16;

            int hostH = ContentHost != null ? ContentHost.ClientSize.Height : form.ClientSize.Height;
            int payH = Math.Max(240, hostH - y - PageMargin);
            const int innerPad = 12;
            if (paymentsBox != null)
            {
                paymentsBox.SetBounds(PageMargin, y, w, payH);
                paymentsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                paymentsBox.Text = " ";
                paymentsBox.Padding = Padding.Empty;
            }
            Rectangle payInner = paymentsBox != null ? paymentsBox.DisplayRectangle : new Rectangle(innerPad, 28, w - innerPad * 2, payH - 36);
            if (paymentsBox != null)
            {
                if (paymentsSectionTitle == null || paymentsSectionTitle.Parent != paymentsBox)
                {
                    if (paymentsSectionTitle != null)
                        paymentsSectionTitle.Dispose();
                    paymentsSectionTitle = new Label();
                    paymentsSectionTitle.Name = "lblPaymentsSectionTitle";
                    paymentsSectionTitle.Text = "Recent payments";
                    paymentsSectionTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                    paymentsSectionTitle.ForeColor = FitTrackTheme.Navy;
                    paymentsSectionTitle.AutoSize = true;
                    paymentsBox.Controls.Add(paymentsSectionTitle);
                }
                paymentsSectionTitle.Location = new Point(payInner.X + 2, payInner.Y + 2);
                paymentsSectionTitle.BringToFront();
            }
            int toolbarY = payInner.Y + 4;
            int gridTop = payInner.Y + 44;
            if (btnRecordPayment != null)
            {
                if (paymentsBox != null && btnRecordPayment.Parent != paymentsBox)
                    btnRecordPayment.Parent = paymentsBox;
                btnRecordPayment.Size = new Size(132, 34);
                btnRecordPayment.Location = new Point(payInner.Right - 132, toolbarY);
                btnRecordPayment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnRecordPayment.Text = "Edit";
                FitTrackTheme.StylePrimaryButton(btnRecordPayment);
                btnRecordPayment.BringToFront();
            }
            if (btnSearchPayments != null)
            {
                if (paymentsBox != null && btnSearchPayments.Parent != paymentsBox)
                    btnSearchPayments.Parent = paymentsBox;
                btnSearchPayments.Size = new Size(148, 34);
                btnSearchPayments.Location = new Point(payInner.Right - 132 - 10 - 148, toolbarY);
                btnSearchPayments.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnSearchPayments.Text = "Search";
                FitTrackTheme.StyleGhostButton(btnSearchPayments);
                btnSearchPayments.BringToFront();
            }
            if (paymentsGrid != null)
            {
                int gridH = Math.Max(120, payInner.Bottom - gridTop - innerPad);
                PositionOutlinedGrid(paymentsBox, ref paymentsGridHost, paymentsGrid, payInner.X, gridTop, payInner.Width, gridH);
            }
            if (ContentHost != null)
                ContentHost.AutoScrollMinSize = new Size(0, y + payH + 24);
        }

        public static void LayoutSessionsPage(Form form, Panel hero, GroupBox sessionsBox, MonthCalendar calendar,
            DataGridView grid, Button btnAdd, Button btnShowAll, Label lblHeading, Label lblCount)
        {
            int y = PageMargin;
            int w = InnerWidth(form);
            int heroH = FitTrackImages.BannerHeightForWidth(w);
            if (hero != null)
            {
                hero.SetBounds(PageMargin, y, w, heroH);
                hero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                Label hk = null;
                Label ht = null;
                foreach (Control c in hero.Controls)
                {
                    Label l = c as Label;
                    if (l == null)
                        continue;
                    if (l.Name == "label3" || l.ForeColor == FitTrackTheme.Gold)
                        hk = l;
                    else
                        ht = l;
                }
                LayoutPageHeroBlock(hero, hk, ht, w);
            }
            int sessionsTop = y + heroH + 12;
            int hostH = ContentHost != null ? ContentHost.ClientSize.Height : form.ClientSize.Height;
            int boxH = Math.Max(360, hostH - sessionsTop - PageMargin);
            if (sessionsBox != null)
            {
                sessionsBox.SetBounds(PageMargin, sessionsTop, w, boxH);
                sessionsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                sessionsBox.Text = "";
                sessionsBox.Padding = new Padding(10, 8, 10, 10);
            }
            y = sessionsTop;
            Rectangle inner = sessionsBox != null ? sessionsBox.DisplayRectangle : new Rectangle(10, 8, w - 20, boxH - 18);
            const int pad = 8;
            int btnAddW = 118;
            int btnShowW = 96;
            if (btnAdd != null)
            {
                if (sessionsBox != null)
                    btnAdd.Parent = sessionsBox;
                btnAdd.Size = new Size(btnAddW, 34);
                btnAdd.Location = new Point(inner.Right - btnShowW - 10 - btnAddW, inner.Y + 6);
                btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnAdd.Text = "Add session";
                FitTrackTheme.StylePrimaryButton(btnAdd);
                btnAdd.BringToFront();
            }
            if (btnShowAll != null)
            {
                if (sessionsBox != null)
                    btnShowAll.Parent = sessionsBox;
                btnShowAll.Size = new Size(btnShowW, 34);
                btnShowAll.Location = new Point(inner.Right - btnShowW, inner.Y + 6);
                btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnShowAll.Text = "Show all";
                FitTrackTheme.StyleGhostButton(btnShowAll);
                btnShowAll.BringToFront();
            }
            int headerY = inner.Y + 8;
            if (lblHeading != null)
            {
                if (sessionsBox != null)
                    lblHeading.Parent = sessionsBox;
                lblHeading.ForeColor = FitTrackTheme.Navy;
                lblHeading.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                lblHeading.AutoSize = true;
                lblHeading.Location = new Point(inner.X + 2, headerY);
            }
            if (lblCount != null)
            {
                if (sessionsBox != null)
                    lblCount.Parent = sessionsBox;
                lblCount.ForeColor = FitTrackTheme.TextMuted;
                lblCount.Font = FitTrackTheme.FontSmall;
                lblCount.AutoSize = true;
                int countY = lblHeading != null ? lblHeading.Bottom + 4 : headerY + 20;
                lblCount.Location = new Point(inner.X + 2, countY);
            }
            int bodyTop = lblCount != null
                ? lblCount.Bottom + 14
                : (lblHeading != null ? lblHeading.Bottom + 14 : inner.Y + 52);
            int bodyH = inner.Bottom - bodyTop - pad;
            const int calGap = 20;
            int calHostW = 308;
            if (sessionsBox != null)
            {
                if (sessionsCalendarHost == null || sessionsCalendarHost.Parent != sessionsBox)
                {
                    if (sessionsCalendarHost != null)
                        sessionsCalendarHost.Dispose();
                    sessionsCalendarHost = new Panel();
                    sessionsCalendarHost.Name = "panelSessionsCalendar";
                    sessionsCalendarHost.BackColor = Color.Transparent;
                    sessionsBox.Controls.Add(sessionsCalendarHost);
                }
            }
            if (calendar != null)
            {
                if (sessionsCalendarHost != null)
                    calendar.Parent = sessionsCalendarHost;
                else if (sessionsBox != null)
                    calendar.Parent = sessionsBox;
                calendar.Location = new Point(0, 0);
                calendar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                Size calSize = calendar.PreferredSize;
                if (calSize.Width < 80)
                    calSize = new Size(256, 162);
                if (calSize.Width < 256)
                    calSize = new Size(256, calSize.Height);
                calendar.Size = calSize;
                calHostW = Math.Max(calHostW, calendar.Width + 24);
            }
            if (sessionsCalendarHost != null && sessionsBox != null)
            {
                sessionsCalendarHost.SetBounds(inner.X, bodyTop, calHostW, bodyH);
                sessionsCalendarHost.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                sessionsCalendarHost.SendToBack();
            }
            if (grid != null)
            {
                int gridX = inner.X + calHostW + calGap;
                if (sessionsCalendarHost != null)
                    gridX = sessionsCalendarHost.Right + calGap;
                int gridW = Math.Max(200, inner.Right - gridX - pad);
                PositionOutlinedGrid(sessionsBox, ref sessionsGridHost, grid, gridX, bodyTop, gridW, bodyH);
            }
            if (lblHeading != null)
                lblHeading.BringToFront();
            if (lblCount != null)
                lblCount.BringToFront();
            y += boxH + 16;
            if (ContentHost != null)
                ContentHost.AutoScrollMinSize = new Size(0, y + 24);
        }
    }
}