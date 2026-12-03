using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Helpers;
using yApp.Models;

namespace yApp.Tests
{
    // Helpers/GorevZamani: görevin hangi güne düştüğü ve kullanıcıya
    // nasıl anlatıldığı.
    //
    // Bu hesaplar MainForm'un özel statik metotlarıydı ve yalnızca
    // arayüz çizdirilerek dolaylı sınanabiliyordu — yani "No date"in
    // doğru dalda çıktığını görmek için bütün pencereyi kurmak
    // gerekiyordu. Kendi dosyasına alındıktan sonra doğrudan
    // sınanabiliyorlar; veritabanına da ihtiyaç yok, bu yüzden
    // TestTemeli'nden türemiyorlar.
    [TestClass]
    public class GorevZamaniTestleri
    {
        private static readonly CultureInfo EnUs =
            CultureInfo.GetCultureInfo("en-US");

        private static yappItem Gorev()
        {
            yappItem gorev = new yappItem();
            gorev.Title = "gorev";
            gorev.Description = "";
            gorev.IsRecurring = false;
            gorev.RecurringPattern = "";
            gorev.CreatedDate = new DateTime(2026, 6, 1);
            return gorev;
        }

        // ── NE ZAMAN ─────────────────────────────────────────────

        [TestMethod]
        public void TarihliGorevTarihiniYaziyor()
        {
            yappItem gorev = Gorev();
            gorev.DueDate = new DateTime(2026, 6, 1);   // pazartesi

            Assert.AreEqual("Mon 01 Jun 2026",
                GorevZamani.NeZaman(gorev, EnUs));
        }

        [TestMethod]
        public void TarihsizGorevNoDateDiyor()
        {
            yappItem gorev = Gorev();
            gorev.DueDate = null;

            // Boş bırakmak yerine açık bir metin: kullanıcı tarihin
            // yüklenmediğini mi, hiç verilmediğini mi anlamalı.
            Assert.AreEqual("No date", GorevZamani.NeZaman(gorev, EnUs));
        }

        [TestMethod]
        public void TekrarlayanGorevGunleriniYaziyor()
        {
            yappItem gorev = Gorev();
            gorev.IsRecurring = true;
            gorev.RecurringPattern = "Monday,Tuesday";

            Assert.AreEqual("Every Mon, Tue",
                GorevZamani.NeZaman(gorev, EnUs));
        }

        [TestMethod]
        public void BitisTarihliTekrarlayanGorevBitisiDeYaziyor()
        {
            yappItem gorev = Gorev();
            gorev.IsRecurring = true;
            gorev.RecurringPattern = "Friday";
            gorev.EndDate = new DateTime(2026, 6, 1);

            Assert.AreEqual("Every Fri until 01 Jun 2026",
                GorevZamani.NeZaman(gorev, EnUs));
        }

        [TestMethod]
        public void DesensizTekrarlayanGorevHaftalikSayiliyor()
        {
            yappItem gorev = Gorev();
            gorev.IsRecurring = true;
            gorev.RecurringPattern = "";

            // Desen boşsa "Every " ile cümle yarım kalırdı.
            Assert.AreEqual("Every week", GorevZamani.NeZaman(gorev, EnUs));
        }

        [TestMethod]
        public void TekrarlayanGorevTarihiVarsaBileGunleriniYaziyor()
        {
            // DueDate dolu olsa da tekrarlayan görevde anlamı yok:
            // kullanıcıya tek bir gün göstermek yanlış olurdu.
            yappItem gorev = Gorev();
            gorev.IsRecurring = true;
            gorev.RecurringPattern = "Sunday";
            gorev.DueDate = new DateTime(2026, 6, 1);

            Assert.AreEqual("Every Sun", GorevZamani.NeZaman(gorev, EnUs));
        }

        // ── KISA GÜNLER ──────────────────────────────────────────

        [TestMethod]
        public void UzunGunAdlariUcHarfeIniyor()
        {
            // Yedi gün seçiliyse tam adlar satıra sığmıyor.
            Assert.AreEqual("Mon, Tue, Wed, Thu, Fri, Sat, Sun",
                GorevZamani.KisaGunler(
                    "Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday"));
        }

        [TestMethod]
        public void UcHarfVeKisasiOlduguGibiKaliyor()
        {
            Assert.AreEqual("Mon, Tu", GorevZamani.KisaGunler("Mon,Tu"));
        }

        [TestMethod]
        public void BoslukluDesenTemizleniyor()
        {
            Assert.AreEqual("Mon, Tue",
                GorevZamani.KisaGunler(" Monday , Tuesday "));
        }

        [TestMethod]
        public void BosDesenBosMetinVeriyor()
        {
            Assert.AreEqual("", GorevZamani.KisaGunler(""));
            Assert.AreEqual("", GorevZamani.KisaGunler(null));
        }

        // ── GÜNÜ ─────────────────────────────────────────────────

        [TestMethod]
        public void TekrarlamayanGorevPlanlandigiGunuVeriyor()
        {
            yappItem gorev = Gorev();
            gorev.DueDate = new DateTime(2026, 6, 3);
            gorev.StartDate = new DateTime(2026, 1, 1);   // yoksayılmalı

            Assert.AreEqual(new DateTime(2026, 6, 3), GorevZamani.Gunu(gorev));
        }

        [TestMethod]
        public void TekrarlayanGorevBasladigiGunuVeriyor()
        {
            yappItem gorev = Gorev();
            gorev.IsRecurring = true;
            gorev.RecurringPattern = "Monday";
            gorev.DueDate = new DateTime(2026, 6, 3);     // yoksayılmalı
            gorev.StartDate = new DateTime(2026, 1, 5);

            Assert.AreEqual(new DateTime(2026, 1, 5), GorevZamani.Gunu(gorev));
        }

        [TestMethod]
        public void HicTarihiOlmayanGorevBugunuVeriyor()
        {
            // Son çare: tarihi olmayan görev arama sonucundan
            // tıklandığında hafta görünümü bir yere gitmek zorunda.
            yappItem gorev = Gorev();
            gorev.DueDate = null;
            gorev.StartDate = null;

            Assert.AreEqual(DateTime.Today, GorevZamani.Gunu(gorev));
        }
    }
}
