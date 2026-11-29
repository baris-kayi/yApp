using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Models;
using yApp.Services;

namespace yApp.Tests
{
    [TestClass]
    public class AramaTestleri : TestTemeli
    {
        private static readonly DateTime Pazartesi = new DateTime(2026, 6, 1);

        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        private static void Ekle(string baslik, string aciklama = "",
            DateTime? gun = null)
        {
            yappItem gorev = new yappItem();
            gorev.Title = baslik;
            gorev.Description = aciklama;
            gorev.IsRecurring = false;
            gorev.RecurringPattern = "";
            gorev.CreatedDate = DateTime.Now;
            gorev.DueDate = gun ?? Pazartesi;
            TaskService.AddTask(gorev);
        }

        private static void TekrarEkle(string baslik, string desen)
        {
            yappItem gorev = new yappItem();
            gorev.Title = baslik;
            gorev.Description = "";
            gorev.IsRecurring = true;
            gorev.RecurringPattern = desen;
            gorev.CreatedDate = DateTime.Now;
            gorev.DueDate = null;
            gorev.StartDate = Pazartesi;
            TaskService.AddTask(gorev);
        }

        private static List<string> Basliklar(List<yappItem> gorevler)
        {
            List<string> adlar = new List<string>();
            foreach (yappItem gorev in gorevler) adlar.Add(gorev.Title);
            return adlar;
        }

        [TestMethod]
        public void BoslukAramasiBosDoner()
        {
            Ekle("kitap okuma");

            Assert.AreEqual(0, TaskService.SearchTasks("").Count);
            Assert.AreEqual(0, TaskService.SearchTasks("   ").Count);
            Assert.AreEqual(0, TaskService.SearchTasks(null).Count);
        }

        [TestMethod]
        public void BaslikParcasiEslesir()
        {
            Ekle("kitap okuma");
            Ekle("spor");

            List<yappItem> sonuc = TaskService.SearchTasks("kitap");

            Assert.AreEqual(1, sonuc.Count);
            Assert.AreEqual("kitap okuma", sonuc[0].Title);
        }

        [TestMethod]
        public void AciklamaDaAranir()
        {
            Ekle("gorev", "ferrarinin sahibi");

            Assert.AreEqual(1, TaskService.SearchTasks("ferrari").Count);
        }

        [TestMethod]
        public void BuyukKucukHarfAyrimiYok()
        {
            Ekle("Kitap Okuma");

            Assert.AreEqual(1, TaskService.SearchTasks("kitap").Count);
            Assert.AreEqual(1, TaskService.SearchTasks("KİTAP").Count,
                "Türkçe'de \"kitap\"ın büyük hali \"KİTAP\"tır.");
            Assert.AreEqual(1, TaskService.SearchTasks("KITAP").Count,
                "Noktasız I ile yazan da bulabilmeli.");
            Assert.AreEqual(1, TaskService.SearchTasks("OKUMA").Count);
        }

        // SQLite'ın LIKE'ı yalnızca ASCII harflerde büyük/küçük ayrımını yok
        // sayar; eşleştirme bu yüzden C# tarafında yapılıyor.
        [TestMethod]
        public void TurkceHarflerdeDeBuyukKucukAyrimiYok()
        {
            Ekle("Şubat planı");

            Assert.AreEqual(1, TaskService.SearchTasks("şubat").Count,
                "Ş/ş eşleşmeli.");
            Assert.AreEqual(1, TaskService.SearchTasks("ŞUBAT").Count);
            Assert.AreEqual(1, TaskService.SearchTasks("planı").Count);
        }

        // Aşağıdaki dördü 2026-11-29'da kırıktı. Eşleştirme
        // StringComparison.CurrentCultureIgnoreCase kullanıyordu; harman
        // tablosu İ↔i ve I↔ı çiftlerini eşlemiyor. Dahası sonuç makinenin
        // bölge ayarına bağlıydı: en-US'te "ışık", tr-TR'de "KITAP"
        // bulunamıyordu. Düzeltme Helpers/Metin'de.
        [TestMethod]
        public void NoktaliIBuyukKucukEslesir()
        {
            Ekle("iş toplantısı");

            Assert.AreEqual(1, TaskService.SearchTasks("iş").Count);
            Assert.AreEqual(1, TaskService.SearchTasks("İş").Count, "İ ↔ i");
            Assert.AreEqual(1, TaskService.SearchTasks("İŞ").Count, "İŞ ↔ iş");
        }

        [TestMethod]
        public void NoktasizIBuyukKucukEslesir()
        {
            Ekle("Işık almak");

            Assert.AreEqual(1, TaskService.SearchTasks("Işık").Count);
            Assert.AreEqual(1, TaskService.SearchTasks("ışık").Count, "I ↔ ı");
            Assert.AreEqual(1, TaskService.SearchTasks("IŞIK").Count);
        }

        [TestMethod]
        public void TurkceKelimeTamamenBuyukAranabilir()
        {
            Ekle("Çalışma planı");

            Assert.AreEqual(1, TaskService.SearchTasks("çalışma").Count);
            Assert.AreEqual(1, TaskService.SearchTasks("ÇALIŞMA").Count,
                "Büyük hali noktasız I içeriyor: ÇALIŞMA.");
        }

