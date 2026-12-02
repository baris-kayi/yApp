using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    // Veritabanının kopyasını almak ve geri yüklemek.
    //
    // Uygulamanın içinde yedekleme yoktu: tek kopya %AppData% altında
    // duruyordu ve şema taşımaları satır birleştirip silebiliyor. Artık
    // taşıma çalışmadan önce kendiliğinden bir kopya alınıyor, kullanıcı da
    // istediği an yedek alıp geri yükleyebiliyor.
    internal static class BackupManager
    {
        // backups klasöründe kaç kopya saklanır. Hem göç öncesi
        // otomatik kopyalar hem geri yükleme güvenlik kopyaları aynı
        // klasöre aynı adlandırmayla yazıldığı için sınır ikisini
        // birlikte sayar.
        private const int saklananYedekSayisi = 5;

        // Bunlardan biri eksikse taşıma çalışacak demektir.
        private static readonly string[] gocBayraklari =
        {
            "CompletionsMigrated",
            "DueDateIsSchedule",
            "GoalsMigrated",
            "RecurringMerged"
        };

        public static string OtomatikKlasor
        {
            get { return Path.Combine(AppPaths.DataFolder, "backups"); }
        }

        // Kaydetme penceresine önerilen ad: yApp-yedek-20261101-1432.db
        public static string OnerilenDosyaAdi()
        {
            return "yApp-yedek-"
                + DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture)
                + ".db";
        }

        // ── ELLE YEDEKLEME ───────────────────────────────────────

        public static void Yedekle(string hedef)
        {
            string kaynak = AppPaths.DatabasePath;

            if (!File.Exists(kaynak))
                throw new DatabaseException(
                    "There is nothing to back up yet.\n\n"
                    + "No data has been saved.", null);

            try
            {
                File.Copy(kaynak, hedef, true);
            }
            catch (Exception ex)
            {
                throw Cevir(ex, "yApp could not write the backup file.");
            }
        }

        // ── GERİ YÜKLEME ─────────────────────────────────────────

        // Verilen dosyayı veritabanının yerine koyar. Mevcut dosyanın bir
        // kopyası önce backups klasörüne alınır: yanlış yedek seçilirse
        // geri dönülebilsin.
        public static void GeriYukle(string kaynak)
        {
            Dogrula(kaynak);

            string hedef = AppPaths.DatabasePath;

            try
            {
                if (File.Exists(hedef)) Kopyala(hedef);
                File.Copy(kaynak, hedef, true);
            }
            catch (DatabaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw Cevir(ex, "yApp could not restore the backup.");
            }

            // Geri yükleme bitti; biriken güvenlik kopyalarını buda.
            // Try'ın dışında: budama ev işi ve başarısız olsa bile geri
            // yükleme olmuş sayılır, kullanıcıya hata gösterilmemeli.
            // EskileriTemizle kendi içinde yutuyor.
            EskileriTemizle();
        }

        // Seçilen dosya gerçekten bir yApp veritabanı mı? Yanlış dosya
        // geri yüklenirse eldeki veri geri dönülmez biçimde giderdi.
        private static void Dogrula(string yol)
        {
            if (!File.Exists(yol))
                throw new DatabaseException(
                    "The selected file could not be found.", null);

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(
                    "Data Source=" + yol + ";Version=3;Read Only=True;"))
                {
                    conn.Open();

                    if (!TabloVarMi(conn, "Tasks"))
                        throw new DatabaseException(
                            "That file is not a yApp backup.\n\n"
                            + "Choose a .db file saved by yApp.", null);
                }
            }
            catch (DatabaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatabaseException(
                    "That file could not be opened as a yApp backup.\n\n"
                    + "It may be damaged or not a database file.", ex);
            }
        }

        // ── OTOMATİK KOPYA ───────────────────────────────────────

        // Taşıma çalışacaksa önce dosyanın bir kopyası alınır. Taşımalar
        // satır birleştirip siliyor ve geri alınamıyor.
        public static void GocOncesiYedekle()
        {
            try
            {
                if (!File.Exists(AppPaths.DatabasePath)) return;   // yeni kurulum
                if (!GocBekliyorMu()) return;                      // şema güncel

                Kopyala(AppPaths.DatabasePath);
                EskileriTemizle();
            }
            catch (Exception ex)
            {
                // Kopya alınamazsa açılışı durdurmuyoruz: taşımanın kendisi
                // zaten transaction içinde ve kullanıcı uygulamasız kalmamalı.
                System.Diagnostics.Debug.WriteLine(
                    "Otomatik yedek alınamadı: " + ex.Message);
            }
        }

        private static bool GocBekliyorMu()
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();

                // SchemaInfo yoksa veritabanı taşımaların hiçbirini görmemiş.
                if (!TabloVarMi(conn, "SchemaInfo")) return true;

                List<string> tamamlananlar = new List<string>();
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT Key FROM SchemaInfo WHERE Value = '1'", conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        tamamlananlar.Add(reader["Key"].ToString());
                }

                foreach (string bayrak in gocBayraklari)
                    if (!tamamlananlar.Contains(bayrak)) return true;

                return false;
            }
        }

        // ── YARDIMCILAR ──────────────────────────────────────────

        // Dosyayı backups klasörüne zaman damgalı adla kopyalar.
        private static void Kopyala(string kaynak)
        {
            Directory.CreateDirectory(OtomatikKlasor);

            string hedef = Path.Combine(OtomatikKlasor,
                "taskflow-"
                + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)
                + ".db");

            File.Copy(kaynak, hedef, true);
        }

        // Adlar zaman damgalı olduğu için sıralı karşılaştırma tarih
        // sırasını verir; en yenilerden saklananYedekSayisi kadarı kalır.
        // Hem göç öncesi kopyalar hem geri yükleme güvenlik kopyaları
        // buradan geçiyor.
        private static void EskileriTemizle()
        {
            // Geri yükleme yolundan da çağrılıyor; orada klasör henüz
            // hiç oluşmamış olabilir.
            if (!Directory.Exists(OtomatikKlasor)) return;

            string[] dosyalar;
            try
            {
                dosyalar = Directory.GetFiles(OtomatikKlasor, "taskflow-*.db");
            }
            catch (Exception ex)
            {
                // Budama ne göçü ne geri yüklemeyi durdurmalı.
                System.Diagnostics.Debug.WriteLine(
                    "Yedek listesi okunamadı: " + ex.Message);
                return;
            }

            if (dosyalar.Length <= saklananYedekSayisi) return;

            Array.Sort(dosyalar, StringComparer.Ordinal);

            for (int i = 0; i < dosyalar.Length - saklananYedekSayisi; i++)
            {
                try
                {
                    File.Delete(dosyalar[i]);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Eski yedek silinemedi: " + ex.Message);
                }
            }
        }

        private static bool TabloVarMi(SQLiteConnection conn, string ad)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @Ad",
                conn))
            {
                cmd.Parameters.AddWithValue("@Ad", ad);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Dosya hatalarını kullanıcıya gösterilebilecek metne çevirir;
        // DatabaseUi.Try yalnızca DatabaseException yakalıyor.
        private static DatabaseException Cevir(Exception ex, string baslik)
        {
            if (ex is UnauthorizedAccessException)
                return new DatabaseException(
                    baslik + "\n\nyApp is not allowed to write there. "
                    + "Choose another folder.", ex);

            return new DatabaseException(baslik + "\n\n" + ex.Message, ex);
        }
    }
}
