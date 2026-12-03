using System;
using System.Collections.Generic;
using System.Globalization;
using System.Data.SQLite;
using yApp.Database;
using yApp.Helpers;
using yApp.Models;

namespace yApp.Services
{
    internal class TaskService
    {
        // Görev ekle
        public static void AddTask(yappItem task)
        {
            AddTasks(new List<yappItem> { task });
        }

        // Birden çok görevi tek işlemde ekler.
        // Tekrarlayan görev her gün için ayrı satır ürettiğinden, ortada
        // bir hata olursa yarısı kayıtlı kalmasın diye transaction kullanılıyor.
        public static void AddTasks(List<yappItem> tasks)
        {
            if (tasks == null || tasks.Count == 0) return;

            DatabaseManager.Execute(conn =>
            {
                string query = @"
                    INSERT INTO Tasks
                        (Title, Description, IsCompleted, CreatedDate, DueDate,
                         TaskType, IsRecurring, RecurringPattern, CompletedDate,
                         StartDate, EndDate)
                    VALUES
                        (@Title, @Description, 0, @CreatedDate, @DueDate,
                         @TaskType, @IsRecurring, @RecurringPattern, NULL,
                         @StartDate, @EndDate)";

                using (SQLiteTransaction tran = conn.BeginTransaction())
                {
                    foreach (yappItem task in tasks)
                    {
                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Title", task.Title);
                            cmd.Parameters.AddWithValue("@Description", task.Description ?? "");
                            cmd.Parameters.AddWithValue("@CreatedDate", ZamanMetni(task.CreatedDate));
                            cmd.Parameters.AddWithValue("@DueDate", GunMetni(task.DueDate));
                            cmd.Parameters.AddWithValue("@TaskType", TurMetni(task.IsRecurring));
                            cmd.Parameters.AddWithValue("@IsRecurring", task.IsRecurring ? 1 : 0);
                            cmd.Parameters.AddWithValue("@RecurringPattern", task.RecurringPattern ?? "");
                            cmd.Parameters.AddWithValue("@StartDate", GunMetni(task.StartDate));
                            cmd.Parameters.AddWithValue("@EndDate", GunMetni(task.EndDate));
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                }
            });
        }

        // Görevi güncelle. CreatedDate'e dokunulmaz, o görevin oluşturulduğu
        // andır. Tamamlanma kayıtları da silinmez: tekrar deseninden çıkarılan
        // günlerin kaydı durur, gün geri eklenirse geçmiş yine görünür.
        public static void UpdateTask(yappItem task)
        {
            DatabaseManager.Execute(conn =>
            {
                string query = @"
                    UPDATE Tasks SET
                        Title            = @Title,
                        Description      = @Description,
                        TaskType         = @TaskType,
                        DueDate          = @DueDate,
                        IsRecurring      = @IsRecurring,
                        RecurringPattern = @RecurringPattern,
                        StartDate        = @StartDate,
                        EndDate          = @EndDate
                    WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Description", task.Description ?? "");
                    cmd.Parameters.AddWithValue("@TaskType", TurMetni(task.IsRecurring));
                    cmd.Parameters.AddWithValue("@DueDate", GunMetni(task.DueDate));
                    cmd.Parameters.AddWithValue("@IsRecurring", task.IsRecurring ? 1 : 0);
                    cmd.Parameters.AddWithValue("@RecurringPattern", task.RecurringPattern ?? "");
                    cmd.Parameters.AddWithValue("@StartDate", GunMetni(task.StartDate));
                    cmd.Parameters.AddWithValue("@EndDate", GunMetni(task.EndDate));
                    cmd.Parameters.AddWithValue("@Id", task.Id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // Belirli bir güne ait görevleri getir.
        // Tekrarlamayan görev planlandığı günde (DueDate), tekrarlayan görev
        // hafta gününe göre (RecurringPattern) listelenir. Tekrar deseni tek
        // satırda virgülle ayrılmış durduğu için gün adı listede aranır;
        // StartDate/EndDate de görevi kendi aralığıyla sınırlar.
        // IsCompleted, o güne ait TaskCompletions kaydından okunur — böylece
        // tekrarlayan bir görev her hafta bağımsız olarak tamamlanabilir.
        public static List<yappItem> GetTasksByDay(DateTime gun)
        {
            return DatabaseManager.Query(conn =>
            {
                List<yappItem> gorevler = new List<yappItem>();

                string query = @"
                    SELECT t.*,
                           (SELECT COUNT(*) FROM TaskCompletions c
                            WHERE c.TaskId = t.Id AND c.Date = @Gun) AS TamamlandiMi
                    FROM Tasks t
                    WHERE (t.IsRecurring = 0 AND DATE(t.DueDate) = @Gun)
                       OR (t.IsRecurring = 1
                           AND (',' || t.RecurringPattern || ',')
                               LIKE ('%,' || @GunAdi || ',%')
                           AND (t.StartDate IS NULL OR t.StartDate = ''
                                OR t.StartDate <= @Gun)
                           AND (t.EndDate IS NULL OR t.EndDate = ''
                                OR t.EndDate >= @Gun))
                    ORDER BY t.CreatedDate ASC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Gun", GunAnahtari(gun));
                    cmd.Parameters.AddWithValue("@GunAdi", GunAdi(gun));

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            gorevler.Add(Oku(reader));
                    }
                }
                return gorevler;
            });
        }

        // Başlık ya da açıklamada geçen görevleri arar.
        //
        // Haftalık görünüm yalnızca bakılan haftayı çiziyor; bir görevin
        // hangi haftada olduğunu bulmanın başka yolu yoktu.
        //
        // Eşleştirme veritabanında değil burada yapılıyor: SQLite'ın LIKE'ı
        // büyük/küçük harf ayrımını yalnızca ASCII harflerde yok sayar,
        // "Şubat" ile "şubat"ı eşleştiremezdi.
        public static List<yappItem> SearchTasks(string terim)
        {
            List<yappItem> sonuc = new List<yappItem>();
            if (string.IsNullOrWhiteSpace(terim)) return sonuc;

            string aranan = terim.Trim();

            foreach (yappItem gorev in TumGorevler())
            {
                // Eşleştirme Helpers/Metin'de: Türkçe harflerde de
                // büyük/küçük ayrımını yok sayar ve bölge ayarından
                // bağımsız davranır.
                if (Metin.Iceriyor(gorev.Title, aranan)
                    || Metin.Iceriyor(gorev.Description, aranan))
                    sonuc.Add(gorev);
            }

            return sonuc;
        }

        // Tekrarlamayanlar önce, içlerinde planlandığı güne göre yeniden
        // eskiye. Tamamlanma bir güne bağlı olduğu ve aramada tek bir gün
        // olmadığı için IsCompleted doldurulmuyor.
        private static List<yappItem> TumGorevler()
        {
            return DatabaseManager.Query(conn =>
            {
                List<yappItem> gorevler = new List<yappItem>();

                string query = @"
                    SELECT t.*, 0 AS TamamlandiMi
                    FROM Tasks t
                    ORDER BY t.IsRecurring ASC,
                             t.DueDate DESC,
                             t.CreatedDate DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        gorevler.Add(Oku(reader));
                }

                return gorevler;
            });
        }

        // Görevi o gün için tamamlandı olarak işaretle
        public static void CompleteTask(int taskId, DateTime gun)
        {
            DatabaseManager.Execute(conn =>
            {
                string query = @"
                    INSERT OR IGNORE INTO TaskCompletions (TaskId, Date)
                    VALUES (@Id, @Gun)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.Parameters.AddWithValue("@Gun", GunAnahtari(gun));
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // Görevin o güne ait tamamlanma kaydını geri al
        public static void UncompleteTask(int taskId, DateTime gun)
        {
            DatabaseManager.Execute(conn =>
            {
                string query = "DELETE FROM TaskCompletions WHERE TaskId = @Id AND Date = @Gun";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.Parameters.AddWithValue("@Gun", GunAnahtari(gun));
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // Görevi ve ona ait tüm tamamlanma kayıtlarını sil
        public static void DeleteTask(int taskId)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteTransaction tran = conn.BeginTransaction())
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "DELETE FROM TaskCompletions WHERE TaskId = @Id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Id", taskId);
                        cmd.ExecuteNonQuery();
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "DELETE FROM Tasks WHERE Id = @Id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Id", taskId);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
            });
        }

        // ── YARDIMCILAR ──────────────────────────────────────────

        private static yappItem Oku(SQLiteDataReader reader)
        {
            yappItem item = new yappItem();
            item.Id = Convert.ToInt32(reader["Id"]);
            item.Title = reader["Title"].ToString();
            item.Description = reader["Description"].ToString();
            item.IsCompleted = Convert.ToInt32(reader["TamamlandiMi"]) > 0;
            item.CreatedDate = TarihOku(reader["CreatedDate"]) ?? DateTime.Today;
            item.IsRecurring = Convert.ToInt32(reader["IsRecurring"]) == 1;
            item.RecurringPattern = reader["RecurringPattern"].ToString();
            item.DueDate = TarihOku(reader["DueDate"]);
            item.StartDate = TarihOku(reader["StartDate"]);
            item.EndDate = TarihOku(reader["EndDate"]);
            return item;
        }

        // Tarihler veritabanına her zaman değişmez (invariant) biçimde yazılır,
        // bu yüzden okurken de makinenin bölge ayarına bakılmamalı.
        private static DateTime? TarihOku(object deger)
        {
            if (deger == null || deger == DBNull.Value) return null;

            string metin = deger.ToString();
            if (string.IsNullOrWhiteSpace(metin)) return null;

            DateTime tarih;
            if (DateTime.TryParse(metin, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out tarih))
                return tarih;

            return null;
        }

        // TaskType sütunu NOT NULL ama hiçbir yerde okunmuyor: IsRecurring
        // zaten aynı ayrımı tutuyor. Eski veritabanlarını bozmamak için
        // yazmaya devam ediliyor, değer tek yerden türetiliyor.
        private static string TurMetni(bool tekrarlayan)
        {
            return tekrarlayan ? "Weekly" : "Daily";
        }

        // Boş tarih veritabanında boş metin olarak durur; DueDate ve
        // StartDate/EndDate karşılaştırmaları bu biçime dayanıyor.
        private static string GunMetni(DateTime? gun)
        {
            return gun.HasValue ? GunAnahtari(gun.Value) : "";
        }

        private static string GunAnahtari(DateTime gun)
        {
            return gun.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // CreatedDate saat de taşıyor. InvariantCulture şart: özel biçim
        // dizgisinde ":" kültürün SAAT AYIRICISI sayılıyor, üstelik
        // kültürün varsayılan takvimi Gregoryen değilse yıl bambaşka
        // çıkıyor. Ölçüldü (2026-12-03), 2026-06-03 14:05:09 için:
        //   tr-TR / en-US / de-DE : 2026-06-03 14:05:09
        //   th-TH (Budist)        : 2569-06-03 14:05:09
        //   ar-SA (Ümmülkura)     : 1447-12-17 14:05:09
        //   fa-IR (Fars)          : 1405-03-13 14:05:09
        private static string ZamanMetni(DateTime zaman)
        {
            return zaman.ToString("yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);
        }

        private static string GunAdi(DateTime gun)
        {
            // Tekrar deseni İngilizce gün adıyla saklanıyor (Monday, Tuesday, ...)
            string[] gunAdlari = { "Sunday", "Monday", "Tuesday",
                "Wednesday", "Thursday", "Friday", "Saturday" };
            return gunAdlari[(int)gun.DayOfWeek];
        }
    }
}
