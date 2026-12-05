using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    // Şema taşımaları: eski klasörden dosya taşıma, sütun ekleme ve
    // satır dönüştürme. Her biri SchemaInfo'daki bir bayrakla bir kez
    // çalışıyor. Geri alınamazlar; InitializeDatabase bunları
    // çağırmadan önce BackupManager.GocOncesiYedekle kopya alıyor.
    internal static partial class DatabaseManager
    {
        // ── TAŞIMA İŞLEMLERİ ─────────────────────────────────────

        // taskflow.db uygulama klasöründen %AppData%\yApp altına kopyalanır.
        // Eskisi yedek olarak yerinde bırakılır.
        private static void EskiVeritabaniniTasi()
        {
            try
            {
                string yeni = AppPaths.DatabasePath;
                if (File.Exists(yeni)) return;

                string eski = Path.Combine(AppPaths.LegacyFolder, "taskflow.db");
                if (File.Exists(eski))
                    File.Copy(eski, yeni);
            }
            catch (Exception ex)
            {
                // Taşıma başarısızsa uygulama boş veritabanıyla açılır.
                System.Diagnostics.Debug.WriteLine(
                    "Veritabanı taşınamadı: " + ex.Message);
            }
        }

        // Eski IsCompleted sütunundaki tamamlanma bilgisini TaskCompletions'a aktarır.
        private static void TamamlanmaKayitlariniTasi(SQLiteConnection conn)
        {
            if (AyarOku(conn, "CompletionsMigrated") == "1") return;

            // Tekrarlamayan görev, gösterildiği gün olan CreatedDate'te tamamlanmış sayılır.
            Calistir(conn, @"
                INSERT OR IGNORE INTO TaskCompletions (TaskId, Date)
                SELECT Id, DATE(CreatedDate) FROM Tasks
                WHERE IsCompleted = 1 AND IsRecurring = 0;");

            // Tekrarlayan görevde elimizdeki tek bilgi CompletedDate.
            Calistir(conn, @"
                INSERT OR IGNORE INTO TaskCompletions (TaskId, Date)
                SELECT Id, DATE(CompletedDate) FROM Tasks
                WHERE IsCompleted = 1 AND IsRecurring = 1
                  AND CompletedDate IS NOT NULL AND CompletedDate <> '';");

            AyarYaz(conn, "CompletionsMigrated", "1");
        }

        // CreatedDate eskiden iki iş birden yapıyordu: hem oluşturma zamanıydı
        // hem de görevin hangi gün gösterileceğini belirliyordu. Planlanan gün
        // artık DueDate'te tutuluyor; eski satırlar CreatedDate'ten doldurulur.
        private static void PlanlananTarihiTasi(SQLiteConnection conn)
        {
            if (AyarOku(conn, "DueDateIsSchedule") == "1") return;

            // Tekrarlamayan görev CreatedDate'in gününde gösteriliyordu.
            // Eski sürümlerden kalan dolu DueDate değerleri de üzerine yazılır;
            // görevin gerçekte göründüğü gün CreatedDate'ti.
            Calistir(conn, @"
                UPDATE Tasks SET DueDate = DATE(CreatedDate)
                WHERE IsRecurring = 0;");

            // Tekrarlayan görev tek bir güne değil hafta gününe bağlı,
            // planlanan tarihi yok.
            Calistir(conn, "UPDATE Tasks SET DueDate = '' WHERE IsRecurring = 1;");

            AyarYaz(conn, "DueDateIsSchedule", "1");
        }

        // StartDate/EndDate eski veritabanlarına sonradan eklenir;
        // CREATE TABLE IF NOT EXISTS var olan tabloya sütun eklemez.
        private static void TekrarAraligiSutunlariniEkle(SQLiteConnection conn)
        {
            SutunEkle(conn, "Tasks", "StartDate");
            SutunEkle(conn, "Tasks", "EndDate");
        }

        private static void SutunEkle(SQLiteConnection conn, string tablo, string sutun)
        {
            SutunEkle(conn, tablo, sutun, "TEXT");
        }

        // Türü verilen biçim. Eskiden her sütun TEXT'ti; profil
        // fotoğrafı BLOB olmak zorunda.
        private static void SutunEkle(SQLiteConnection conn, string tablo,
            string sutun, string tur)
        {
            if (SutunVarMi(conn, tablo, sutun)) return;
            Calistir(conn, "ALTER TABLE " + tablo + " ADD COLUMN "
                + sutun + " " + tur + ";");
        }

        // Eski kurulumlarda Profile tablosunda fotoğraf sütunu yok.
        // ALTER TABLE ... ADD COLUMN veri kaybetmiyor; mevcut
        // satırlarda değer NULL kalıyor, yani "fotoğraf seçilmemiş".
        private static void ProfilFotografiSutunuEkle(SQLiteConnection conn)
        {
            SutunEkle(conn, "Profile", "Photo", "BLOB");
        }

        private static bool SutunVarMi(SQLiteConnection conn, string tablo, string sutun)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "PRAGMA table_info(" + tablo + ");", conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), sutun,
                            StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }
    }
}
