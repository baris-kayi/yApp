using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Helpers;

namespace yApp.Tests
{
    // Olcek: mantıksal pikselden aygıt pikseline çeviri.
    //
    // Bu sınıfın en önemli özelliği katsayının dışarıdan verilebilmesi:
    // ekran ayarına dokunmadan %125/%150/%175 davranışı sınanabiliyor.
    // Kullanıcının ekranı %100 olduğu için başka yolu yok.
    //
    // Katsayı paylaşılan statik. Testler [assembly: DoNotParallelize] ile
    // sırayla koşuyor, ama sızarsa diğer bütün yerleşim testleri bozulur —
    // o yüzden her testten sonra sıfırlanıyor.
    [TestClass]
    public class OlcekTestleri
    {
        [TestCleanup]
        public void Sifirla()
        {
            Olcek.KatsayiSifirla();
        }

        // ── KATSAYI 1,0: HİÇBİR ŞEY DEĞİŞMEMELİ ──────────────────

        // Süreç DPI farkındalığı bildirmediği sürece Windows 96 DPI
        // bildiriyor, yani katsayı 1,0. Bu testin geçmesi, altyapının
        // bugünkü görünümü değiştirmediğinin garantisi.
        [TestMethod]
        public void KatsayiBirdeCeviriKimlikOluyor()
        {
            Olcek.KatsayiAyarla(1.0);

            foreach (int deger in new[] { 0, 1, 2, 4, 8, 14, 20, 24, 80,
                                          137, 250, 440, 520, 750, 1300 })
                Assert.AreEqual(deger, Olcek.P(deger),
                    deger + " katsayı 1,0'da değişmemeli.");

            Assert.AreEqual(new Size(1300, 750),
                Olcek.P(new Size(1300, 750)));
            Assert.AreEqual(new Point(14, 8), Olcek.P(new Point(14, 8)));
        }

        // Gerçek ortamda da katsayı 1,0 olmalı: süreç DPI-farkındasız.
        // Bu bozulursa (örneğin app.manifest'e dpiAware eklenirse) 335
        // koordinat çevrilmeden önce yerleşim bozulur.
        [TestMethod]
        public void OlculenKatsayiSuAnBir()
        {
            Assert.AreEqual(1.0, Olcek.Katsayi, 0.001,
                "Süreç DPI-farkındasız olduğu sürece katsayı 1,0 olmalı. "
                + "Değiştiyse 335 koordinat çağrı yeri çevrilmeden "
                + "yerleşim bozulur.");
        }

        // ── ÖLÇEKLİ ÇEVİRİ ───────────────────────────────────────

        [TestMethod]
        public void KatsayiBirBucuktaDegerlerBuyuyor()
        {
            Olcek.KatsayiAyarla(1.5);

            Assert.AreEqual(0, Olcek.P(0), "Sıfır sıfır kalmalı.");
            Assert.AreEqual(150, Olcek.P(100));
            Assert.AreEqual(30, Olcek.P(20));
            Assert.AreEqual(1125, Olcek.P(750));

            // 137 * 1,5 = 205,5 -> yarım değer yukarı yuvarlanıyor.
            Assert.AreEqual(206, Olcek.P(137),
                "Yarım değer sıfırdan uzağa yuvarlanmalı.");
        }

        [TestMethod]
        public void KatsayiBirCeyrektePayYuvarlaniyor()
        {
            Olcek.KatsayiAyarla(1.25);

            Assert.AreEqual(125, Olcek.P(100));
            Assert.AreEqual(25, Olcek.P(20));

            // 137 * 1,25 = 171,25 -> aşağı
            Assert.AreEqual(171, Olcek.P(137));
            // 14 * 1,25 = 17,5 -> yukarı
            Assert.AreEqual(18, Olcek.P(14));
        }

