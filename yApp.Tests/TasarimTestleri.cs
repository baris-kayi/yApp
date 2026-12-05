using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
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

        // ── KÜLTÜR ───────────────────────────────────────────────

        // Gösterim kültürü tek yerde: Helpers/Kultur. Yedi yerde ayrı
        // ayrı new CultureInfo("en-US") kuruluyordu.
        //
        // CultureInfo.InvariantCulture bu taramaya girmiyor; o bilerek
        // ayrı bir karar (veritabanına yazılan tarihler gösterimden
        // bağımsız kalmalı).
        [TestMethod]
        public void HamKulturYalnizcaKulturDe()
        {
            List<string> bulunanlar = Gecenler(
                @"new ([\w.]+\.)?CultureInfo\(", "Kultur.cs");

            Assert.AreEqual(0, bulunanlar.Count,
                "Kültür Kultur.Arayuz'dan gelmeli:\n"
                + string.Join("\n", bulunanlar.ToArray()));
        }

        // Veritabanına yazılan tarih KÜLTÜRSÜZ biçimlenmemeli. Üstteki
        // kararın (yazılan tarihler gösterimden bağımsız kalmalı) kod
        // tarafındaki bekçisi.
        //
        // Ölçüldü (2026-12-03): özel biçim dizgisinde ":" kültürün SAAT
        // AYIRICISI sayılıyor ve kültürün varsayılan takvimi Gregoryen
        // değilse yıl bambaşka çıkıyor. 2026-06-03 14:05:09 için
        // kültürsüz ToString:
        //   tr-TR / en-US / de-DE : 2026-06-03 14:05:09
        //   th-TH (Budist)        : 2569-06-03 14:05:09
        //   ar-SA (Ümmülkura)     : 1447-12-17 14:05:09
        //   fa-IR (Fars)          : 1405-03-13 14:05:09
        //
        // TaskService.AddTasks tam bunu yapıyordu: DueDate ve CreatedDate
        // kültürsüz yazılıyor, StartDate/EndDate ise GunMetni ile
        // invariant yazılıyordu — aynı satırda iki farklı takvim.
        //
        // Yalnızca Services ve Database taranıyor: arayüzdeki ToString
        // gösterim işi ve kültürü Kultur.Arayuz belirliyor.
        [TestMethod]
        public void VeritabaniTarihleriKultursuzBicimlenmiyor()
        {
            List<string> bulunanlar = new List<string>();

            foreach (string yol in KaynakDosyalari())
            {
                if (yol.IndexOf(@"\Services\", StringComparison.OrdinalIgnoreCase) < 0
                        && yol.IndexOf(@"\Database\", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                string ad = Path.GetFileName(yol);
                string[] satirlar = File.ReadAllLines(yol);

                for (int i = 0; i < satirlar.Length; i++)
                {
                    // Biçim dizgisi olmayan ToString() zararsız
                    // (reader["Title"].ToString() gibi).
                    if (!Regex.IsMatch(satirlar[i], @"\.ToString\(\"""))
                        continue;

                    // Kültür argümanı bir sonraki satıra sarkmış olabilir.
                    string kapsam = satirlar[i];
                    if (i + 1 < satirlar.Length) kapsam += satirlar[i + 1];

                    if (kapsam.IndexOf("Culture", StringComparison.Ordinal) < 0)
                        bulunanlar.Add(ad + ":" + (i + 1) + "  "
                            + satirlar[i].Trim());
                }
            }

            Assert.AreEqual(0, bulunanlar.Count,
                "Veritabanına yazılan tarih CultureInfo.InvariantCulture "
                + "ile biçimlenmeli:\n"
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

        // Altı aile önce ikiye indi (Segoe UI + Georgia), sonra teke.
        // Georgia tarih, isim, sayı, başlık ve selamlamada — altı ayrı
        // rolde — Segoe ile benzer puntolarda kullanılıyordu; iki aile
        // hiyerarşi kurmak yerine birbiriyle çekişiyordu. Trebuchet MS,
        // Calibri, Segoe Script ve Palatino Linotype çoktan kalkmıştı.
        //
        // "Segoe UI Semibold" ayrı bir aile adı ama aynı ailenin ara
        // ağırlığı: Regular ile Bold arasındaki basamak eksikti ve her
        // vurgu Bold'a sıçrıyordu.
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
            Assert.AreEqual("Segoe UI, Segoe UI Semibold",
                string.Join(", ", aileler.ToArray()),
                "Yalnızca Segoe UI ailesi kullanılmalı.");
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

        // ── GDI+ NESNELERİ ───────────────────────────────────────

        // GraphicsPath ve StringFormat yerel kaynak tutuyor; atılmazlarsa
        // sonlandırıcıya kalıyorlar. Üç Paint işleyicisi bunu her çizimde
        // yapıyordu. Ölçüldüğünde sınırsız bir sızıntı çıkmadı (3000
        // yeniden çizimde GDI tanıtıcı sayısı sabit kaldı), ama kodun
        // geri kalanı tutarlı biçimde using kullanıyor.
        //
        // İki muaf dosya: RoundedButton ve Gezinme. İkisinde de
        // KoseliYol bir fabrika — yolu kurup döndürüyor, çağıranlar
        // using ile sarıyor. Yolu fabrikanın içinde atmak mümkün
        // değil; döndürülen nesne o.
        [TestMethod]
        public void GdiNesneleriUsingIcinde()
        {
            List<string> bulunanlar = new List<string>();

            foreach (string yol in KaynakDosyalari())
            {
                string ad = Path.GetFileName(yol);
                if (string.Equals(ad, "RoundedButton.cs",
                        StringComparison.OrdinalIgnoreCase)
                    || string.Equals(ad, "Gezinme.cs",
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                string[] satirlar = File.ReadAllLines(yol);
                for (int i = 0; i < satirlar.Length; i++)
                {
                    string satir = satirlar[i];
                    // Tam nitelikli yazım da yakalanmalı:
                    // new System.Drawing.Drawing2D.GraphicsPath()
                    if (!Regex.IsMatch(satir,
                            @"new ([\w.]+\.)?(GraphicsPath|StringFormat)\("))
                        continue;

                    if (!satir.Contains("using ("))
                        bulunanlar.Add(ad + ":" + (i + 1) + "  " + satir.Trim());
                }
            }

            Assert.AreEqual(0, bulunanlar.Count,
                "GDI+ nesnesi using içinde olmalı:\n"
                + string.Join("\n", bulunanlar.ToArray()));
        }

        // ── DPI FARKINDALIĞI (4. adım) ────────────────────────────

        // yApp/app.manifest süreç başında Windows'a DPI farkındalığı
        // bildiriyor. Bu bildirim kaynak kodda değil, exe'ye gömülü bir
        // Win32 kaynağında (RT_MANIFEST) yaşıyor; csproj'dan
        // <ApplicationManifest> satırı düşerse derleme sessizce başarılı
        // olur ve uygulama eski bulanık haline döner. Bu yüzden testler
        // kaynağı değil, derlenmiş exe'nin içini okuyor.
        //
        // Not: test sürecinin kendi manifestosu olduğu için bu bildirim
        // testleri koşarken etkili DEĞİL — Olcek.Katsayi testlerde 1,0
        // kalır. Dolayısıyla manifestoyu başka hiçbir test göremez.

        private const uint YUKLE_VERI_OLARAK = 0x00000002;
        private const int RT_MANIFEST = 24;
        private const int ILK_MANIFEST = 1;

        [DllImport("kernel32.dll", SetLastError = true,
            CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibraryEx(
            string dosya, IntPtr ayrilmis, uint bayraklar);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr FindResource(
            IntPtr modul, IntPtr ad, IntPtr tur);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LoadResource(IntPtr modul, IntPtr kaynak);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LockResource(IntPtr veri);

        [DllImport("kernel32.dll")]
        private static extern uint SizeofResource(IntPtr modul, IntPtr kaynak);

        [DllImport("kernel32.dll")]
        private static extern bool FreeLibrary(IntPtr modul);

        // Derlenmiş yApp.exe'nin içine gömülü manifestoyu metin olarak
        // döndürür; kaynak yoksa null.
        private static string GomuluManifesto()
        {
            string exe = typeof(yApp.Helpers.Olcek).Assembly.Location;
            Assert.IsTrue(File.Exists(exe),
                "yApp.exe bulunamadı: " + exe);

            IntPtr modul = LoadLibraryEx(exe, IntPtr.Zero, YUKLE_VERI_OLARAK);
            if (modul == IntPtr.Zero)
                Assert.Fail("yApp.exe veri olarak açılamadı; Win32 hata "
                    + Marshal.GetLastWin32Error());

            try
            {
                IntPtr kaynak = FindResource(modul,
                    new IntPtr(ILK_MANIFEST), new IntPtr(RT_MANIFEST));
                if (kaynak == IntPtr.Zero) return null;

                IntPtr yuk = LoadResource(modul, kaynak);
                IntPtr isaretci = LockResource(yuk);
                uint uzunluk = SizeofResource(modul, kaynak);

                byte[] baytlar = new byte[uzunluk];
                Marshal.Copy(isaretci, baytlar, 0, (int)uzunluk);
                return Encoding.UTF8.GetString(baytlar);
            }
            finally
            {
                FreeLibrary(modul);
            }
        }

        // Manifestonun XML yorumları (kararın gerekçesi) metinde
        // "dpiAwareness" gibi kelimeler geçiriyor; eleman aranırken
        // yorumlar çıkarılmalı, yoksa kontrol kendi açıklamasına takılır.
        private static string YorumsuzManifesto()
        {
            string ham = GomuluManifesto();
            Assert.IsNotNull(ham,
                "yApp.exe'de RT_MANIFEST kaynağı yok. csproj'da "
                + "<ApplicationManifest>app.manifest</ApplicationManifest> "
                + "satırı duruyor mu?");

            return Regex.Replace(ham, "<!--.*?-->", string.Empty,
                RegexOptions.Singleline);
        }

        [TestMethod]
        public void ExeSistemDpiFarkindaligiBildiriyor()
        {
            string manifesto = YorumsuzManifesto();

            // Kurgu geçerliliği: yorum ayıklaması manifestoyu boşaltmasın.
            Assert.IsTrue(manifesto.Contains("<assembly"),
                "Yorumlar ayıklandıktan sonra manifesto tanınmaz hale "
                + "geldi:" + "\n" + manifesto);

            Assert.IsTrue(
                Regex.IsMatch(manifesto, @"<dpiAware[^>]*>\s*true\s*</dpiAware>"),
                "Manifesto <dpiAware>true</dpiAware> bildirmiyor:" + "\n"
                + manifesto);
        }

        [TestMethod]
        public void ExeMonitorBasinaDpiBildirmiyor()
        {
            // Olcek.Katsayi süreç başında bir kez okunuyor ve 335
            // koordinat o katsayıyla kuruluyor. Monitör başına
            // farkındalık, çalışırken farklı ölçekli monitöre taşınınca
            // yerleşimin yeniden hesaplanmasını şart koşar; o iş
            // yapılmadan PerMonitorV2 bildirmek ikinci monitörde bozuk
            // pencere demek. Bilinçli olarak bildirilmiyor.
            string manifesto = YorumsuzManifesto();

            Assert.IsFalse(manifesto.Contains("<dpiAwareness"),
                "Manifesto <dpiAwareness> bildiriyor. Monitör başına DPI "
                + "için önce DpiChanged ile yerleşimin yeniden "
                + "hesaplanması gerekir:" + "\n" + manifesto);

            // Aynı karar App.config tarafında da geçerli: WinForms 4.7'nin
            // DpiAwareness anahtarı kendi ölçeklemesini açar ve Olcek ile
            // çakışır.
            string yapilandirma = Path.Combine(DepoKoku(), "yApp", "App.config");
            Assert.IsTrue(File.Exists(yapilandirma),
                "App.config bulunamadı: " + yapilandirma);

            Assert.IsFalse(
                File.ReadAllText(yapilandirma).Contains("DpiAwareness"),
                "App.config'de DpiAwareness anahtarı var. WinForms'un "
                + "kendi ölçeklemesi Olcek ile çakışır; ölçekleme bu "
                + "projede Olcek'in işi.");
        }
    }
}
