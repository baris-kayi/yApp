using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace yApp.Database
{
    internal class DatabaseManager
    {
        private static string _dbPath = Path.Combine(
            Application.StartupPath, "taskflow.db");

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        }

        public static void InitializeDatabase()
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();

                string createTable = @"
                    CREATE TABLE IF NOT EXISTS Tasks (
                        Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title            TEXT NOT NULL,
                        Description      TEXT,
                        IsCompleted      INTEGER DEFAULT 0,
                        CreatedDate      TEXT NOT NULL,
                        DueDate          TEXT,
                        TaskType         TEXT NOT NULL,
                        IsRecurring      INTEGER DEFAULT 0,
                        RecurringPattern TEXT,
                        CompletedDate    TEXT
                    );";

                using (SQLiteCommand cmd = new SQLiteCommand(createTable, conn))
                {
                    string createMonthlyTasks = @"
                        CREATE TABLE IF NOT EXISTS MonthlyTasks (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title       TEXT NOT NULL,
                        Color       TEXT NOT NULL,
                        Days        TEXT NOT NULL,
                        YearMonth   TEXT NOT NULL
                    );";

                    using (SQLiteCommand cmd2 = new SQLiteCommand(createMonthlyTasks, conn))
                    {
                        cmd2.ExecuteNonQuery();
                    }



                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}