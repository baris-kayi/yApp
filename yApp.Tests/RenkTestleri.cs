using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Helpers;

namespace yApp.Tests
{
    // Paletin okunabilirliğini ölçen testler.
    //
    // Neden gerekli: renk değişiklikleri piksel karşılaştırmasıyla
    // korunamaz — oradaki bütün mesele piksellerin değişmesi. Form
    // bölmelerinde bekçi piksel eşitliğiydi; burada bekçi kontrast
    // oranı.
    //
    // Ölçülen şey WCAG 2.1 göreli parlaklık oranı:
    //
    //     (L_acik + 0,05) / (L_koyu + 0,05)
    //
    // Eşikler: normal metin 4,5:1, metin taşımayan bileşen 3:1.
    //
    // Bu testler yazılmadan önce palette ölçülen altı çift eşiğin
    // altındaydı; en kötüsü başlık şeridindeki beyaz yazıydı (2,80:1),
    // yani uygulamadaki HER başlık ve HER birincil düğme yazısı.
    // Hiçbiri gözle fark edilmemişti, çünkü kontrast gözle tahmin
    // edilemiyor — ölçülmesi gerekiyor. Testin işi bu.
    //
    // Kaynak dosya okumuyorlar, çalışan arayüz de açmıyorlar; yalnızca
    // Theme'in değerlerini okuyorlar. Bu yüzden STA'ya ve veritabanına
    // ihtiyaçları yok.
    [TestClass]
    public class RenkTestleri
    {
        // ── WCAG 2.1 GÖRELİ PARLAKLIK ────────────────────────────

        private static double Kanal(int deger)
        {
            double o = deger / 255.0;
            return o <= 0.03928
                ? o / 12.92
                : Math.Pow((o + 0.055) / 1.055, 2.4);
        }

        private static double Parlaklik(Color renk)
        {
            return 0.2126 * Kanal(renk.R)
                 + 0.7152 * Kanal(renk.G)
                 + 0.0722 * Kanal(renk.B);
        }

        internal static double Oran(Color a, Color b)
        {
            double pa = Parlaklik(a), pb = Parlaklik(b);
            double acik = Math.Max(pa, pb), koyu = Math.Min(pa, pb);
            return (acik + 0.05) / (koyu + 0.05);
        }

        private sealed class Cift
        {
            public readonly string Ad;
            public readonly Color On;
            public readonly Color Arka;
            public readonly double Esik;

            public Cift(string ad, Color on, Color arka, double esik)
            {
                Ad = ad; On = on; Arka = arka; Esik = esik;
            }
        }

        // Birden çok çift kalırsa hepsini birden bildir: tek tek
        // düzeltip tekrar koşturmak yerine tabloyu bir kerede görmek
        // paleti ayarlarken çok daha hızlı.
        private static void Gecsin(string baslik, List<Cift> ciftler)
        {
            List<string> kalanlar = new List<string>();

            foreach (Cift c in ciftler)
            {
                double o = Oran(c.On, c.Arka);
                if (o < c.Esik)
                {
                    kalanlar.Add(string.Format(
                        "{0}: {1:0.00}:1 (en az {2:0.0}:1)", c.Ad, o, c.Esik));
                }
            }

            Assert.AreEqual(0, kalanlar.Count,
                baslik + " — eşiğin altında kalan "
                + kalanlar.Count + " çift: "
                + string.Join(" | ", kalanlar.ToArray()));
        }

        // ── 1) METİN ─────────────────────────────────────────────

