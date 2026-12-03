using System;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Models;
using yApp.Services;

namespace yApp.Tests
{
    [TestClass]
    public class TaskServiceTestleri : TestTemeli
    {
        // 2026-06-01 pazartesi.
        private static readonly DateTime Pazartesi = new DateTime(2026, 6, 1);
        private static readonly DateTime Sali      = new DateTime(2026, 6, 2);
        private static readonly DateTime Carsamba  = new DateTime(2026, 6, 3);

        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        private static yappItem Gorev(string baslik)
        {
            yappItem gorev = new yappItem();
            gorev.Title = baslik;
            gorev.Description = "";
            gorev.IsRecurring = false;
            gorev.RecurringPattern = "";
            gorev.CreatedDate = DateTime.Now;
            return gorev;
        }

        private static yappItem Tekrarlayan(string baslik, string desen,
            DateTime baslangic, DateTime? bitis = null)
        {
            yappItem gorev = Gorev(baslik);
            gorev.IsRecurring = true;
            gorev.RecurringPattern = desen;
            gorev.DueDate = null;
            gorev.StartDate = baslangic;
            gorev.EndDate = bitis;
            return gorev;
        }

        private static bool Listede(DateTime gun, string baslik)
        {
            foreach (yappItem gorev in TaskService.GetTasksByDay(gun))
                if (gorev.Title == baslik) return true;
            return false;
        }

        private static yappItem Getir(DateTime gun, string baslik)
        {
            foreach (yappItem gorev in TaskService.GetTasksByDay(gun))
                if (gorev.Title == baslik) return gorev;
            return null;
        }

        // ── EKLEME VE LİSTELEME ──────────────────────────────────

        [TestMethod]
        public void TekrarlamayanGorevPlanlandigiGundeListelenir()
        {
            yappItem gorev = Gorev("alisveris");
            gorev.DueDate = Pazartesi;
            TaskService.AddTask(gorev);

            Assert.IsTrue(Listede(Pazartesi, "alisveris"));
            Assert.IsFalse(Listede(Sali, "alisveris"), "Başka günde görünmemeli.");
        }

        [TestMethod]
        public void CokluEklemeTumSatirlariYazar()
        {
            List<yappItem> gorevler = new List<yappItem>();
            for (int i = 0; i < 3; i++)
            {
                yappItem gorev = Gorev("gorev" + i);
                gorev.DueDate = Pazartesi;
                gorevler.Add(gorev);
            }

            TaskService.AddTasks(gorevler);

            Assert.AreEqual(3, Sayi("SELECT COUNT(*) FROM Tasks"));
        }

        [TestMethod]
        public void BosListeEklemeyiAtlar()
        {
            TaskService.AddTasks(new List<yappItem>());

            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM Tasks"));
        }

        // ── TEKRARLAYAN GÖREVİN ARALIĞI ──────────────────────────

        [TestMethod]
        public void TekrarlayanGorevDesendekiGunlerdeListelenir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday,Wednesday", Pazartesi));

            Assert.IsTrue(Listede(Pazartesi, "spor"), "Pazartesi görünmeli.");
            Assert.IsTrue(Listede(Carsamba, "spor"), "Çarşamba görünmeli.");
        }

        [TestMethod]
        public void TekrarlayanGorevDesendeOlmayanGundeListelenmez()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday,Wednesday", Pazartesi));

