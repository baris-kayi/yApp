using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using yApp.Database;
using yApp.Models;

namespace yApp.Services
{
    internal class TaskService
    {

        // Görev ekle
        public static void AddTask(yappItem task)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
                    INSERT INTO Tasks 
                        (Title, Description, IsCompleted, CreatedDate, DueDate, 
                         TaskType, IsRecurring, RecurringPattern, CompletedDate)
                    VALUES 
                        (@Title, @Description, 0, @CreatedDate, @DueDate,
                         @TaskType, @IsRecurring, @RecurringPattern, NULL)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Description", task.Description ?? "");
                    cmd.Parameters.AddWithValue("@CreatedDate", task.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@DueDate", task.DueDate.HasValue ? task.DueDate.Value.ToString("yyyy-MM-dd") : "");
                    cmd.Parameters.AddWithValue("@TaskType", task.TaskType);
                    cmd.Parameters.AddWithValue("@IsRecurring", task.IsRecurring ? 1 : 0);
                    cmd.Parameters.AddWithValue("@RecurringPattern", task.RecurringPattern ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Görevleri getir (türe göre: Daily, Weekly, Monthly)
        public static List<yappItem> GetTasks(string taskType)
        {
            List<yappItem> tasks = new List<yappItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Tasks WHERE TaskType = @TaskType ORDER BY CreatedDate DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskType", taskType);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            yappItem item = new yappItem();
                            item.Id = Convert.ToInt32(reader["Id"]);
                            item.Title = reader["Title"].ToString();
                            item.Description = reader["Description"].ToString();
                            item.IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1;
                            item.CreatedDate = DateTime.Parse(reader["CreatedDate"].ToString());
                            item.TaskType = reader["TaskType"].ToString();
                            item.IsRecurring = Convert.ToInt32(reader["IsRecurring"]) == 1;
                            item.RecurringPattern = reader["RecurringPattern"].ToString();

                            string dueDate = reader["DueDate"].ToString();
                            if (!string.IsNullOrEmpty(dueDate))
                                item.DueDate = DateTime.Parse(dueDate);

                            string completedDate = reader["CompletedDate"].ToString();
                            if (!string.IsNullOrEmpty(completedDate))
                                item.CompletedDate = DateTime.Parse(completedDate);

                            tasks.Add(item);
                        }
                    }
                }
            }
            return tasks;
        }

        public static List<yappItem> GetTasksByDay(DateTime gun)
        {
            List<yappItem> gorevler = new List<yappItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();

                //// O güne ait normal görevler
                //string query = @"
                //SELECT * FROM Tasks 
                //WHERE DATE(CreatedDate) = @Gun
                //ORDER BY CreatedDate ASC";

                string query = @"
                    SELECT * FROM Tasks 
                    WHERE DATE(CreatedDate) = @Gun
                    AND IsRecurring = 0
    
                    UNION ALL
    
                    SELECT * FROM Tasks
                    WHERE IsRecurring = 1
                    AND RecurringPattern = @GunAdi
                    ORDER BY CreatedDate ASC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Gun", gun.ToString("yyyy-MM-dd"));

                    // Günün İngilizce adını bul
                    string[] gunAdlari = { "Sunday", "Monday", "Tuesday",
                        "Wednesday", "Thursday", "Friday", "Saturday" };
                    string gunAdi = gunAdlari[(int)gun.DayOfWeek];
                    cmd.Parameters.AddWithValue("@GunAdi", gunAdi);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            yappItem item = new yappItem();
                            item.Id = Convert.ToInt32(reader["Id"]);
                            item.Title = reader["Title"].ToString();
                            item.Description = reader["Description"].ToString();
                            item.IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1;
                            item.CreatedDate = DateTime.Parse(reader["CreatedDate"].ToString());
                            item.TaskType = reader["TaskType"].ToString();
                            item.IsRecurring = Convert.ToInt32(reader["IsRecurring"]) == 1;
                            item.RecurringPattern = reader["RecurringPattern"].ToString();

                            string dueDate = reader["DueDate"].ToString();
                            if (!string.IsNullOrEmpty(dueDate))
                                item.DueDate = DateTime.Parse(dueDate);

                            string completedDate = reader["CompletedDate"].ToString();
                            if (!string.IsNullOrEmpty(completedDate))
                                item.CompletedDate = DateTime.Parse(completedDate);

                            gorevler.Add(item);
                        }
                    }
                }
            }
            return gorevler;
        }

        // Görevi tamamlandı olarak işaretle
        public static void CompleteTask(int taskId)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Tasks SET IsCompleted = 1, CompletedDate = @Date WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Görevi sil
        public static void DeleteTask(int taskId)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Tasks WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Görevi tamamlanmadı olarak geri al
        public static void UncompleteTask(int taskId)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Tasks SET IsCompleted = 0, CompletedDate = NULL WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
