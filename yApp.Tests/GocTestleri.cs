using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;

namespace yApp.Tests
{
    // Şema taşımaları. Bir kez ve kullanıcının gerçek verisinde çalışıyor,
    // geri alınamıyor: en çok korunması gereken yer burası.
    [TestClass]
    public class GocTestleri : TestTemeli
    {
        [TestMethod]
        public void BosVeritabaniTumTablolariOlusturur()
        {
            DatabaseManager.InitializeDatabase();

            foreach (string tablo in new[] { "SchemaInfo", "Tasks", "TaskCompletions",
                                             "MonthlyTasks", "Goals", "Books",
                                             "Movies", "Profile" })
            {
                Assert.AreEqual(1, Sayi(
                    "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='" + tablo + "'"),
                    tablo + " tablosu oluşmadı.");
            }
        }

        [TestMethod]
        public void YeniVeritabaniTekrarAraligiSutunlariylaGelir()
        {
            DatabaseManager.InitializeDatabase();

            Assert.IsTrue(SutunVar("Tasks", "StartDate"), "StartDate yok.");
            Assert.IsTrue(SutunVar("Tasks", "EndDate"), "EndDate yok.");
        }

        [TestMethod]
        public void EskiSemayaTekrarAraligiSutunlariEklenir()
        {
            EskiSemaKur();
            Assert.IsFalse(SutunVar("Tasks", "StartDate"), "Eski şemada StartDate olmamalıydı.");

            DatabaseManager.InitializeDatabase();

            Assert.IsTrue(SutunVar("Tasks", "StartDate"), "StartDate eklenmedi.");
            Assert.IsTrue(SutunVar("Tasks", "EndDate"), "EndDate eklenmedi.");
        }

        // ── TEKRARLAYAN GÖREVLERİN BİRLEŞTİRİLMESİ ───────────────

