using System;
using System.IO;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Models;
using yApp.Services;

namespace yApp.Tests
{
    [TestClass]
    public class BackupManagerTestleri : TestTemeli
    {
        private int YedekSayisi()
        {
            if (!Directory.Exists(YedekKlasoru)) return 0;
            return Directory.GetFiles(YedekKlasoru, "taskflow-*.db").Length;
        }

        private string SonYedek()
        {
            string[] dosyalar = Directory.GetFiles(YedekKlasoru, "taskflow-*.db");
            Array.Sort(dosyalar, StringComparer.Ordinal);
            return dosyalar[dosyalar.Length - 1];
        }

        private void GorevEkle(string baslik)
        {
            yappItem gorev = new yappItem();
            gorev.Title = baslik;
            gorev.Description = "";
            gorev.IsRecurring = false;
            gorev.RecurringPattern = "";
            gorev.CreatedDate = DateTime.Now;
            gorev.DueDate = new DateTime(2026, 6, 1);
            TaskService.AddTask(gorev);
        }

        // ── OTOMATİK KOPYA ───────────────────────────────────────

        [TestMethod]
        public void YeniKurulumdaOtomatikYedekAlinmaz()
        {
            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(0, YedekSayisi(),
                "Kaybedilecek veri yokken kopya alınmamalı.");
        }

        [TestMethod]
        public void SemaGuncelkenAcilistaYedekAlinmaz()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("gorev");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(0, YedekSayisi(),
                "Taşıma yokken her açılışta kopya alınmamalı.");
        }

