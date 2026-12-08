using System.Drawing;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class FitTrackNav
    {
        public static void Wire(
            Form owner,
            FitTrackPage page,
            Panel panelSidebar,
            GroupBox groupBoxNavigation,
            Panel panelTopBar,
            Label lblBrand,
            Button btnDashboard,
            Button btnMembers,
            Button btnPlansPayments,
            Button btnTrainerSessions,
            Button btnLogout)
        {
            StyleNavButton(btnDashboard, page == FitTrackPage.Dashboard);
            StyleNavButton(btnMembers, page == FitTrackPage.Members);
            StyleNavButton(btnPlansPayments, page == FitTrackPage.Plans);
            StyleNavButton(btnTrainerSessions, page == FitTrackPage.Sessions);

            AppUi.SendChromeBack(panelTopBar);
            if (groupBoxNavigation != null)
                AppUi.LayerSidebar(panelSidebar, lblBrand, groupBoxNavigation, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
            else
                AppUi.LayerSidebar(panelSidebar, lblBrand, btnDashboard, btnMembers, btnPlansPayments, btnTrainerSessions, btnLogout);
        }

        static void StyleNavButton(Button button, bool active)
        {
            FitTrackTheme.StyleNavTab(button, active);
            if (button != null)
                button.Enabled = true;
        }
    }

    enum FitTrackPage
    {
        Dashboard,
        Members,
        Plans,
        Sessions
    }
}