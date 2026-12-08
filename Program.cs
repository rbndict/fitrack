using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DataStore.Load();
            if (!UserAccount.RequireLogin(null))
                return;
            Form1 start = new Form1();
            start.Show();
            Application.Run();
        }
    }
}
