using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using yApp.Database;


namespace yApp.Services
{
    public class MonthlyTaskService
    {
        public class MonthlyTaskItem
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Color { get; set; }
            public List<int> Days { get; set; }
            public string YearMonth { get; set; }
        }

        // Görev ekle
        public static void AddMonthlyTask(MonthlyTaskItem task)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
                    INSERT INTO MonthlyTasks (Title, Color, Days, YearMonth)
                    VALUES (@Title, @Color, @Days, @YearMonth)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Color", task.Color);
                    cmd.Parameters.AddWithValue("@Days", string.Join(",", task.Days));
                    cmd.Parameters.AddWithValue("@YearMonth", task.YearMonth);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // O aya ait görevleri getir
        public static List<MonthlyTaskItem> GetMonthlyTasks(string yearMonth)
        {
            List<MonthlyTaskItem> tasks = new List<MonthlyTaskItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM MonthlyTasks WHERE YearMonth = @YearMonth";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@YearMonth", yearMonth);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MonthlyTaskItem item = new MonthlyTaskItem();
                            item.Id = Convert.ToInt32(reader["Id"]);
                            item.Title = reader["Title"].ToString();
                            item.Color = reader["Color"].ToString();
                            item.YearMonth = reader["YearMonth"].ToString();

                            item.Days = new List<int>();
                            string[] days = reader["Days"].ToString().Split(',');
                            foreach (string day in days)
                            {
                                if (int.TryParse(day, out int d))
                                    item.Days.Add(d);
                            }

                            tasks.Add(item);
                        }
                    }
                }
            }
            return tasks;
        }

        // Görev sil
        public static void DeleteMonthlyTask(int id)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM MonthlyTasks WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateMonthlyTask(MonthlyTaskItem task)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
            UPDATE MonthlyTasks 
            SET Title = @Title, Color = @Color, Days = @Days
            WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Color", task.Color);
                    cmd.Parameters.AddWithValue("@Days", string.Join(",", task.Days));
                    cmd.Parameters.AddWithValue("@Id", task.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