        [TestMethod]
        public void GocBekleyenVeritabaniYedeklenir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, YedekSayisi(), "Taşıma öncesi kopya alınmalı.");
        }

        [TestMethod]
        public void OtomatikYedekGocOncesiHaliTutar()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks"),
                "Taşıma iki satırı birleştirmeliydi.");
            Assert.AreEqual(2, Sayi(SonYedek(), "SELECT COUNT(*) FROM Tasks"),
                "Yedek taşımadan önceki iki satırlı hali tutmalı.");
        }

        [TestMethod]
        public void GocBitinceYeniYedekAlinmaz()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");

            DatabaseManager.InitializeDatabase();
            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, YedekSayisi(), "İkinci açılışta yeni kopya olmamalı.");
        }

        [TestMethod]
        public void EnFazlaBesYedekSaklanir()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("gorev");

            Directory.CreateDirectory(YedekKlasoru);
            for (int gun = 1; gun <= 7; gun++)
            {
                File.Copy(VeritabaniYolu, Path.Combine(YedekKlasoru,
                    string.Format("taskflow-2026010{0}-120000.db", gun)));
            }

            // Şemayı geriye çekerek bir taşıma daha tetikle
            Calistir("DELETE FROM SchemaInfo WHERE Key='RecurringMerged';");
            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(5, YedekSayisi(), "En yeni beş kopya kalmalı.");
            Assert.IsFalse(File.Exists(Path.Combine(YedekKlasoru,
                "taskflow-20260101-120000.db")), "En eski kopya silinmeliydi.");
        }

        // ── ELLE YEDEKLEME ───────────────────────────────────────

        [TestMethod]
        public void ElleYedekVeriyiKopyalar()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("yedeklenecek");

            string hedef = Path.Combine(VeriKlasoru, "elle.db");
            BackupManager.Yedekle(hedef);

            Assert.IsTrue(File.Exists(hedef));
            Assert.AreEqual(1, Sayi(hedef, "SELECT COUNT(*) FROM Tasks WHERE Title='yedeklenecek'"));
        }

        [TestMethod]
        public void VeriYokkenYedeklemeAnlasilirHataVerir()
        {
            // InitializeDatabase hiç çağrılmadı: dosya yok.
            try
            {
                BackupManager.Yedekle(Path.Combine(VeriKlasoru, "elle.db"));
                Assert.Fail("Hata bekleniyordu.");
            }
            catch (DatabaseException ex)
            {
                StringAssert.Contains(ex.Message, "nothing to back up");
            }
        }

        [TestMethod]
        public void OnerilenDosyaAdiTarihIcerir()
        {
            string ad = BackupManager.OnerilenDosyaAdi();

            Assert.IsTrue(
                System.Text.RegularExpressions.Regex.IsMatch(
                    ad, @"^yApp-yedek-\d{8}-\d{4}\.db$"),
                "Ad yApp-yedek-YYYYAAGG-SSDD.db biçiminde olmalı, geldi: " + ad);
        }

        // ── GERİ YÜKLEME ─────────────────────────────────────────

        [TestMethod]
        public void GeriYuklemeVeriyiYedektekiHaleDondurur()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("ilk");

            string yedek = Path.Combine(VeriKlasoru, "elle.db");
            BackupManager.Yedekle(yedek);

            GorevEkle("yedekten sonraki");
            Assert.AreEqual(2, Sayi("SELECT COUNT(*) FROM Tasks"));

            BackupManager.GeriYukle(yedek);

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks"));
            Assert.AreEqual(0, Sayi(
                "SELECT COUNT(*) FROM Tasks WHERE Title='yedekten sonraki'"));
        }

        [TestMethod]
        public void GeriYuklemedenOnceMevcutVeriKopyalanir()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("ilk");
            string yedek = Path.Combine(VeriKlasoru, "elle.db");
            BackupManager.Yedekle(yedek);
            GorevEkle("yedekten sonraki");

            BackupManager.GeriYukle(yedek);

            Assert.AreEqual(1, YedekSayisi(), "Geri yükleme öncesi kopya alınmalı.");
            Assert.AreEqual(2, Sayi(SonYedek(), "SELECT COUNT(*) FROM Tasks"),
                "Kopya, geri yüklemeden önceki iki görevli hali tutmalı: "
                + "yanlış yedek seçilirse dönüş yolu bu.");
        }

        // Geri yükleme de backups klasörüne yazıyor ve aynı
        // taskflow-*.db adlandırmasını kullanıyor; saklama sınırı bu
        // yolda uygulanmıyordu, yani her geri yükleme kalıcı olarak bir
        // dosya daha bırakıyordu. Ölçüldü: 8 geri yükleme -> 8 dosya.
        [TestMethod]
        public void GeriYuklemeEskiGuvenlikKopyalariniBuduyor()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("gorev");

            string yedek = Path.Combine(VeriKlasoru, "elle.db");
            BackupManager.Yedekle(yedek);

            // Klasör zaten sınıra yakın olsun. Adlar zaman damgalı ve
            // 2026-01-0x bugünden eski, yani budanacak olanlar bunlar.
            Directory.CreateDirectory(YedekKlasoru);
            for (int gun = 1; gun <= 7; gun++)
            {
                File.Copy(VeritabaniYolu, Path.Combine(YedekKlasoru,
                    string.Format("taskflow-2026010{0}-120000.db", gun)));
            }

            Assert.AreEqual(7, YedekSayisi(),
                "kurgu geçerliliği: yedi kopyayla başlanmalı.");

            BackupManager.GeriYukle(yedek);

            // Geri yükleme bir kopya daha ekler (8), sonra budanır.
            Assert.AreEqual(5, YedekSayisi(),
                "Geri yükleme güvenlik kopyası alıyor ama saklama sınırını "
                + "da uygulamalı; yoksa kopyalar sınırsız birikir.");

            Assert.IsFalse(File.Exists(Path.Combine(YedekKlasoru,
                "taskflow-20260101-120000.db")),
                "Budama en eskiyi silmeli.");

            // Budama en yenileri bırakmalı: geri yüklemenin kendi kopyası
            // kalmalı, çünkü yanlış yedek seçilirse dönüş yolu o.
            string bugun = DateTime.Now.ToString("yyyyMMdd",
                CultureInfo.InvariantCulture);
            Assert.AreEqual(1, Directory.GetFiles(YedekKlasoru,
                    "taskflow-" + bugun + "-*.db").Length,
                "Geri yüklemenin kendi güvenlik kopyası budamadan sağ "
                + "çıkmalı: dönüş yolu o.");
        }

        [TestMethod]
        public void VeritabaniOlmayanDosyaGeriYuklenmez()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("gorev");

            string sahte = Path.Combine(VeriKlasoru, "sahte.txt");
            File.WriteAllText(sahte, "bu bir veritabani degil");

            try
            {
                BackupManager.GeriYukle(sahte);
                Assert.Fail("Hata bekleniyordu.");
            }
            catch (DatabaseException)
            {
            }

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks"),
                "Reddedilen geri yükleme veriye dokunmamalı.");
        }

        [TestMethod]
        public void BaskaBirSQLiteDosyasiGeriYuklenmez()
        {
            DatabaseManager.InitializeDatabase();
            GorevEkle("gorev");

            // Geçerli SQLite ama yApp değil: Tasks tablosu yok.
            string yabanci = Path.Combine(VeriKlasoru, "yabanci.db");
            Calistir(yabanci, "CREATE TABLE Baska (Id INTEGER);");

            try
            {
                BackupManager.GeriYukle(yabanci);
                Assert.Fail("Hata bekleniyordu.");
            }
            catch (DatabaseException ex)
            {
                StringAssert.Contains(ex.Message, "not a yApp backup");
            }

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks"));
        }

        [TestMethod]
        public void OlmayanDosyaGeriYuklenmez()
        {
            DatabaseManager.InitializeDatabase();

            try
            {
                BackupManager.GeriYukle(Path.Combine(VeriKlasoru, "yok.db"));
                Assert.Fail("Hata bekleniyordu.");
            }
            catch (DatabaseException ex)
            {
                StringAssert.Contains(ex.Message, "could not be found");
            }
        }
    }
}
