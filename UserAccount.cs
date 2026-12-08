using System;
using System.Data;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class UserAccount
    {
        public static string CurrentUserName { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUserName != null && CurrentUserName.Length > 0; }
        }

        /// <summary>Shows login when needed; any successful login gets full app access.</summary>
        public static bool RequireLogin(IWin32Window owner)
        {
            if (IsLoggedIn)
                return true;
            using (LoginForm login = new LoginForm())
            {
                return login.ShowDialog(owner) == DialogResult.OK;
            }
        }

        public static string WelcomeText
        {
            get
            {
                if (!IsLoggedIn)
                    return "Sign in to continue";
                return "Welcome, " + CurrentUserName;
            }
        }

        public static void SignOut()
        {
            CurrentUserName = null;
        }

        public static bool TryLogin(string username, string password, out string error)
        {
            error = null;
            string user = NormalizeUsername(username);
            if (user.Length == 0)
            {
                error = "Enter your username.";
                return false;
            }
            if (password == null || password.Length == 0)
            {
                error = "Enter your password.";
                return false;
            }
            DataRow row = FindUser(user);
            if (row == null)
            {
                error = "Username or password is incorrect.";
                return false;
            }
            if (Convert.ToString(row["Password"]) != HashPassword(password))
            {
                error = "Username or password is incorrect.";
                return false;
            }
            CurrentUserName = user;
            return true;
        }

        public static bool TryRegister(string username, string password, string confirm, out string error)
        {
            error = null;
            string user = NormalizeUsername(username);
            if (user.Length < 3)
            {
                error = "Username must be at least 3 characters.";
                return false;
            }
            if (password == null || password.Length < 4)
            {
                error = "Password must be at least 4 characters.";
                return false;
            }
            if (password != confirm)
            {
                error = "Passwords do not match.";
                return false;
            }
            if (FindUser(user) != null)
            {
                error = "That username is already taken.";
                return false;
            }
            DataRow row = DataStore.Users.NewRow();
            row["UserId"] = DataStore.NextId(DataStore.Users, "UserId");
            row["Username"] = user;
            row["Password"] = HashPassword(password);
            DataStore.Users.Rows.Add(row);
            DataStore.Save();
            CurrentUserName = user;
            return true;
        }

        static DataRow FindUser(string username)
        {
            if (DataStore.Users == null)
                return null;
            string safe = username.Replace("'", "''");
            DataRow[] rows = DataStore.Users.Select("Username = '" + safe + "'");
            if (rows.Length == 0)
                return null;
            return rows[0];
        }

        static string NormalizeUsername(string username)
        {
            if (username == null)
                return "";
            return username.Trim();
        }

        internal static string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}