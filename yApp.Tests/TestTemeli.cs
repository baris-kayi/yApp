using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// Testler YAPP_DATA_DIR ortam değişkenini kullanıyor; o süreç genelinde
// olduğu için testler paralel koşarsa birbirinin klasörünü ezer.
[assembly: DoNotParallelize]

namespace yApp.Tests
{
    // Arayüz testleri uygulamayla AYNI metin motorunu kullanmalı.
    // Program.cs açılışta SetCompatibleTextRenderingDefault(false)
    // çağırıyor; test ana makinesi çağırmıyordu ve varsayılan GDI+
    // yolunda kalıyordu. Fark sessiz ama büyük: AutoSize bir etiketin
    // genişliğini GDI+ ile emojiyi kutu sayarak 24 piksel, uygulamanın
    // kullandığı TextRenderer ile gerçek glifi ölçerek 47 piksel
    // buluyor. Yani testler, kullanıcının gördüğünden başka bir
    // yerleşimi ölçüyordu — ikonun başlığın ilk harfini sildiği hata
    // tam bu yüzden hiçbir teste yakalanmadı.
    //
    // Çağrının süreçte ilk pencere açılmadan ÖNCE yapılması şart;
    // [AssemblyInitialize] bunu garanti eden tek yer.
    [TestClass]
    public static class TestOrtami
    {
        [AssemblyInitialize]
        public static void Kur(TestContext baglam)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }
    }

    // Her test kendi geçici veri klasöründe çalışır. AppPaths.DataFolder
    // YAPP_DATA_DIR'i her erişimde okuduğu için klasörü değiştirmek
    // veritabanını da değiştiriyor.
    public abstract class TestTemeli
    {
        private string klasor;
        private string mirasKlasor;

        protected string VeriKlasoru { get { return klasor; } }
        protected string VeritabaniYolu { get { return Path.Combine(klasor, "taskflow.db"); } }
        protected string YedekKlasoru { get { return Path.Combine(klasor, "backups"); } }

        // Eski sürümün klasörü: taşımalar buradan okuyor. Gerçek
        // Application.StartupPath (yani bin\Debug) yerine geçici bir
        // klasöre yönlendiriliyor — testler asla uygulamanın kendi
        // klasörüne yazmamalı.
        //
        // Klasör BİLEREK oluşturulmuyor: taşımaların "klasör yoksa
        // sessizce geç" dalı da sınanabilsin. İhtiyaç duyan test
        // MirasKlasoruKur() çağırıyor.
        protected string MirasKlasoru { get { return mirasKlasor; } }

        protected void MirasKlasoruKur()
        {
            Directory.CreateDirectory(mirasKlasor);
        }

        [TestInitialize]
        public void Hazirla()
        {
            string temel = Path.Combine(Path.GetTempPath(),
                "yApp-test-" + Guid.NewGuid().ToString("N"));

            klasor = Path.Combine(temel, "veri");
            mirasKlasor = Path.Combine(temel, "miras");

            Directory.CreateDirectory(klasor);
            Environment.SetEnvironmentVariable("YAPP_DATA_DIR", klasor);
            Environment.SetEnvironmentVariable("YAPP_LEGACY_DIR", mirasKlasor);
        }

        [TestCleanup]
        public void Temizle()
        {
            Environment.SetEnvironmentVariable("YAPP_DATA_DIR", null);
            Environment.SetEnvironmentVariable("YAPP_LEGACY_DIR", null);

            try
            {
                // İkisinin de üstündeki ortak klasör silinir.
                string temel = Path.GetDirectoryName(klasor);
                if (Directory.Exists(temel)) Directory.Delete(temel, true);
            }
            catch (IOException)
            {
                // Dosya hâlâ açıksa testi bunun için düşürmeyelim;
                // klasör geçici dizinde kalır.
            }
        }

        // ── SQL YARDIMCILARI ─────────────────────────────────────

        protected void Calistir(string sql)
        {
            Calistir(VeritabaniYolu, sql);
        }

        protected static void Calistir(string veritabani, string sql)
        {
            using (SQLiteConnection conn = Baglan(veritabani))
            {
                conn.Open();
                foreach (string parca in sql.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(parca)) continue;
                    using (SQLiteCommand cmd = new SQLiteCommand(parca, conn))
                        cmd.ExecuteNonQuery();
                }
            }
        }

        protected int Sayi(string sql)
        {
            return Sayi(VeritabaniYolu, sql);
        }

        protected static int Sayi(string veritabani, string sql)
        {
            return Convert.ToInt32(Deger(veritabani, sql));
        }

        protected string Metin(string sql)
        {
            object sonuc = Deger(VeritabaniYolu, sql);
            return sonuc == null || sonuc == DBNull.Value ? null : sonuc.ToString();
        }

        protected static object Deger(string veritabani, string sql)
        {
            using (SQLiteConnection conn = Baglan(veritabani))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    return cmd.ExecuteScalar();
            }
        }

        protected bool SutunVar(string tablo, string sutun)
        {
            using (SQLiteConnection conn = Baglan(VeritabaniYolu))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "PRAGMA table_info(" + tablo + ");", conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        if (string.Equals(reader["name"].ToString(), sutun,
                                StringComparison.OrdinalIgnoreCase))
                            return true;
                }
            }
            return false;
        }

        private static SQLiteConnection Baglan(string veritabani)
        {
            return new SQLiteConnection("Data Source=" + veritabani + ";Version=3;");
        }

        // ── ESKİ ŞEMA ────────────────────────────────────────────

        // StartDate/EndDate'ten önceki Tasks tablosu. Taşıma testleri
        // gerçek bir eski veritabanına karşı koşsun diye elle kuruluyor.
        protected void EskiSemaKur()
        {
            Calistir(@"
                CREATE TABLE SchemaInfo (Key TEXT PRIMARY KEY, Value TEXT);
                CREATE TABLE Tasks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    IsCompleted INTEGER DEFAULT 0,
                    CreatedDate TEXT NOT NULL,
                    DueDate TEXT,
                    TaskType TEXT NOT NULL,
                    IsRecurring INTEGER DEFAULT 0,
                    RecurringPattern TEXT,
                    CompletedDate TEXT);
                CREATE TABLE TaskCompletions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TaskId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    UNIQUE (TaskId, Date));");
        }

        // Eski şemada taşımaları atlamak için bayrakları işaretler;
        // test yalnızca ilgilendiği taşımayı çalıştırmış olur.
        protected void BayrakYaz(string anahtar)
        {
            Calistir("INSERT OR REPLACE INTO SchemaInfo (Key, Value) VALUES ('"
                + anahtar + "', '1');");
        }

        protected void EskiTekrarlayanGorev(int id, string baslik, string aciklama,
            string gun, string olusturma)
        {
            Calistir(string.Format(@"
                INSERT INTO Tasks
                    (Id, Title, Description, CreatedDate, DueDate,
                     TaskType, IsRecurring, RecurringPattern)
                VALUES ({0}, '{1}', '{2}', '{3}', '', 'Weekly', 1, '{4}');",
                id, baslik, aciklama, olusturma, gun));
        }

        protected void TamamlanmaEkle(int taskId, string gun)
        {
            Calistir(string.Format(
                "INSERT INTO TaskCompletions (TaskId, Date) VALUES ({0}, '{1}');",
                taskId, gun));
        }
    }
}
