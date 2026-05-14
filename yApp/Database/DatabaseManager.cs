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

                string createBooks = @"
                    CREATE TABLE IF NOT EXISTS Books (
                        Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title   TEXT NOT NULL,
                        Author  TEXT,
                        Status  TEXT NOT NULL,
                        Rating  INTEGER DEFAULT 0,
                        Year    INTEGER NOT NULL
                    );";

                using (SQLiteCommand cmd3 = new SQLiteCommand(createBooks, conn))
                {
                    cmd3.ExecuteNonQuery();
                }

                string createMovies = @"
                    CREATE TABLE IF NOT EXISTS Movies (
                        Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title   TEXT NOT NULL,
                        Type    TEXT NOT NULL,
                        Status  TEXT NOT NULL,
                        Rating  INTEGER DEFAULT 0,
                        Year    INTEGER NOT NULL
                    );";

                using (SQLiteCommand cmd4 = new SQLiteCommand(createMovies, conn))
                {
                    cmd4.ExecuteNonQuery();
                }

                string createProfile = @"
                    CREATE TABLE IF NOT EXISTS Profile (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        FirstName   TEXT,
                        LastName    TEXT
                    );";

                using (SQLiteCommand cmd5 = new SQLiteCommand(createProfile, conn))
                {
                    cmd5.ExecuteNonQuery();
                }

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