        // Normal punto metin için WCAG AA eşiği 4,5:1.
        [TestMethod]
        public void MetinCiftleriOkunabilirlikEsiginiGeciyor()
        {
            Color beyaz = Color.White;

            Gecsin("metin", new List<Cift>
            {
                new Cift("gövde / zemin",        Theme.Text,     Theme.Canvas,     4.5),
                new Cift("gövde / yüzey",        Theme.Text,     Theme.Surface,    4.5),
                new Cift("gövde / girinti",      Theme.Text,     Theme.Sunken,     4.5),
                new Cift("ikincil / zemin",      Theme.SubText,  Theme.Canvas,     4.5),
                new Cift("ikincil / yüzey",      Theme.SubText,  Theme.Surface,    4.5),
                new Cift("arduvaz / yüzey",      Theme.Accent,   Theme.Surface,    4.5),

                // Başlık şeridi: eskiden 2,80:1 idi.
                new Cift("başlık yazısı",        beyaz,          Theme.HeaderBar,  4.5),

                // Birincil düğme: eskiden 2,80:1 idi.
                new Cift("birincil düğme",       beyaz,          Theme.ButonBirincil, 4.5),
                new Cift("marka mürekkep",       Theme.Header,   Theme.Surface,    4.5),
                new Cift("marka / zemin",        Theme.Header,   Theme.Canvas,     4.5),

                new Cift("sessiz düğme yazısı",  Theme.ButonSessizYazi,
                                                 Theme.ButonSessiz,               4.5),

                // Gün başlığı: eskiden 3,94:1 idi.
                new Cift("gün başlığı",          Theme.DayHeaderText,
                                                 Theme.DayHeader,                 4.5),
                new Cift("bugün rozeti",         beyaz,          Theme.TodayBadge, 4.5),
                new Cift("bugün kolonu",         Theme.Text,     Theme.TodayColumn, 4.5),
                new Cift("bitmiş görev yazısı",  Theme.TaskSubText,
                                                 Theme.DoneCard,                  4.5),

                new Cift("aylık mürekkep",       Theme.MonthlyInk,
                                                 Theme.MonthlyCard,               4.5),
                new Cift("aylık ikincil",        Theme.MonthlySubText,
                                                 Theme.MonthlyCard,               4.5),
                new Cift("ay günü sayısı",       Theme.MonthlyInk,
                                                 Theme.MonthlyDay,                4.5),
                new Cift("bugün (aylık)",        beyaz,          Theme.MonthlyToday, 4.5),

                new Cift("hedef mürekkebi",      Theme.NoteInk,  Theme.NotePaper,  4.5),
                new Cift("hedef ikincil",        Theme.NoteSubInk, Theme.NotePaper, 4.5),

                new Cift("tehlike düğmesi",      beyaz,          Theme.Danger,     4.5),
            });
        }

        // ── 2) METİN TAŞIMAYAN BİLEŞENLER ────────────────────────

        // WCAG 1.4.11: bilgi taşıyan ama metin olmayan öğeler için 3:1.
        // Bitmiş hedefin soluk mürekkebi de buraya giriyor — üstü
        // çizili olduğu için tek başına anlam taşımıyor, ama tamamen
        // okunmaz olmamalı.
        [TestMethod]
        public void SimgeVeBilesenleriUcEsiginiGeciyor()
        {
            Gecsin("bileşen", new List<Cift>
            {
                // Eskiden 2,01:1 idi.
                new Cift("yıldız simgesi",   Theme.Star,       Theme.Canvas,  3.0),

                // Eskiden 1,79:1 idi.
                new Cift("bitmiş şerit",     Theme.DoneAccent, Theme.Surface, 3.0),

                // Eskiden 2,33:1 idi.
                new Cift("bitmiş hedef",     Theme.NoteDone,   Theme.NotePaper, 3.0),

                new Cift("görev şeridi",     Theme.TaskAccent, Theme.Surface, 3.0),
                new Cift("tehlike / zemin",  Theme.Danger,     Theme.Canvas,  3.0),
            });
        }

        // ── 3) YÜZEY MERDİVENİ ───────────────────────────────────