            Assert.IsFalse(Listede(Sali, "spor"));
        }

        // Desen tek satırda virgülle saklandığı için gün adı listede aranıyor;
        // parçalı eşleşme olmamalı.
        [TestMethod]
        public void GunAdiParcaliEslesmez()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Sunday", new DateTime(2026, 5, 1)));

            // "Sun" günü yok ama "Sunday" içinde geçiyor; pazar dışında
            // hiçbir güne düşmemeli.
            Assert.IsFalse(Listede(Pazartesi, "spor"));
            Assert.IsTrue(Listede(new DateTime(2026, 6, 7), "spor"), "Pazar görünmeli.");
        }

        [TestMethod]
        public void TekrarlayanGorevBaslangictanOnceListelenmez()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", new DateTime(2026, 6, 8)));

            Assert.IsFalse(Listede(Pazartesi, "spor"), "Başlangıçtan önceki pazartesi.");
            Assert.IsTrue(Listede(new DateTime(2026, 6, 8), "spor"), "Başlangıç günü dahil.");
        }

        [TestMethod]
        public void TekrarlayanGorevBitistenSonraListelenmez()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday",
                Pazartesi, new DateTime(2026, 6, 15)));

            Assert.IsTrue(Listede(new DateTime(2026, 6, 15), "spor"), "Bitiş günü dahil.");
            Assert.IsFalse(Listede(new DateTime(2026, 6, 22), "spor"), "Bitişten sonra.");
        }

        [TestMethod]
        public void BitisiOlmayanTekrarlayanGorevSuresizdir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));

            Assert.IsTrue(Listede(new DateTime(2030, 6, 3), "spor"),
                "Bitişi yoksa ileride de görünmeli.");
        }

        // ── TAMAMLAMA ────────────────────────────────────────────

        [TestMethod]
        public void TamamlamaYalnizcaOGuneIslenir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));
            int id = Sayi("SELECT Id FROM Tasks WHERE Title='spor'");

            TaskService.CompleteTask(id, Pazartesi);

            Assert.IsTrue(Getir(Pazartesi, "spor").IsCompleted,
                "O gün tamamlanmış görünmeli.");
            Assert.IsFalse(Getir(new DateTime(2026, 6, 8), "spor").IsCompleted,
                "Sonraki hafta bağımsız olmalı.");
        }

        [TestMethod]
        public void TamamlamaGeriAlinir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));
            int id = Sayi("SELECT Id FROM Tasks WHERE Title='spor'");

            TaskService.CompleteTask(id, Pazartesi);
            TaskService.UncompleteTask(id, Pazartesi);

            Assert.IsFalse(Getir(Pazartesi, "spor").IsCompleted);
        }

        [TestMethod]
        public void AyniGunIkiKezTamamlanirsaTekKayitKalir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));
            int id = Sayi("SELECT Id FROM Tasks WHERE Title='spor'");

            TaskService.CompleteTask(id, Pazartesi);
            TaskService.CompleteTask(id, Pazartesi);

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM TaskCompletions"));
        }

        // ── SİLME ────────────────────────────────────────────────

        [TestMethod]
        public void SilinenGorevinTamamlanmaKayitlariDaGider()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));
            int id = Sayi("SELECT Id FROM Tasks WHERE Title='spor'");
            TaskService.CompleteTask(id, Pazartesi);

            TaskService.DeleteTask(id);

            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM Tasks"));
            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM TaskCompletions"),
                "Yetim tamamlanma kaydı kalmamalı.");
        }

        // ── GÜNCELLEME ───────────────────────────────────────────

        [TestMethod]
        public void GuncellemeAlanlariDegistirirYeniSatirAcmaz()
        {
            yappItem gorev = Gorev("eski");
            gorev.DueDate = Pazartesi;
            TaskService.AddTask(gorev);

            yappItem guncel = Getir(Pazartesi, "eski");
            guncel.Title = "yeni";
            guncel.Description = "aciklama";
            guncel.DueDate = Carsamba;
            TaskService.UpdateTask(guncel);

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Tasks"));
            Assert.IsTrue(Listede(Carsamba, "yeni"));
            Assert.IsFalse(Listede(Pazartesi, "yeni"), "Eski güne düşmemeli.");
        }

        [TestMethod]
        public void GuncellemeOlusturmaTarihineDokunmaz()
        {
            yappItem gorev = Gorev("gorev");
            gorev.DueDate = Pazartesi;
            TaskService.AddTask(gorev);
            string once = Metin("SELECT CreatedDate FROM Tasks");

            yappItem guncel = Getir(Pazartesi, "gorev");
            guncel.Title = "degisti";
            TaskService.UpdateTask(guncel);

            Assert.AreEqual(once, Metin("SELECT CreatedDate FROM Tasks"),
                "CreatedDate görevin oluşturulduğu an, değişmemeli.");
        }

        [TestMethod]
        public void GuncellemeTamamlanmaKayitlariniSilmez()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday,Wednesday", Pazartesi));
            int id = Sayi("SELECT Id FROM Tasks WHERE Title='spor'");
            TaskService.CompleteTask(id, Carsamba);

            yappItem guncel = Getir(Pazartesi, "spor");
            guncel.RecurringPattern = "Monday";   // çarşamba desenden çıkıyor
            TaskService.UpdateTask(guncel);

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM TaskCompletions"),
                "Desenden çıkarılan günün kaydı silinmemeli; gün geri "
                + "eklenirse geçmiş yine görünmeli.");
            Assert.IsFalse(Listede(Carsamba, "spor"), "Çarşamba artık listelenmemeli.");
        }

        [TestMethod]
        public void TekrarlamayanGorevTekrarlayanaCevrilebilir()
        {
            yappItem gorev = Gorev("gorev");
            gorev.DueDate = Pazartesi;
            TaskService.AddTask(gorev);

            yappItem guncel = Getir(Pazartesi, "gorev");
            guncel.IsRecurring = true;
            guncel.RecurringPattern = "Wednesday";
            guncel.DueDate = null;
            guncel.StartDate = Pazartesi;
            TaskService.UpdateTask(guncel);

            Assert.IsTrue(Listede(Carsamba, "gorev"));
            Assert.IsFalse(Listede(Pazartesi, "gorev"));
        }

        // ── TARİH BİÇİMİ ─────────────────────────────────────────

        // Tarihler her zaman değişmez (invariant) biçimde yazılmalı; makinenin
        // bölge ayarı devreye girerse karşılaştırmalar sessizce bozulur.
        [TestMethod]
        public void TarihlerDegismezBicimdeYazilir()
        {
            // Testin adı "değişmez biçim" diyor ama kültürü sabitlemeden
            // bunu sınamıyordu: makine tr-TR (Gregoryen) olduğu için
            // kültürsüz ToString de aynı sonucu veriyordu. Kültür burada
            // bilerek Budist takvimine çekiliyor.
            //
            // Ölçüldü (2026-12-03), 2026-06-03 için kültürsüz ToString:
            //   th-TH 2569-06-03, ar-SA 1447-12-17, fa-IR 1405-03-13.
            // Böyle bir makinede eklenen görev hiçbir güne düşmezdi:
            // sorgu @Gun parametresini GunAnahtari ile (invariant)
            // üretiyor, karşılaştırma hiç eşleşmezdi.
            KulturIle("th-TH", () =>
            {
                yappItem gorev = Gorev("gorev");
                gorev.CreatedDate = new DateTime(2026, 6, 3, 14, 5, 9);
                gorev.DueDate = new DateTime(2026, 6, 3);
                TaskService.AddTask(gorev);

                Assert.AreEqual("2026-06-03",
                    Metin("SELECT DueDate FROM Tasks"),
                    "DueDate Gregoryen ve değişmez biçimde yazılmalı.");
                Assert.AreEqual("2026-06-03 14:05:09",
                    Metin("SELECT CreatedDate FROM Tasks"),
                    "CreatedDate de öyle; özel biçimde \":\" kültürün saat "
                    + "ayırıcısı sayılıyor.");
            });
        }

        // Kültürü geçici olarak değiştirir. [assembly: DoNotParallelize]
        // olduğu için süreç genelinde olması sorun değil, ama her halde
        // geri alınmalı.
        private static void KulturIle(string ad, Action islem)
        {
            CultureInfo eski = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture =
                CultureInfo.GetCultureInfo(ad);
            try { islem(); }
            finally { Thread.CurrentThread.CurrentCulture = eski; }
        }

        [TestMethod]
        public void BosTarihBosMetinOlarakYazilir()
        {
            TaskService.AddTask(Tekrarlayan("spor", "Monday", Pazartesi));

            Assert.AreEqual("", Metin("SELECT DueDate FROM Tasks"));
            Assert.AreEqual("", Metin("SELECT EndDate FROM Tasks"));
        }
    }
}
