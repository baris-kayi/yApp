using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    // hedefler_YYYY_MM.json dosyalarının Goals tablosuna aktarımı.
    // Diğer taşımalar SQL üzerinde çalışırken bu dosya sistemi ve
    // metin ayrıştırma işi, bu yüzden kendi dosyasında.
    internal static partial class DatabaseManager
    {
        // hedefler_YYYY_MM.json dosyalarını Goals tablosuna aktarır.
        private static void EskiHedefDosyalariniTasi(SQLiteConnection conn)
        {
            if (AyarOku(conn, "GoalsMigrated") == "1") return;

            try
            {
                string klasor = AppPaths.LegacyFolder;
                if (Directory.Exists(klasor))
                {
                    foreach (string dosya in Directory.GetFiles(klasor, "hedefler_*.json"))
                        HedefDosyasiniAktar(conn, dosya);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hedefler taşınamadı: " + ex.Message);
            }

            AyarYaz(conn, "GoalsMigrated", "1");
        }

        private static void HedefDosyasiniAktar(SQLiteConnection conn, string dosya)
        {
            // hedefler_2026_06.json → 2026-06
            string ad = Path.GetFileNameWithoutExtension(dosya);
            string tarihParcasi = ad.Replace("hedefler_", "").Replace("_", "-");

            DateTime ay;
            if (!DateTime.TryParseExact(tarihParcasi + "-01", "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out ay))
                return;

            string yearMonth = ay.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            // O ay için zaten kayıt varsa üzerine yazma.
            using (SQLiteCommand cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Goals WHERE YearMonth = @YearMonth", conn))
            {
                cmd.Parameters.AddWithValue("@YearMonth", yearMonth);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;
            }

            int sira = 0;
            foreach (string satir in File.ReadAllLines(dosya))
            {
                // Format: "metin|0" — metnin kendisi '|' içerebileceği için sondan ayrılır.
                int ayrac = satir.LastIndexOf('|');
                if (ayrac < 0) continue;

                string metin = satir.Substring(0, ayrac);
                bool tamamlandi = satir.Substring(ayrac + 1).Trim() == "1";

                using (SQLiteCommand cmd = new SQLiteCommand(@"
                    INSERT INTO Goals (YearMonth, Sira, Title, IsCompleted)
                    VALUES (@YearMonth, @Sira, @Title, @IsCompleted)", conn))
                {
                    cmd.Parameters.AddWithValue("@YearMonth", yearMonth);
                    cmd.Parameters.AddWithValue("@Sira", sira);
                    cmd.Parameters.AddWithValue("@Title", metin);
                    cmd.Parameters.AddWithValue("@IsCompleted", tamamlandi ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
                sira++;
            }
        }
    }
}