        // Eski palette merdiven TERSTİ: kart (223,227,232) zeminden
        // (245,246,248) daha koyuydu, yani kartlar yüzeyden kalkmış
        // gibi değil zemine açılmış delik gibi okunuyordu. Yön bir
        // daha ters dönmesin.
        [TestMethod]
        public void YuzeyMerdiveniDogruYonde()
        {
            double zemin   = Parlaklik(Theme.Canvas);
            double yuzey   = Parlaklik(Theme.Surface);
            double girinti = Parlaklik(Theme.Sunken);

            Assert.IsTrue(yuzey > zemin,
                "Surface, Canvas'tan açık olmalı: yüzey " + yuzey.ToString("0.000")
                + ", zemin " + zemin.ToString("0.000")
                + ". Kart zeminden koyu olursa delik gibi okunur.");

            Assert.IsTrue(girinti > zemin && girinti < yuzey,
                "Sunken, Canvas ile Surface arasında olmalı: girinti "
                + girinti.ToString("0.000") + ", zemin " + zemin.ToString("0.000")
                + ", yüzey " + yuzey.ToString("0.000") + ".");

            // Kenarlık zeminden ve yüzeyden ayırt edilebilmeli; yapıyı
            // büyük ölçüde o taşıyor.
            Assert.IsTrue(Oran(Theme.Border, Theme.Surface) >= 1.15,
                "Kenarlık yüzeyden ayırt edilemiyor: "
                + Oran(Theme.Border, Theme.Surface).ToString("0.000") + ":1");
        }

        // ── 4) ÖLÜ RENK KALMASIN ─────────────────────────────────

        // Palet büyüdükçe hiçbir yerde kullanılmayan adlar birikiyor ve
        // sonradan okuyan onların da bir anlamı var sanıyor. Theme'in
        // kendi içinde birbirinden türeyen adlar (MonthlyCard = Surface
        // gibi) sayılmıyor: onların işi çağrı yerine niyet bildirmek.
        [TestMethod]
        public void PalettekiHerRenkBirYerdeKullaniliyor()
        {
            string kok = Path.Combine(DepoKoku(), "yApp");
            string temaYolu = Path.Combine(kok, "Helpers", "Theme.cs");

            string butunKaynak = "";
            foreach (string yol in Directory.GetFiles(kok, "*.cs",
                         SearchOption.AllDirectories))
            {
                if (yol.Equals(temaYolu, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (yol.Contains(@"\obj\") || yol.Contains(@"\bin\"))
                    continue;

                butunKaynak += File.ReadAllText(yol);
            }

            // Theme'in kendi içinde bir adın başka bir ada atanması da
            // kullanım sayılır: MonthlyCard = Surface yazınca Surface
            // ölü değildir.
            string temaGovdesi = File.ReadAllText(temaYolu);

            List<string> olu = new List<string>();

            foreach (FieldInfo alan in typeof(Theme).GetFields(
                         BindingFlags.Public | BindingFlags.Static))
            {
                if (alan.FieldType != typeof(Color)) continue;

                if (butunKaynak.Contains("Theme." + alan.Name)) continue;

                // Theme içinde "= AdiBuradaki;" biçiminde türetilmiş mi?
                if (temaGovdesi.Contains("= " + alan.Name + ";")) continue;

                olu.Add(alan.Name);
            }

            Assert.AreEqual(0, olu.Count,
                "Theme'de hiçbir yerde kullanılmayan " + olu.Count
                + " renk var: " + string.Join(", ", olu.ToArray())
                + ". Ya kullanın ya silin.");
        }

        // Testler bin klasöründen koşuyor; depo kökü yukarı doğru
        // yApp.sln aranarak bulunuyor.
        private static string DepoKoku()
        {
            DirectoryInfo klasor = new DirectoryInfo(
                Path.GetDirectoryName(
                    Assembly.GetExecutingAssembly().Location));

            while (klasor != null)
            {
                if (File.Exists(Path.Combine(klasor.FullName, "yApp.sln")))
                    return klasor.FullName;

                klasor = klasor.Parent;
            }

            Assert.Inconclusive("yApp.sln bulunamadı; tarama atlandı.");
            return null;
        }
    }
}