        [TestMethod]
        public void AyniGorevinGunleriTekSatirdaBirlesir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");
            EskiTekrarlayanGorev(3, "spor", "", "Wednesday", "2026-06-03 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks WHERE Title='spor'"),
                "Üç satır tek satıra inmedi.");
            Assert.AreEqual("Monday,Tuesday,Wednesday",
                Metin("SELECT RecurringPattern FROM Tasks WHERE Title='spor'"),
                "Günler hafta sırasında birleşmedi.");
        }

        [TestMethod]
        public void BirlesenSatirinIdsiEnKucukOlandir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(4, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(9, "spor", "", "Friday", "2026-06-05 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(4, Sayi("SELECT Id FROM Tasks WHERE Title='spor'"),
                "Hayatta kalan satır en küçük Id olmalı.");
        }

        [TestMethod]
        public void GunlerHaftaSirasinaDizilir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "ders", "mat", "Friday", "2026-06-05 10:00:00");
            EskiTekrarlayanGorev(2, "ders", "mat", "Monday", "2026-06-08 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("Monday,Friday",
                Metin("SELECT RecurringPattern FROM Tasks WHERE Title='ders'"),
                "Günler eklenme sırasına göre değil hafta sırasına göre yazılmalı.");
        }

        [TestMethod]
        public void FarkliAciklamaliGorevAyriKalir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "ders", "mat", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "ders", "", "Monday", "2026-06-02 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(2, Sayi("SELECT COUNT(*) FROM Tasks WHERE Title='ders'"),
                "Açıklaması farklı olan görevler birleştirilmemeli.");
        }

        [TestMethod]
        public void BaslangicGunuOlusturmaTarihindenDoldurulur()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("2026-06-01",
                Metin("SELECT StartDate FROM Tasks WHERE Title='spor'"),
                "Başlangıç grubun en eski oluşturma tarihi olmalı.");
        }

        [TestMethod]
        public void DahaEskiTamamlanmaVarsaBaslangicGeriCekilir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            // Oluşturma tarihinden önceki bir tamamlanma kaydı: başlangıç
            // oraya çekilmezse o gün görev görünmez, geçmiş kayıp sanılır.
            TamamlanmaEkle(1, "2026-05-25");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("2026-05-25",
                Metin("SELECT StartDate FROM Tasks WHERE Title='spor'"));
        }

        [TestMethod]
        public void TamamlanmaKayitlariKalanSatiraTasinir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");
            TamamlanmaEkle(2, "2026-06-09");
            TamamlanmaEkle(2, "2026-06-16");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(2, Sayi("SELECT COUNT(*) FROM TaskCompletions WHERE TaskId=1"),
                "Kayıtlar kalan satıra taşınmadı.");
            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM TaskCompletions WHERE TaskId<>1"),
                "Yetim tamamlanma kaydı kaldı.");
        }

        [TestMethod]
        public void AyniGuneDusenTamamlanmaCakismasiAtlanir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");
            // İki ayrı satır aynı gün tamamlanmış: birleşince UNIQUE çakışır.
            TamamlanmaEkle(1, "2026-06-09");
            TamamlanmaEkle(2, "2026-06-09");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM TaskCompletions"),
                "Çakışan kayıt yutulmalı, kopya kalmamalı.");
        }

        [TestMethod]
        public void BirlestirmeIkinciCalistirmadaDegisiklikYapmaz()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            EskiTekrarlayanGorev(2, "spor", "", "Tuesday", "2026-06-02 10:00:00");

            DatabaseManager.InitializeDatabase();
            string ilk = Metin("SELECT RecurringPattern FROM Tasks WHERE Title='spor'");
            int ilkSayi = Sayi("SELECT COUNT(*) FROM Tasks");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(ilk, Metin("SELECT RecurringPattern FROM Tasks WHERE Title='spor'"));
            Assert.AreEqual(ilkSayi, Sayi("SELECT COUNT(*) FROM Tasks"));
        }

        [TestMethod]
        public void TekrarlamayanGorevlerBirlestirmedenEtkilenmez()
        {
            EskiSemaKur();
            BayrakYaz("DueDateIsSchedule");
            Calistir(@"
                INSERT INTO Tasks (Title, Description, CreatedDate, DueDate,
                                   TaskType, IsRecurring, RecurringPattern)
                VALUES ('alisveris', '', '2026-06-01 10:00:00', '2026-06-01', 'Daily', 0, '');
                INSERT INTO Tasks (Title, Description, CreatedDate, DueDate,
                                   TaskType, IsRecurring, RecurringPattern)
                VALUES ('alisveris', '', '2026-06-02 10:00:00', '2026-06-02', 'Daily', 0, '');");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(2, Sayi("SELECT COUNT(*) FROM Tasks WHERE Title='alisveris'"),
                "Tekrarlamayan görevler birleştirilmemeli.");
        }

        // ── PLANLANAN GÜNÜN DueDate'E TAŞINMASI ──────────────────

        [TestMethod]
        public void TekrarlamayanGorevinPlanlananGunuCreatedDatetenDoldurulur()
        {
            EskiSemaKur();
            Calistir(@"
                INSERT INTO Tasks (Title, Description, CreatedDate, DueDate,
                                   TaskType, IsRecurring, RecurringPattern)
                VALUES ('sunum', '', '2026-05-04 14:32:59', '', 'Daily', 0, '');");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("2026-05-04",
                Metin("SELECT DueDate FROM Tasks WHERE Title='sunum'"),
                "Planlanan gün CreatedDate'in gününden doldurulmalı.");
        }

        [TestMethod]
        public void TekrarlayanGorevinPlanlananGunuBosalir()
        {
            EskiSemaKur();
            EskiTekrarlayanGorev(1, "spor", "", "Monday", "2026-06-01 10:00:00");
            Calistir("UPDATE Tasks SET DueDate = '2026-06-01' WHERE Id = 1;");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("", Metin("SELECT DueDate FROM Tasks WHERE Title='spor'"),
                "Tekrarlayan görev tek güne bağlı değil, DueDate boş olmalı.");
        }
    }
}
