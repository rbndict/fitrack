using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace FitTrackTPS
{
    static class DataStore
    {
        public static string FilePath;
        public static DataSet Db;

        public static DataTable Members;
        public static DataTable Plans;
        public static DataTable Payments;
        public static DataTable Sessions;
        public static DataTable CheckIns;
        public static DataTable Users;
        public static DataTable Meals;

        public static void Load()
        {
            string dir = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            FilePath = Path.Combine(dir, "FitTrackData.xml");

            Db = CreateEmpty();
            BindTables();

            string mySqlError;
            if (MySqlStore.TryInitialize(out mySqlError))
            {
                MySqlStore.LoadAll(Db);
                if (IsStoreEmpty())
                {
                    if (!TryImportXmlFile())
                    {
                        Seed();
                    }
                }
                else
                {
                    if (Plans.Rows.Count == 0)
                        SeedPlans();
                }
                if (Users.Rows.Count == 0)
                    SeedUsers();
                RefreshStatuses();
                Save();
                ExportXmlSnapshot();
                return;
            }

            if (!TryImportXmlFile())
                Seed();
            if (Users.Rows.Count == 0)
                SeedUsers();
            RefreshStatuses();
            Db.WriteXml(FilePath, XmlWriteMode.WriteSchema);
            Db.AcceptChanges();
            MessageBox.Show(
                "Could not connect to MySQL (XAMPP).\n\n" + mySqlError
                + "\n\nStart MySQL in XAMPP, then check App.config and Database\\XAMPP_SETUP.txt."
                + "\n\nFitTrack is using local XML for now: " + FilePath,
                "FitTrack - Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static void Save()
        {
            RefreshStatuses();
            if (MySqlStore.Enabled)
            {
                MySqlStore.SaveAll(Db);
                ExportXmlSnapshot();
            }
            else
                Db.WriteXml(FilePath, XmlWriteMode.WriteSchema);
            Db.AcceptChanges();
        }

        static bool IsStoreEmpty()
        {
            return Members.Rows.Count == 0 && Plans.Rows.Count == 0 && Users.Rows.Count == 0;
        }

        static bool TryImportXmlFile()
        {
            if (!File.Exists(FilePath))
                return false;
            DataSet incoming = new DataSet();
            try
            {
                incoming.ReadXml(FilePath, XmlReadMode.ReadSchema);
            }
            catch
            {
                try
                {
                    incoming.ReadXml(FilePath);
                }
                catch
                {
                    return false;
                }
            }
            CopyTable(incoming, Members);
            CopyTable(incoming, Plans);
            CopyTable(incoming, Payments);
            CopyTable(incoming, Sessions);
            CopyTable(incoming, CheckIns);
            CopyTable(incoming, Users);
            CopyTable(incoming, Meals);
            return true;
        }

        /// <summary>Local XML copy for backup/restore; primary store is MySQL when connected.</summary>
        static void ExportXmlSnapshot()
        {
            try
            {
                Db.WriteXml(FilePath, XmlWriteMode.WriteSchema);
            }
            catch
            {
            }
        }

        public static bool IsBackup(string path, out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                error = "File not found.";
                return false;
            }
            DataSet test = new DataSet();
            try
            {
                test.ReadXml(path, XmlReadMode.ReadSchema);
            }
            catch
            {
                try
                {
                    test.ReadXml(path);
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    return false;
                }
            }
            if (test.Tables["Members"] == null || test.Tables["Plans"] == null)
            {
                error = "This file is not a FitTrack backup.";
                return false;
            }
            return true;
        }

        public static void RestoreFrom(string path)
        {
            string error;
            if (!IsBackup(path, out error))
                throw new InvalidOperationException(error);
            File.Copy(path, FilePath, true);
            Db = CreateEmpty();
            BindTables();
            TryImportXmlFile();
            RefreshStatuses();
            Save();
        }

        public static void BackupTo(string path)
        {
            Save();
            File.Copy(FilePath, path, true);
        }

        public static int NextId(DataTable table, string column)
        {
            int max = 0;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                int value = ToInt(row[column]);
                if (value > max)
                    max = value;
            }
            return max + 1;
        }

        public static int CountMembers()
        {
            return LiveCount(Members);
        }

        public static int CountActiveMembers()
        {
            return Members.Select("Status = 'Active'").Length;
        }

        public static int CountExpiredMembers()
        {
            return Members.Select("Status = 'Expired'").Length;
        }

        public static int CountNewThisMonth()
        {
            int count = 0;
            foreach (DataRow row in Members.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                DateTime start = ParseDate(row["StartDate"]);
                if (start.Year == DateTime.Today.Year && start.Month == DateTime.Today.Month)
                    count++;
            }
            return count;
        }

        public static int CountCheckedInToday()
        {
            int count = 0;
            foreach (DataRow row in CheckIns.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                if (ParseDate(row["CheckInTime"]).Date == DateTime.Today)
                    count++;
            }
            return count;
        }

        public static void RefreshStatuses()
        {
            if (Members == null)
                return;
            foreach (DataRow row in Members.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                DateTime expiry = ParseDate(row["ExpiryDate"]);
                row["Status"] = expiry.Date < DateTime.Today ? "Expired" : "Active";
            }
        }

        public static string Money(object value)
        {
            decimal amount;
            if (!decimal.TryParse(Convert.ToString(value), out amount))
                amount = 0;
            return "\u20B1" + amount.ToString("N0");
        }

        public static string D(DateTime value)
        {
            return value.ToString("yyyy-MM-dd");
        }

        public static string DT(DateTime value)
        {
            return value.ToString("yyyy-MM-dd HH:mm");
        }

        public static string ShowDate(object value)
        {
            return ParseDate(value).ToString("MMM dd, yyyy");
        }

        public static string ShowDateTime(object value)
        {
            return ParseDate(value).ToString("MMM dd, yyyy h:mm tt");
        }

        public static DateTime ParseDate(object value)
        {
            DateTime parsed;
            if (DateTime.TryParse(Convert.ToString(value), out parsed))
                return parsed;
            return DateTime.Today;
        }

        public static int ToInt(object value)
        {
            int parsed;
            if (int.TryParse(Convert.ToString(value), out parsed))
                return parsed;
            return 0;
        }

        public static DataRow Find(DataTable table, string column, int id)
        {
            DataRow[] rows = table.Select(column + " = " + id);
            if (rows.Length == 0)
                return null;
            return rows[0];
        }

        /// <summary>Removes a member and related check-ins, payments, and sessions. Use only when inactive (expired).</summary>
        public static void RemoveMemberAndRelated(DataRow member)
        {
            if (member == null || member.RowState == DataRowState.Deleted)
                return;
            string memberName = Convert.ToString(member["FullName"]);
            DeleteRowsWhereMemberName(CheckIns, memberName);
            DeleteRowsWhereMemberName(Payments, memberName);
            DeleteRowsWhereMemberName(Sessions, memberName);
            DeleteRowsWhereMemberName(Meals, memberName);
            member.Delete();
        }

        static void DeleteRowsWhereMemberName(DataTable table, string memberName)
        {
            if (table == null || memberName == null)
                return;
            string safe = memberName.Replace("'", "''");
            DataRow[] rows = table.Select("MemberName = '" + safe + "'");
            for (int i = 0; i < rows.Length; i++)
                rows[i].Delete();
        }

        static int LiveCount(DataTable table)
        {
            int count = 0;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    count++;
            }
            return count;
        }

        static DataSet CreateEmpty()
        {
            DataSet set = new DataSet("FitTrack");

            DataTable plans = set.Tables.Add("Plans");
            plans.Columns.Add("PlanId", typeof(int));
            plans.Columns.Add("PlanName", typeof(string));
            plans.Columns.Add("Price", typeof(string));
            plans.Columns.Add("Period", typeof(string));
            plans.Columns.Add("Features", typeof(string));

            DataTable members = set.Tables.Add("Members");
            members.Columns.Add("MemberId", typeof(int));
            members.Columns.Add("FullName", typeof(string));
            members.Columns.Add("PlanName", typeof(string));
            members.Columns.Add("StartDate", typeof(string));
            members.Columns.Add("ExpiryDate", typeof(string));
            members.Columns.Add("Status", typeof(string));

            DataTable payments = set.Tables.Add("Payments");
            payments.Columns.Add("PaymentId", typeof(int));
            payments.Columns.Add("MemberName", typeof(string));
            payments.Columns.Add("PlanName", typeof(string));
            payments.Columns.Add("Amount", typeof(string));
            payments.Columns.Add("Method", typeof(string));
            payments.Columns.Add("PayDate", typeof(string));
            payments.Columns.Add("Status", typeof(string));

            DataTable sessions = set.Tables.Add("Sessions");
            sessions.Columns.Add("SessionId", typeof(int));
            sessions.Columns.Add("MemberName", typeof(string));
            sessions.Columns.Add("Trainer", typeof(string));
            sessions.Columns.Add("SessionWhen", typeof(string));

            DataTable checkIns = set.Tables.Add("CheckIns");
            checkIns.Columns.Add("CheckInId", typeof(int));
            checkIns.Columns.Add("MemberName", typeof(string));
            checkIns.Columns.Add("CheckInTime", typeof(string));
            checkIns.Columns.Add("AccessType", typeof(string));

            DataTable users = set.Tables.Add("Users");
            users.Columns.Add("UserId", typeof(int));
            users.Columns.Add("Username", typeof(string));
            users.Columns.Add("Password", typeof(string));

            DataTable meals = set.Tables.Add("Meals");
            meals.Columns.Add("MealId", typeof(int));
            meals.Columns.Add("MemberName", typeof(string));
            meals.Columns.Add("MealName", typeof(string));
            meals.Columns.Add("Calories", typeof(string));
            meals.Columns.Add("Protein", typeof(string));
            meals.Columns.Add("Carbs", typeof(string));
            meals.Columns.Add("Fat", typeof(string));

            return set;
        }

        static void BindTables()
        {
            Plans = Db.Tables["Plans"];
            Members = Db.Tables["Members"];
            Payments = Db.Tables["Payments"];
            Sessions = Db.Tables["Sessions"];
            CheckIns = Db.Tables["CheckIns"];
            Users = Db.Tables["Users"];
            Meals = Db.Tables["Meals"];
        }

        static void CopyTable(DataSet source, DataTable target)
        {
            if (source.Tables[target.TableName] == null)
                return;
            foreach (DataRow row in source.Tables[target.TableName].Rows)
            {
                DataRow copy = target.NewRow();
                foreach (DataColumn column in target.Columns)
                {
                    if (source.Tables[target.TableName].Columns.Contains(column.ColumnName))
                        copy[column.ColumnName] = row[column.ColumnName];
                }
                target.Rows.Add(copy);
            }
        }

        static void Seed()
        {
            SeedUsers();
            SeedPlans();
            DateTime today = DateTime.Today;
            Members.Rows.Add(1, "Ana Cruz", "Basic Plan", D(today.AddMonths(-2)), D(today.AddMonths(1)), "Active");
            Members.Rows.Add(2, "Mark Santos", "Premium Plan", D(today.AddDays(-2)), D(today.AddMonths(2)), "Active");
            Members.Rows.Add(3, "Lea Gomez", "Elite Plan", D(today.AddMonths(-4)), D(today.AddDays(-3)), "Expired");
            Members.Rows.Add(4, "Jomari Reyes", "Basic Plan", D(today.AddMonths(-1)), D(today.AddMonths(1)), "Active");
            Members.Rows.Add(5, "Sofia Mendoza", "Premium Plan", D(today.AddMonths(-3)), D(today.AddDays(-8)), "Expired");

            Payments.Rows.Add(1, "Ana Cruz", "Basic Plan", "499", "Cash", D(today.AddMonths(-2)), "Paid");
            Payments.Rows.Add(2, "Mark Santos", "Premium Plan", "799", "GCash", D(today.AddDays(-2)), "Paid");
            Payments.Rows.Add(3, "Lea Gomez", "Elite Plan", "1399", "Card", D(today.AddMonths(-4)), "Paid");

            Sessions.Rows.Add(1, "Ana Cruz", "Coach Mia", DT(today.AddDays(1).AddHours(9)));
            Sessions.Rows.Add(2, "Mark Santos", "Coach Ben", DT(today.AddDays(2).AddHours(16)));

            CheckIns.Rows.Add(1, "Ana Cruz", DT(today.AddHours(7)), "Gym Floor");
            CheckIns.Rows.Add(2, "Mark Santos", DT(today.AddHours(8).AddMinutes(15)), "Class");
            RefreshStatuses();
        }

        static void SeedUsers()
        {
            Users.Rows.Add(1, "admin", UserAccount.HashPassword("admin"));
        }

        static void SeedPlans()
        {
            Plans.Rows.Add(1, "Basic Plan", "499", "month", "Gym Access\nBasic Equipment\nLocker Access");
            Plans.Rows.Add(2, "Premium Plan", "799", "month", "Gym Access\nAll Equipment\nPersonal Trainer\nNutrition Guide");
            Plans.Rows.Add(3, "Elite Plan", "1399", "month", "Gym Access\nAll Equipment\nPersonal Trainer\nNutrition Guide + Classes");
        }
    }
}
