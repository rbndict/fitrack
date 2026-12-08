using System;
using System.Configuration;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

namespace FitTrackTPS
{
    /// <summary>Loads and saves FitTrack tables to MySQL (XAMPP MariaDB).</summary>
    static class MySqlStore
    {
        public static bool Enabled;
        public static string LastError;

        static string ConnectionString
        {
            get
            {
                string cs = ConfigurationManager.ConnectionStrings["FitTrackMySql"] != null
                    ? ConfigurationManager.ConnectionStrings["FitTrackMySql"].ConnectionString
                    : null;
                return cs ?? "Server=localhost;Port=3306;Database=fittrack;Uid=root;Pwd=;Charset=utf8;";
            }
        }

        public static bool TryInitialize(out string error)
        {
            error = null;
            LastError = null;
            try
            {
                EnsureDatabase();
                using (MySqlConnection conn = OpenConnection())
                {
                    EnsureTables(conn);
                }
                Enabled = true;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                LastError = error;
                Enabled = false;
                return false;
            }
        }

        public static void LoadAll(DataSet db)
        {
            if (!Enabled)
                return;
            using (MySqlConnection conn = OpenConnection())
            {
                conn.Open();
                LoadTable(conn, db.Tables["Plans"]);
                LoadTable(conn, db.Tables["Members"]);
                LoadTable(conn, db.Tables["Payments"]);
                LoadTable(conn, db.Tables["Sessions"]);
                LoadTable(conn, db.Tables["CheckIns"]);
                LoadTable(conn, db.Tables["Users"]);
                LoadTable(conn, db.Tables["Meals"]);
            }
        }

        public static void SaveAll(DataSet db)
        {
            if (!Enabled)
                return;
            using (MySqlConnection conn = OpenConnection())
            {
                conn.Open();
                using (MySqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        SaveTable(conn, tx, db.Tables["Plans"], "plans", "PlanId");
                        SaveTable(conn, tx, db.Tables["Members"], "members", "MemberId");
                        SaveTable(conn, tx, db.Tables["Payments"], "payments", "PaymentId");
                        SaveTable(conn, tx, db.Tables["Sessions"], "sessions", "SessionId");
                        SaveTable(conn, tx, db.Tables["CheckIns"], "checkins", "CheckInId");
                        SaveTable(conn, tx, db.Tables["Users"], "users", "UserId");
                        SaveTable(conn, tx, db.Tables["Meals"], "meals", "MealId");
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        static void EnsureDatabase()
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder(ConnectionString);
            string database = builder.Database;
            builder.Database = "";
            using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(
                    "CREATE DATABASE IF NOT EXISTS `" + database.Replace("`", "") + "` CHARACTER SET utf8mb4", conn))
                    cmd.ExecuteNonQuery();
            }
        }

        static void EnsureTables(MySqlConnection conn)
        {
            conn.Open();
            string[] sql = new string[]
            {
                @"CREATE TABLE IF NOT EXISTS plans (
                    PlanId INT NOT NULL PRIMARY KEY,
                    PlanName VARCHAR(120) NOT NULL,
                    Price VARCHAR(32) NOT NULL,
                    Period VARCHAR(32) NOT NULL,
                    Features TEXT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS members (
                    MemberId INT NOT NULL PRIMARY KEY,
                    FullName VARCHAR(120) NOT NULL,
                    PlanName VARCHAR(120) NOT NULL,
                    StartDate VARCHAR(20) NOT NULL,
                    ExpiryDate VARCHAR(20) NOT NULL,
                    Status VARCHAR(20) NOT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS payments (
                    PaymentId INT NOT NULL PRIMARY KEY,
                    MemberName VARCHAR(120) NOT NULL,
                    PlanName VARCHAR(120) NOT NULL,
                    Amount VARCHAR(32) NOT NULL,
                    Method VARCHAR(40) NOT NULL,
                    PayDate VARCHAR(20) NOT NULL,
                    Status VARCHAR(20) NOT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS sessions (
                    SessionId INT NOT NULL PRIMARY KEY,
                    MemberName VARCHAR(120) NOT NULL,
                    Trainer VARCHAR(120) NOT NULL,
                    SessionWhen VARCHAR(32) NOT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS checkins (
                    CheckInId INT NOT NULL PRIMARY KEY,
                    MemberName VARCHAR(120) NOT NULL,
                    CheckInTime VARCHAR(32) NOT NULL,
                    AccessType VARCHAR(80) NOT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS users (
                    UserId INT NOT NULL PRIMARY KEY,
                    Username VARCHAR(80) NOT NULL UNIQUE,
                    Password VARCHAR(120) NOT NULL) ENGINE=InnoDB",
                @"CREATE TABLE IF NOT EXISTS meals (
                    MealId INT NOT NULL PRIMARY KEY,
                    MemberName VARCHAR(120) NOT NULL,
                    MealName VARCHAR(120) NOT NULL,
                    Calories VARCHAR(20) NOT NULL,
                    Protein VARCHAR(20) NOT NULL,
                    Carbs VARCHAR(20) NOT NULL,
                    Fat VARCHAR(20) NOT NULL) ENGINE=InnoDB"
            };
            for (int i = 0; i < sql.Length; i++)
            {
                using (MySqlCommand cmd = new MySqlCommand(sql[i], conn))
                    cmd.ExecuteNonQuery();
            }
        }

        static MySqlConnection OpenConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        static void LoadTable(MySqlConnection conn, DataTable table)
        {
            if (table == null)
                return;
            table.Clear();
            string name = TableName(table.TableName);
            using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM " + name, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }
        }

        static string TableName(string logicalName)
        {
            if (logicalName == "CheckIns")
                return "checkins";
            return logicalName.ToLower();
        }

        static void SaveTable(MySqlConnection conn, MySqlTransaction tx, DataTable table, string sqlTable, string idColumn)
        {
            if (table == null)
                return;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    object rawId = row[idColumn, DataRowVersion.Original];
                    int id = DataStore.ToInt(rawId);
                    using (MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM " + sqlTable + " WHERE " + idColumn + "=@id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    continue;
                }
                if (row.RowState == DataRowState.Unchanged)
                    continue;

                StringBuilder columns = new StringBuilder();
                StringBuilder values = new StringBuilder();
                StringBuilder updates = new StringBuilder();
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    DataColumn col = table.Columns[i];
                    if (i > 0)
                    {
                        columns.Append(",");
                        values.Append(",");
                    }
                    columns.Append(col.ColumnName);
                    values.Append("@" + col.ColumnName);
                    if (col.ColumnName != idColumn)
                    {
                        if (updates.Length > 0)
                            updates.Append(",");
                        updates.Append(col.ColumnName);
                        updates.Append("=@" + col.ColumnName);
                    }
                }

                string sql = "INSERT INTO " + sqlTable + " (" + columns + ") VALUES (" + values + ")"
                    + " ON DUPLICATE KEY UPDATE " + updates;
                using (MySqlCommand cmd = new MySqlCommand(sql, conn, tx))
                {
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        DataColumn col = table.Columns[i];
                        object val = row[col];
                        if (val == null || val == DBNull.Value)
                            cmd.Parameters.AddWithValue("@" + col.ColumnName, DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@" + col.ColumnName, val);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}