        // Eşleştirme Ordinal yapıldığı için sonuç her kurulumda aynı
        // olmalı. Önceden böyle değildi ve bozulan küme kültüre göre
        // değişiyordu.
        [TestMethod]
        public void SonucBolgeAyarindanBagimsiz()
        {
            Ekle("iş toplantısı");
            Ekle("Kitap okuma");

            CultureInfo onceki = Thread.CurrentThread.CurrentCulture;
            try
            {
                foreach (string kultur in new[] { "tr-TR", "en-US", "" })
                {
                    Thread.CurrentThread.CurrentCulture =
                        CultureInfo.GetCultureInfo(kultur);

                    Assert.AreEqual(1, TaskService.SearchTasks("İŞ").Count,
                        "'" + kultur + "' kültüründe İŞ bulunamadı.");
                    Assert.AreEqual(1, TaskService.SearchTasks("KITAP").Count,
                        "'" + kultur + "' kültüründe KITAP bulunamadı.");
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = onceki;
            }
        }

        // Katlama i ailesinin dördünü tek harfe indiriyor, yani arama
        // dilbilgisi açısından gevşek. Bilerek böyle: aradığını hiç
        // bulamamaktansa bir fazla sonuç görmek yeğ. Gerekçe
        // Helpers/Metin'de.
        [TestMethod]
        public void IAilesininKatlanmasiAramayiGevsetir()
        {
            Ekle("isim listesi");

            Assert.AreEqual(1, TaskService.SearchTasks("ısım").Count,
                "i ailesi tek harfe katlanıyor; bu kasıtlı.");
        }

        // LIKE kullanılsaydı bu terim her şeyi getirirdi.
        [TestMethod]
        public void JokerKarakterlerHarfiHarfineAranir()
        {
            Ekle("yuzde 50% indirim");
            Ekle("baska gorev");

            List<yappItem> yuzde = TaskService.SearchTasks("50%");
            Assert.AreEqual(1, yuzde.Count, "% joker gibi davranmamalı.");
            Assert.AreEqual("yuzde 50% indirim", yuzde[0].Title);

            Assert.AreEqual(1, TaskService.SearchTasks("%").Count,
                "Tek başına % yalnızca gerçekten % içeren kaydı getirmeli.");
            Assert.AreEqual(0, TaskService.SearchTasks("_").Count,
                "_ joker gibi davranmamalı.");
        }

        [TestMethod]
        public void EslesmeyenTerimBosDoner()
        {
            Ekle("kitap okuma");

            Assert.AreEqual(0, TaskService.SearchTasks("bulunmayan").Count);
        }

        [TestMethod]
        public void TekrarlayanGorevlerDeBulunur()
        {
            TekrarEkle("spor salonu", "Monday,Friday");

            List<yappItem> sonuc = TaskService.SearchTasks("spor");

            Assert.AreEqual(1, sonuc.Count);
            Assert.IsTrue(sonuc[0].IsRecurring);
            Assert.AreEqual("Monday,Friday", sonuc[0].RecurringPattern);
            Assert.AreEqual(Pazartesi, sonuc[0].StartDate);
        }

        // Arama bir güne bağlı değil; haftalık görünümdeki gün kartı için
        // anlamlı olan IsCompleted burada doldurulmuyor.
        [TestMethod]
        public void SonuclardaTamamlanmaBilgisiTasinmaz()
        {
            Ekle("gorev");
            int id = Sayi("SELECT Id FROM Tasks");
            TaskService.CompleteTask(id, Pazartesi);

            Assert.IsFalse(TaskService.SearchTasks("gorev")[0].IsCompleted);
        }

        [TestMethod]
        public void TekrarlamayanlarOnceGelir()
        {
            TekrarEkle("arama tekrar", "Monday");
            Ekle("arama tekil", "", Pazartesi);

            List<string> adlar = Basliklar(TaskService.SearchTasks("arama"));

            Assert.AreEqual(2, adlar.Count);
            Assert.AreEqual("arama tekil", adlar[0],
                "Tekrarlamayanlar listenin başında olmalı.");
        }

        [TestMethod]
        public void TekrarlamayanlarYeniTarihtenEskiye()
        {
            Ekle("arama eski", "", new DateTime(2026, 6, 1));
            Ekle("arama yeni", "", new DateTime(2026, 6, 20));

            List<string> adlar = Basliklar(TaskService.SearchTasks("arama"));

            Assert.AreEqual("arama yeni", adlar[0]);
            Assert.AreEqual("arama eski", adlar[1]);
        }

        [TestMethod]
        public void TumAlanlarDoluDoner()
        {
            Ekle("gorev", "aciklama", new DateTime(2026, 6, 10));

            yappItem sonuc = TaskService.SearchTasks("gorev")[0];

            Assert.AreEqual("gorev", sonuc.Title);
            Assert.AreEqual("aciklama", sonuc.Description);
            Assert.AreEqual(new DateTime(2026, 6, 10), sonuc.DueDate);
            Assert.IsTrue(sonuc.Id > 0);
        }
    }
}