        // Size/Point aşırı yüklemeleri tek değerli P ile aynı sonucu
        // vermeli; ayrışırsa kutular ve konumlar birbirinden kayar.
        [TestMethod]
        public void SizeVePointTekDegerliCeviriyleTutarli()
        {
            Olcek.KatsayiAyarla(1.5);

            Size kutu = Olcek.P(new Size(137, 20));
            Assert.AreEqual(Olcek.P(137), kutu.Width);
            Assert.AreEqual(Olcek.P(20), kutu.Height);

            Point nokta = Olcek.P(new Point(14, 8));
            Assert.AreEqual(Olcek.P(14), nokta.X);
            Assert.AreEqual(Olcek.P(8), nokta.Y);
        }

        // Negatif ofsetler var (örneğin kart içi düzeltmeler); yön
        // korunarak ölçeklenmeli.
        [TestMethod]
        public void NegatifDegerYonunuKoruyor()
        {
            Olcek.KatsayiAyarla(1.5);

            Assert.AreEqual(-30, Olcek.P(-20));
            Assert.AreEqual(-6, Olcek.P(-4));
        }

        [TestMethod]
        public void GecersizKatsayiReddediliyor()
        {
            foreach (double kotu in new[] { 0.0, -1.0 })
            {
                try
                {
                    Olcek.KatsayiAyarla(kotu);
                    Assert.Fail("Katsayı " + kotu + " kabul edilmemeliydi.");
                }
                catch (ArgumentOutOfRangeException)
                {
                    // beklenen
                }
            }
        }

        // ── FORMOLCUSU SÖZLEŞMESİ ────────────────────────────────

        // FormOlcusu'na verilen ölçü mantıksal piksel; iç alana
        // ölçeklenmiş hali yazılmalı.
        //
        // Bu sınıf sekiz pencerenin tamamının geçtiği yer ve iki hafta
        // önce buradaki bir Size/ClientSize karışıklığı sekiz formda 18
        // kontrolü kestirmişti; sözleşmesi teste bağlı kalmalı.
        [STATestMethod]
        public void FormOlcusuIstenenOlcuyuOlcekliyor()
        {
            Olcek.KatsayiAyarla(1.5);

            using (Form form = new Form())
            {
                // 400x300 @1,5 = 600x450; bu ekranın çalışma alanına
                // (1440x852) sığıyor, yani kırpma dalına girmemeli.
                FormOlcusu.Uygula(form, 400, 300);

                Assert.AreEqual(new Size(600, 450), form.ClientSize,
                    "İç alan ölçeklenmiş değer olmalı.");
                Assert.AreEqual(FormBorderStyle.FixedDialog,
                    form.FormBorderStyle);
                Assert.IsFalse(form.AutoScroll);
            }
        }

        // Ölçek büyüyünce istenen boyut ekrana sığmayabilir. O zaman
        // eski koruma devreye girmeli: kırp, boyutlandırılabilir yap,
        // kaydırmayı aç. Kırpılmak doğru davranış.
        [STATestMethod]
        public void OlcekBuyudugundeSigmayanPencereKirpiliyor()
        {
            Olcek.KatsayiAyarla(1.5);

            Rectangle alan = Screen.FromPoint(Cursor.Position).WorkingArea;

            using (Form form = new Form())
            {
                // MainForm'un ölçüsü: 1300x750 @1,5 = 1950x1125.
                FormOlcusu.Uygula(form, 1300, 750);

                // Kurgunun geçerliliği: bu gerçekten sığmıyor olmalı,
                // yoksa test kırpma dalını hiç denemez.
                Assert.IsTrue(1950 > alan.Width || 1125 > alan.Height,
                    "Kurgu geçersiz: 1950x1125 bu ekrana sığıyor, "
                    + "kırpma dalı denenmedi.");

                Assert.IsTrue(form.Width <= alan.Width
                    && form.Height <= alan.Height,
                    "Pencere çalışma alanına kırpılmalı: " + form.Size);
                Assert.AreEqual(FormBorderStyle.Sizable,
                    form.FormBorderStyle);
                Assert.IsTrue(form.AutoScroll,
                    "Kırpılan içerik kaydırmayla erişilebilir olmalı.");
            }
        }
    }
}
