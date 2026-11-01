using System;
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

            Execute(conn =>
            {
                TablolariOlustur(conn);
                TamamlanmaKayitlariniTasi(conn);
                PlanlananTarihiTasi(conn);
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
                    CompletedDate    TEXT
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
