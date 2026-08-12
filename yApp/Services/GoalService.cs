using System;
using System.Collections.Generic;
using System.Data.SQLite;
using yApp.Database;

namespace yApp.Services
{
    // Aylık hedefler (MonthlyView'ın sağ panelindeki defter).
    // Önceden hedefler_YYYY_MM.json dosyalarında tutuluyordu.
    public class GoalService
    {
        public class GoalItem
        {
            public string Title { get; set; }
            public bool IsCompleted { get; set; }
        }

        public static List<GoalItem> GetGoals(string yearMonth)
        {
            List<GoalItem> hedefler = new List<GoalItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT Title, IsCompleted FROM Goals
                    WHERE YearMonth = @YearMonth
                    ORDER BY Sira ASC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@YearMonth", yearMonth);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GoalItem item = new GoalItem();
                            item.Title = reader["Title"].ToString();
                            item.IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1;
                            hedefler.Add(item);
                        }
                    }
                }
            }
            return hedefler;
        }

        // O aya ait hedefleri tümüyle değiştirir.
        // Sondaki boş satırlar kaydedilmez.
        public static void SaveGoals(string yearMonth, List<GoalItem> hedefler)
        {
            List<GoalItem> kaydedilecek = new List<GoalItem>(hedefler);
            while (kaydedilecek.Count > 0)
            {
                GoalItem son = kaydedilecek[kaydedilecek.Count - 1];
                if (string.IsNullOrWhiteSpace(son.Title) && !son.IsCompleted)
                    kaydedilecek.RemoveAt(kaydedilecek.Count - 1);
                else
                    break;
            }

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();

                using (SQLiteTransaction tran = conn.BeginTransaction())
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "DELETE FROM Goals WHERE YearMonth = @YearMonth", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@YearMonth", yearMonth);
                        cmd.ExecuteNonQuery();
                    }

                    string insert = @"
                        INSERT INTO Goals (YearMonth, Sira, Title, IsCompleted)
                        VALUES (@YearMonth, @Sira, @Title, @IsCompleted)";

                    for (int i = 0; i < kaydedilecek.Count; i++)
                    {
                        using (SQLiteCommand cmd = new SQLiteCommand(insert, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@YearMonth", yearMonth);
                            cmd.Parameters.AddWithValue("@Sira", i);
                            cmd.Parameters.AddWithValue("@Title", kaydedilecek[i].Title ?? "");
                            cmd.Parameters.AddWithValue("@IsCompleted",
                                kaydedilecek[i].IsCompleted ? 1 : 0);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                }
            }
        }
    }
}
