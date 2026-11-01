using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    internal class DatabaseManager
    {
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                $"Data Source={AppPaths.DatabasePath};Version=3;");
        }

        // ── BAĞLANTI YARDIMCILARI ────────────────────────────────
        // Bağlantı açma/kapama ve hata çevirisi tek yerde. Servisler bu
        // ikisini kullanır; böylece her metotta using/Open tekrarı ve
        // yakalanmamış SQLite hatası kalmaz.

        public static T Query<T>(Func<SQLiteConnection, T> islem)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    return islem(conn);
                }
            }
            catch (DatabaseException)
            {
                throw;
            }
            catch (SQLiteException ex)
            {
                throw new DatabaseException(AnlasilirMesaj(ex), ex);
            }
            catch (IOException ex)
            {
                throw new DatabaseException(
                    "yApp could not read its data folder.\n\n" + KlasorSatiri(), ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new DatabaseException(
                    "yApp is not allowed to access its data folder.\n\n" + KlasorSatiri(), ex);
            }
        }

        public static void Execute(Action<SQLiteConnection> islem)
        {
            Query<object>(conn => { islem(conn); return null; });
        }

        private static string KlasorSatiri()
        {
            return "Data folder: " + AppPaths.DataFolder;
        }

        private static string AnlasilirMesaj(SQLiteException ex)
        {
            switch (ex.ResultCode)
            {
                case SQLiteErrorCode.Busy:
                case SQLiteErrorCode.Locked:
                    return "The database is currently in use.\n\n"
                        + "Another copy of yApp may still be running. "
                        + "Close it and try again.";

                case SQLiteErrorCode.Corrupt:
                case SQLiteErrorCode.NotADb:
                    return "The database file appears to be damaged.\n\n"
                        + "Move or delete taskflow.db to start with an empty "
                        + "database — but note this will lose saved data.\n\n"
                        + KlasorSatiri();

                case SQLiteErrorCode.ReadOnly:
                case SQLiteErrorCode.Perm:
                case SQLiteErrorCode.CantOpen:
                    return "yApp cannot write to its data folder.\n\n"
                        + "Check that the folder exists and is writable.\n\n"
                        + KlasorSatiri();

                case SQLiteErrorCode.Full:
                    return "There is not enough free disk space to save.\n\n"
                        + KlasorSatiri();

                default:
                    return "A database error occurred.\n\n" + ex.Message;
            }
        }

        public static void InitializeDatabase()
        {
            // Bağlantı açmak boş bir dosya oluşturduğu için taşıma önce yapılmalı.
            EskiVeritabaniniTasi();

            // Taşımalar satır birleştirip siliyor ve geri alınamıyor;
            // çalışacaklarsa önce dosyanın bir kopyası alınır.
            BackupManager.GocOncesiYedekle();

            Execute(conn =>
            {
                TablolariOlustur(conn);
                TamamlanmaKayitlariniTasi(conn);
                PlanlananTarihiTasi(conn);
                TekrarAraligiSutunlariniEkle(conn);
                TekrarlayanGorevleriBirlestir(conn);
                EskiHedefDosyalariniTasi(conn);
            });
        }

        // ── TABLOLAR ─────────────────────────────────────────────

        private static void TablolariOlustur(SQLiteConnection conn)
        {
            // Şema sürümü / taşıma bayrakları
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS SchemaInfo (
                    Key   TEXT PRIMARY KEY,
                    Value TEXT
                );");

            // CreatedDate: görevin oluşturulduğu an (yyyy-MM-dd HH:mm:ss).
            // DueDate:     görevin planlandığı gün (yyyy-MM-dd). Tekrarlayan
            //              görevlerde boştur — onlar RecurringPattern ile
            //              hafta gününe bağlanır.
            // RecurringPattern: tekrarlayan görevin hafta günleri, virgülle
            //              ayrılmış ("Monday,Thursday") — MonthlyTasks.Days
            //              ile aynı biçim.
            // StartDate /  tekrarlayan görevin geçerli olduğu aralık;
            // EndDate:     EndDate boşsa süresizdir.
            // TaskType /   artık okunmuyor. TaskType'ı IsRecurring,
            // CompletedDate: tamamlanmayı TaskCompletions tutuyor. İkisi de
            //              eski veritabanlarındaki taşımalar için duruyor.
            Calistir(conn, @"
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
                    CompletedDate    TEXT,
                    StartDate        TEXT,
                    EndDate          TEXT
                );");

            // Bir görevin HANGİ GÜN tamamlandığını tutar.
            // Tekrarlayan görevler tek satır olduğu için tamamlanma bilgisi
            // Tasks.IsCompleted'te tutulamaz — her hafta bağımsız olmalı.
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS TaskCompletions (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    TaskId INTEGER NOT NULL,
                    Date   TEXT NOT NULL,
                    UNIQUE (TaskId, Date)
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS MonthlyTasks (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title     TEXT NOT NULL,
                    Color     TEXT NOT NULL,
                    Days      TEXT NOT NULL,
                    YearMonth TEXT NOT NULL
                );");

            // Aylık hedefler — önceden hedefler_YYYY_MM.json dosyalarındaydı.
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Goals (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    YearMonth   TEXT NOT NULL,
                    Sira        INTEGER NOT NULL,
                    Title       TEXT,
                    IsCompleted INTEGER DEFAULT 0
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Books (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title  TEXT NOT NULL,
                    Author TEXT,
                    Status TEXT NOT NULL,
                    Rating INTEGER DEFAULT 0,
                    Year   INTEGER NOT NULL
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title  TEXT NOT NULL,
                    Type   TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    Rating INTEGER DEFAULT 0,
                    Year   INTEGER NOT NULL
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Profile (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT,
                    LastName  TEXT
                );");
        }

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
            if (SutunVarMi(conn, tablo, sutun)) return;
            Calistir(conn, "ALTER TABLE " + tablo + " ADD COLUMN " + sutun + " TEXT;");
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

        // ── YARDIMCILAR ──────────────────────────────────────────

        private static void Calistir(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static string AyarOku(SQLiteConnection conn, string key)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "SELECT Value FROM SchemaInfo WHERE Key = @Key", conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                object sonuc = cmd.ExecuteScalar();
                return sonuc == null ? null : sonuc.ToString();
            }
        }

        private static void AyarYaz(SQLiteConnection conn, string key, string value)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "INSERT OR REPLACE INTO SchemaInfo (Key, Value) VALUES (@Key, @Value)", conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                cmd.Parameters.AddWithValue("@Value", value);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
