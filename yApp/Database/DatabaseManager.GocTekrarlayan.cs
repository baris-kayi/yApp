using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    // Tekrarlayan görevlerin birleştirilmesi — taşımaların en
    // karmaşığı, 15 testi var (GocTestleri). Eskiden her hafta günü
    // ayrı bir satırdı; artık tek satır ve günler RecurringPattern'da.
    internal static partial class DatabaseManager
    {
        // Tekrarlayan görev eskiden her hafta günü için ayrı satırdı:
        // "Every Day" yedi kayıt üretiyor, birini silmek diğer altısını
        // bırakıyordu. Artık tek satır, günler RecurringPattern'da virgülle
        // ayrılıyor. Aynı başlık + açıklamaya sahip tekrarlayan satırlar tek
        // görevin günleri sayılıp birleştirilir.
        private static void TekrarlayanGorevleriBirlestir(SQLiteConnection conn)
        {
            if (AyarOku(conn, "RecurringMerged") == "1") return;

            // Başlangıç günü olmayan görev geçmişteki her haftada görünürdü.
            // Elimizdeki en eski iz oluşturma tarihi.
            Calistir(conn, @"
                UPDATE Tasks SET StartDate = DATE(CreatedDate)
                WHERE IsRecurring = 1 AND (StartDate IS NULL OR StartDate = '');");

            // Daha eski bir tamamlanma kaydı varsa başlangıcı oraya çek;
            // yoksa o gün görev görünmez olur ve geçmiş kayıp sanılırdı.
            Calistir(conn, @"
                UPDATE Tasks SET StartDate =
                    (SELECT MIN(c.Date) FROM TaskCompletions c
                     WHERE c.TaskId = Tasks.Id)
                WHERE IsRecurring = 1
                  AND (SELECT MIN(c.Date) FROM TaskCompletions c
                       WHERE c.TaskId = Tasks.Id) < StartDate;");

            using (SQLiteTransaction tran = conn.BeginTransaction())
            {
                foreach (List<int> grup in TekrarGruplari(conn, tran))
                    GrubuBirlestir(conn, tran, grup);

                tran.Commit();
            }

            AyarYaz(conn, "RecurringMerged", "1");
        }

        // Tekrarlayan satırları başlık + açıklamaya göre gruplar.
        // Tek satırlık gruplar da döner: desenleri yine normalleştirilir.
        private static List<List<int>> TekrarGruplari(
            SQLiteConnection conn, SQLiteTransaction tran)
        {
            Dictionary<string, List<int>> grupIndeksi =
                new Dictionary<string, List<int>>();
            List<List<int>> gruplar = new List<List<int>>();

            using (SQLiteCommand cmd = new SQLiteCommand(@"
                SELECT Id, Title, IFNULL(Description, '') AS Aciklama
                FROM Tasks WHERE IsRecurring = 1 ORDER BY Id", conn, tran))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string anahtar = reader["Title"] + "\u0001" + reader["Aciklama"];

                    List<int> grup;
                    if (!grupIndeksi.TryGetValue(anahtar, out grup))
                    {
                        grup = new List<int>();
                        grupIndeksi[anahtar] = grup;
                        gruplar.Add(grup);
                    }
                    grup.Add(Convert.ToInt32(reader["Id"]));
                }
            }
            return gruplar;
        }

        // Grubun ilk satırı kalır; günler ve tamamlanma kayıtları ona
        // toplanıp diğer satırlar silinir.
        private static void GrubuBirlestir(
            SQLiteConnection conn, SQLiteTransaction tran, List<int> idler)
        {
            int kalan = idler[0];
            List<string> gunler = new List<string>();
            string enErken = null;

            foreach (int id in idler)
            {
                using (SQLiteCommand cmd = new SQLiteCommand(@"
                    SELECT IFNULL(RecurringPattern, '') AS Desen,
                           IFNULL(StartDate, '') AS Baslangic
                    FROM Tasks WHERE Id = @Id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) continue;

                        foreach (string gun in reader["Desen"].ToString().Split(','))
                        {
                            string temiz = gun.Trim();
                            if (temiz.Length > 0 && !gunler.Contains(temiz))
                                gunler.Add(temiz);
                        }

                        string baslangic = reader["Baslangic"].ToString();
                        if (baslangic.Length > 0 && (enErken == null
                                || string.CompareOrdinal(baslangic, enErken) < 0))
                            enErken = baslangic;
                    }
                }
            }

            using (SQLiteCommand cmd = new SQLiteCommand(@"
                UPDATE Tasks SET RecurringPattern = @Desen, StartDate = @Baslangic
                WHERE Id = @Id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Desen", HaftaSirasinaDiz(gunler));
                cmd.Parameters.AddWithValue("@Baslangic", enErken ?? "");
                cmd.Parameters.AddWithValue("@Id", kalan);
                cmd.ExecuteNonQuery();
            }

            for (int i = 1; i < idler.Count; i++)
            {
                // Tamamlanma kayıtları kalan satıra geçer. Aynı güne iki kayıt
                // düşerse UNIQUE kısıtı nedeniyle atlanır; artanı siliyoruz.
                using (SQLiteCommand cmd = new SQLiteCommand(@"
                    UPDATE OR IGNORE TaskCompletions SET TaskId = @Kalan
                    WHERE TaskId = @Eski", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Kalan", kalan);
                    cmd.Parameters.AddWithValue("@Eski", idler[i]);
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(
                    "DELETE FROM TaskCompletions WHERE TaskId = @Eski", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Eski", idler[i]);
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(
                    "DELETE FROM Tasks WHERE Id = @Eski", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Eski", idler[i]);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static readonly string[] haftaGunleri =
        {
            "Monday", "Tuesday", "Wednesday",
            "Thursday", "Friday", "Saturday", "Sunday"
        };

        private static string HaftaSirasinaDiz(List<string> gunler)
        {
            List<string> sirali = new List<string>();
            foreach (string gun in haftaGunleri)
                if (gunler.Contains(gun)) sirali.Add(gun);

            // Tanımadığımız bir değer varsa kaybetmeyelim.
            foreach (string gun in gunler)
                if (!sirali.Contains(gun)) sirali.Add(gun);

            return string.Join(",", sirali);
        }
    }
}
