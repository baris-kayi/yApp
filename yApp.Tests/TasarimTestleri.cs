using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace yApp.Tests
{
    // Tasarım tek kaynaktan: renkler Helpers/Theme, yazı tipleri
    // Helpers/Yazi. İki seans boyunca 55 ham Color.FromArgb ve ~140 ham
    // new Font çağrısı bu iki dosyaya toplandı; bu testler o kazanımın
    // sessizce geri kaymasını engelliyor.
    //
    // Kaynak dosyalarını okuyorlar, çalışan arayüzü değil — bu yüzden
    // STA'ya ve veritabanına ihtiyaçları yok, TestTemeli'nden de
    // türemiyorlar.
    [TestClass]
    public class TasarimTestleri
    {
        // ── KAYNAK DOSYALARINI BUL ───────────────────────────────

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

            Assert.Inconclusive("yApp.sln bulunamadı; kaynak taraması atlandı.");
            return null;
        }

        private static List<string> KaynakDosyalari()
        {
            string kok = Path.Combine(DepoKoku(), "yApp");
            List<string> dosyalar = new List<string>();

            foreach (string yol in Directory.GetFiles(kok, "*.cs",
                         SearchOption.AllDirectories))
            {
                // Üretilmiş dosyalar ve derleme çıktısı sayılmaz.
                if (yol.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (yol.Contains(@"\obj\") || yol.Contains(@"\bin\"))
                    continue;

                dosyalar.Add(yol);
            }

            Assert.IsTrue(dosyalar.Count > 10,
                "Kaynak dosyaları bulunamadı: " + dosyalar.Count);
            return dosyalar;
        }

        private static List<string> Gecenler(string desen,
            params string[] muaflar)
        {
            Regex kalip = new Regex(desen);
            List<string> bulunanlar = new List<string>();

            foreach (string yol in KaynakDosyalari())
            {
                string ad = Path.GetFileName(yol);

                bool muaf = false;
                foreach (string m in muaflar)
                    if (string.Equals(ad, m, StringComparison.OrdinalIgnoreCase))
                        muaf = true;
                if (muaf) continue;

                string[] satirlar = File.ReadAllLines(yol);
                for (int i = 0; i < satirlar.Length; i++)
                {
                    if (kalip.IsMatch(satirlar[i]))
                        bulunanlar.Add(ad + ":" + (i + 1) + "  "
                            + satirlar[i].Trim());
                }
            }

            return bulunanlar;
        }

        // ── RENKLER ──────────────────────────────────────────────

        // Ham Color.FromArgb yalnızca Theme'de olur. Tek istisna
        // MonthlyTaskForm: oradaki palet kullanıcının aylık plan için
        // seçtiği renkler, yani arayüz rengi değil veri.
        [TestMethod]
        public void HamRenkYalnizcaThemeDe()
        {
            List<string> bulunanlar = Gecenler(@"Color\.FromArgb\(",
                "Theme.cs", "MonthlyTaskForm.cs");

            Assert.AreEqual(0, bulunanlar.Count,
                "Renk Theme'den gelmeli:\n"
                + string.Join("\n", bulunanlar.ToArray()));
        }

        // ── YAZI TİPLERİ ─────────────────────────────────────────

        // Ham new Font yalnızca Yazi'de olur. Tek istisna CalendarPanel:
        // gün hücrelerinin kalın varyantını kendi ölçüsünden türetip
        // önbellekliyor (her çizimde yeni font yaratmasın diye).
        [TestMethod]
        public void HamFontYalnizcaYaziDa()
        {
            List<string> bulunanlar = Gecenler(@"new Font\(",
                "Yazi.cs", "CalendarPanel.cs");

            Assert.AreEqual(0, bulunanlar.Count,
                "Yazı tipi Yazi'den gelmeli:\n"
                + string.Join("\n", bulunanlar.ToArray()));
        }

        // Altı aile ikiye indirildi: Segoe UI arayüzün tamamı, Georgia
        // yalnızca gösterim (tarih, isim, sayı). Trebuchet MS, Calibri,
        // Segoe Script ve Palatino Linotype kalktı.
        [TestMethod]
        public void YaziIkiAileyeSinirli()
        {
            Type yazi = typeof(yApp.Helpers.Theme).Assembly
                .GetType("yApp.Helpers.Yazi");
            Assert.IsNotNull(yazi, "Helpers/Yazi bulunamadı.");

            FieldInfo[] alanlar = yazi.GetFields(
                BindingFlags.Public | BindingFlags.Static);

            List<string> aileler = new List<string>();
            int fontSayisi = 0;

            foreach (FieldInfo alan in alanlar)
            {
                Font font = alan.GetValue(null) as Font;
                if (font == null) continue;

                fontSayisi++;
                string aile = font.FontFamily.Name;
                if (!aileler.Contains(aile)) aileler.Add(aile);
            }

            Assert.IsTrue(fontSayisi >= 20,
                "Yazi'de en az 20 rol bekleniyordu, " + fontSayisi + " var.");

            aileler.Sort();
            Assert.AreEqual("Georgia, Segoe UI", string.Join(", ", aileler.ToArray()),
                "Yalnızca Segoe UI ve Georgia kullanılmalı.");
        }

        // Punto ölçeği: 8-28 arası, yarım punto yok. Ölçek dışına çıkan
        // bir değer tipografiyi yeniden dağıtmanın ilk adımı olur.
        [TestMethod]
        public void YaziPuntolariOlcekte()
        {
            Type yazi = typeof(yApp.Helpers.Theme).Assembly
                .GetType("yApp.Helpers.Yazi");

            List<string> aykirilar = new List<string>();

            foreach (FieldInfo alan in yazi.GetFields(
                         BindingFlags.Public | BindingFlags.Static))
            {
                Font font = alan.GetValue(null) as Font;
                if (font == null) continue;

                if (font.Size < 8 || font.Size > 28
                    || font.Size != (float)Math.Floor(font.Size))
                {
                    aykirilar.Add(alan.Name + " = " + font.Size + "pt");
                }
            }

            Assert.AreEqual(0, aykirilar.Count,
                "Ölçek dışı punto:\n" + string.Join("\n", aykirilar.ToArray()));
        }
    }
}
