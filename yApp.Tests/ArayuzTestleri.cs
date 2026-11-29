using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Tests
{
    // Arayüzün ölçü ve yerleşim değişmezleri.
    //
    // Bunlar daha önce oturum klasöründeki PowerShell betikleriyle elle
    // doğrulanıyordu; o klasör geçici olduğu için betikler kayboldu ve
    // kazanılan koruma da onlarla gitti. Aynı kontroller artık depoda ve
    // veri testleriyle aynı komutla koşuyor.
    //
    // Formlar ekran dışında (-4000, -4000) açılıyor; kullanıcının
    // ekranında bir şey görünmüyor.
    //
    // STA şart: WinForms kontrolü STA olmayan bir iş parçacığında pencere
    // tanıtıcısı oluşturamaz.
    //
    // Dikkat — veritabanı okuması başarısız olursa DatabaseUi.Try bir
    // MessageBox açar ve koşum orada kilitlenir. Bu yüzden her test kendi
    // geçici veritabanını kuruyor.
    [STATestClass]
    public class ArayuzTestleri : TestTemeli
    {
        private static readonly CultureInfo EnUs = new CultureInfo("en-US");

        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        // ── YARDIMCILAR ──────────────────────────────────────────

        private static T Ac<T>(T form) where T : Form
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-4000, -4000);
            form.Show();
            Application.DoEvents();
            return form;
        }

        private static Control Bul(Control kok, string ad)
        {
            foreach (Control c in Hepsi(kok))
                if (c.Name == ad) return c;

            Assert.Fail("'" + ad + "' adlı kontrol bulunamadı.");
            return null;
        }

        // Kontrol ağacının tamamı, kökün kendisi hariç.
        private static List<Control> Hepsi(Control kok)
        {
            List<Control> liste = new List<Control>();
            Yigin(kok, liste);
            return liste;
        }

        private static void Yigin(Control kok, List<Control> liste)
        {
            foreach (Control c in kok.Controls)
            {
                liste.Add(c);
                Yigin(c, liste);
            }
        }

        private static string Yol(Control c)
        {
            StringBuilder yol = new StringBuilder();
            Control o = c;
            while (o != null)
            {
                string ad = string.IsNullOrEmpty(o.Name)
                    ? o.GetType().Name
                    : o.Name;
                yol.Insert(0, "/" + ad);
                o = o.Parent;
            }
            return yol.ToString();
        }

        private static void Gorev(string baslik, DateTime gun)
        {
            yappItem gorev = new yappItem();
            gorev.Title = baslik;
            gorev.Description = "";
            gorev.IsRecurring = false;
            gorev.RecurringPattern = "";
            gorev.CreatedDate = DateTime.Now;
            gorev.DueDate = gun;
            TaskService.AddTask(gorev);
        }

        // ── 1) FORMLAR AÇILIYOR ──────────────────────────────────

        // Dört formun yapıcısındaki veritabanı okumaları eskiden hatayı
        // yukarı atıyor ve pencere hiç açılmıyordu. Bu test o korumanın
        // yerinde durduğunu da gösteriyor.
        [STATestMethod]
        public void ButunFormlarAcilipKapaniyor()
        {
            List<Func<Form>> fabrikalar = new List<Func<Form>>
            {
                () => new MainForm(),
                () => new MonthlyView(),
                () => new ProfileForm(),
                () => new ProfileEditForm(),
                () => new AddTaskForm(new DateTime(2026, 6, 1)),
                () => new AddBookForm(2026),
                () => new AddMovieForm(2026),
                () => new MonthlyTaskForm("2026-06")
            };

            foreach (Func<Form> fabrika in fabrikalar)
            {
                Form form = null;
                try
                {
                    form = Ac(fabrika());
                    Assert.IsTrue(form.Controls.Count > 0,
                        form.GetType().Name + " boş açıldı.");
                }
                finally
                {
                    if (form != null) { form.Close(); form.Dispose(); }
                    Application.DoEvents();
                }
            }
        }

        // ── 2) KONTROLLER PENCERENİN İÇİNDE ──────────────────────

        // Asıl soru "kontrol ebeveyninin içinde mi" değil, "kullanıcı onu
        // görüyor mu": pencerenin iç alanının dışına çıkan her şey kesilir.
        //
        // Bu test yazıldığında sekiz formda 18 kontrol kesiliyordu. Sebep
        // FormOlcusu'nun verilen ölçüyü form.Size'a yazmasıydı; kenarlık
        // ve başlık çubuğu 16x39 piksel yiyor, yerleşim ise o ölçüyü
        // kullanılabilir alan sayıyordu. En görünür sonuç: aylık plan
        // formunun başlık kutusu sağdan 46 piksel kesiliyordu.
        //
        // Pencere çalışma alanına sığmadığında kırpılıp AutoScroll
        // oluyor; o durumda taşma kasıtlı, içerik kaydırmayla erişilebilir.
        [STATestMethod]
        public void HicbirKontrolPencereninDisindaKalmiyor()
        {
            Gorev("yerlesim denemesi", DateTime.Today);

            List<Func<Form>> fabrikalar = new List<Func<Form>>
            {
                () => new MainForm(),
                () => new MonthlyView(),
                () => new ProfileForm(),
                () => new ProfileEditForm(),
                () => new AddTaskForm(new DateTime(2026, 6, 1)),
                () => new AddBookForm(2026),
                () => new AddMovieForm(2026),
                () => new MonthlyTaskForm("2026-06")
            };

            List<string> kesilenler = new List<string>();

            foreach (Func<Form> fabrika in fabrikalar)
            {
                using (Form form = Ac(fabrika()))
                {
                    // Kırpılmış pencerede kaydırma var; taşma kasıtlı.
                    if (!form.AutoScroll)
                    {
                        Rectangle alan = form.ClientRectangle;

                        foreach (Control c in Hepsi(form))
                        {
                            if (!c.Visible) continue;

                            Rectangle kutu = form.RectangleToClient(
                                c.Parent.RectangleToScreen(c.Bounds));

                            if (!alan.Contains(kutu))
                            {
                                kesilenler.Add(form.GetType().Name + "  "
                                    + Yol(c) + "  kutu=" + kutu
                                    + "  pencere alanı=" + alan);
                            }
                        }
                    }

                    form.Close();
                }
                Application.DoEvents();
            }

            Assert.AreEqual(0, kesilenler.Count,
                "Pencerenin dışında kalan kontrol(ler):\n"
                + string.Join("\n", kesilenler.ToArray()));
        }

        // FormOlcusu'nun sözleşmesi: verilen ölçü iç alandır. Bu bozulursa
        // yukarıdaki test de bozulur ama sebebi burada daha açık görünür.
        [STATestMethod]
        public void FormOlcusuVerilenOlcuyuIcAlanaUyguluyor()
        {
            using (MainForm form = Ac(new MainForm()))
            {
                Assert.AreEqual(new Size(1300, 750), form.ClientSize,
                    "MainForm 1300x750 iç alan istiyor.");
                Assert.IsTrue(form.Width > form.ClientSize.Width,
                    "Dış boyut kenarlık kadar büyük olmalı.");
                form.Close();
            }

            using (MonthlyTaskForm form = Ac(new MonthlyTaskForm("2026-06")))
            {
                Assert.AreEqual(new Size(440, 640), form.ClientSize);
                form.Close();
            }
        }

        // Sığan pencere: sabit boyut, FixedDialog, kaydırma yok.
        [STATestMethod]
        public void SiganPencereSabitKaliyor()
        {
            using (Form form = new Form())
            {
                FormOlcusu.Uygula(form, 400, 300);

                Assert.AreEqual(new Size(400, 300), form.ClientSize);
                Assert.AreEqual(FormBorderStyle.FixedDialog, form.FormBorderStyle);
                Assert.AreEqual(form.Size, form.MinimumSize,
                    "Sığan pencere kendi boyutunda kilitlenmeli.");
                Assert.IsFalse(form.AutoScroll);
            }
        }

        // Sığmayan pencere çalışma alanına kırpılır, boyutlandırılabilir
        // olur ve içerik kaydırmayla erişilebilir kalır. Bu davranış
        // küçük ekranlar için eklenmişti: pencere FixedDialog olduğu için
        // küçültülemiyor ve sağa yaslı "+ Add Task" ekran dışında
        // kalıyordu.
        [STATestMethod]
        public void SigmayanPencereKirpilipKaydirilabilirOluyor()
        {
            using (Form form = new Form())
            {
                Rectangle alan = Screen.FromPoint(Cursor.Position).WorkingArea;

                FormOlcusu.Uygula(form, 5000, 5000);

                Assert.IsTrue(form.Width <= alan.Width,
                    "Pencere genişliği çalışma alanını aşıyor: " + form.Width);
                Assert.IsTrue(form.Height <= alan.Height,
                    "Pencere yüksekliği çalışma alanını aşıyor: " + form.Height);
                Assert.AreEqual(FormBorderStyle.Sizable, form.FormBorderStyle,
                    "Sığmayan pencere boyutlandırılabilir olmalı.");
                Assert.IsTrue(form.AutoScroll,
                    "Kırpılan içerik kaydırmayla erişilebilir olmalı.");
                Assert.IsTrue(form.MinimumSize.Width <= form.Width
                    && form.MinimumSize.Height <= form.Height,
                    "Alt sınır pencereyi büyütmemeli.");
            }
        }

        // ── 3) METİNLER KUTUSUNA SIĞIYOR ─────────────────────────

        // Gerçek hata: "SEPTEMBER 2026" Trebuchet 12 Bold ile 137px'ti,
        // kutu 140px + 2px kenarlıktı ve metin kesiliyordu. Burada on iki
        // ayın hepsi ölçülüyor, çünkü düğme metni aya göre değişiyor ve
        // en uzun ay elle bakılırken gözden kaçıyor.
        [STATestMethod]
        public void AyDugmesiButunAyAdlariniAliyor()
        {
            using (MainForm form = Ac(new MainForm()))
            {
                Button btn = (Button)Bul(form, "btnMonth");

                // Düğme kenarlığı iki yandan yer yiyor.
                int kullanilabilir =
                    btn.Width - 2 * btn.FlatAppearance.BorderSize;

                for (int ay = 1; ay <= 12; ay++)
                {
                    string metin = new DateTime(2026, ay, 1)
                        .ToString("MMMM yyyy", EnUs).ToUpper();
                    int olcu = TextRenderer.MeasureText(metin, btn.Font).Width;

                    Assert.IsTrue(olcu <= kullanilabilir,
                        "'" + metin + "' " + olcu + "px, düğmede "
                        + kullanilabilir + "px yer var.");
                }

                form.Close();
            }
        }

        // Gerçek hata: "29 Dec – 04 Jan 2027" Georgia 13 Bold ile 215px'ti,
        // kutu 210px'ti ve etiket her hafta satır atlıyordu. Yıl sonunu
        // aşan haftalar en uzun metni üretiyor, o yüzden iki yılın bütün
        // haftaları taranıyor.
        [STATestMethod]
        public void HaftaEtiketiButunHaftalariAliyor()
        {
            using (MainForm form = Ac(new MainForm()))
            {
                Label etiket = (Label)Bul(form, "lblHafta");

                DateTime gun = new DateTime(2026, 1, 1);
                DateTime bitis = new DateTime(2028, 1, 1);
                string enUzun = "";
                int enGenis = 0;

                while (gun < bitis)
                {
                    string metin = gun.ToString("dd MMM", EnUs) + "  –  "
                        + gun.AddDays(6).ToString("dd MMM yyyy", EnUs);
                    int olcu = TextRenderer.MeasureText(metin, etiket.Font).Width;

                    if (olcu > enGenis) { enGenis = olcu; enUzun = metin; }

                    gun = gun.AddDays(7);
                }

                Assert.IsTrue(enGenis <= etiket.Width,
                    "En uzun hafta etiketi '" + enUzun + "' " + enGenis
                    + "px, kutu " + etiket.Width + "px.");

                form.Close();
            }
        }

        // ── 4) UZUN BAŞLIK ───────────────────────────────────────

        // Gün kolonundaki başlık kutusu 137px; oraya Segoe UI 10 Bold ile
        // ~18 karakter giriyor. Uzun başlık önceden kelime ortasından
        // sessizce kesiliyordu — 68 karakterlik bir başlık 424px ölçülüyor,
        // yani metnin üçte ikisi yok oluyor ve kullanıcı devamı olduğunu
        // göremiyordu. Artık "…" var ve tamamı ipucunda.
        //
        // İpucu yalnızca gerçekten kesilen metne bağlanmalı: sığan
        // başlıkta imleç beklerken gereksiz kutu açılmasın.
        [STATestMethod]
        public void UzunBaslikKirpildigiBelliOluyorVeIpucundaOkunuyor()
        {
            string uzun = "Matematik final sınavına hazırlanmak ve eski "
                + "sınav sorularını çözmek";
            string kisa = "Spor";

            Gorev(uzun, DateTime.Today);
            Gorev(kisa, DateTime.Today);

            using (MainForm form = Ac(new MainForm()))
            {
                ToolTip ipucu = (ToolTip)typeof(MainForm)
                    .GetField("ipucu", BindingFlags.NonPublic | BindingFlags.Instance)
                    .GetValue(form);
                Assert.IsNotNull(ipucu, "MainForm'da paylaşılan ToolTip yok.");

                Label uzunEtiket = null;
                Label kisaEtiket = null;

                foreach (Control c in Hepsi(form))
                {
                    Label etiket = c as Label;
                    if (etiket == null) continue;
                    if (etiket.Text == uzun) uzunEtiket = etiket;
                    if (etiket.Text == kisa) kisaEtiket = etiket;
                }

                Assert.IsNotNull(uzunEtiket, "Uzun başlıklı kart bulunamadı.");
                Assert.IsNotNull(kisaEtiket, "Kısa başlıklı kart bulunamadı.");

                // Önce kurgunun geçerliliği: uzun metin gerçekten taşıyor,
                // kısa metin gerçekten sığıyor. Yoksa test boşa geçer.
                int uzunOlcu = TextRenderer.MeasureText(uzun, uzunEtiket.Font).Width;
                int kisaOlcu = TextRenderer.MeasureText(kisa, kisaEtiket.Font).Width;
                Assert.IsTrue(uzunOlcu > uzunEtiket.Width,
                    "Kurgu geçersiz: uzun başlık kutuya sığıyor.");
                Assert.IsTrue(kisaOlcu <= kisaEtiket.Width,
                    "Kurgu geçersiz: kısa başlık kutuya sığmıyor.");

                Assert.IsTrue(uzunEtiket.AutoEllipsis,
                    "Kesilen başlıkta AutoEllipsis açık olmalı.");
                Assert.AreEqual(uzun, ipucu.GetToolTip(uzunEtiket),
                    "Kesilen başlığın tamamı ipucunda olmalı.");

                Assert.IsTrue(string.IsNullOrEmpty(ipucu.GetToolTip(kisaEtiket)),
                    "Sığan başlığa ipucu bağlanmamalı.");

                form.Close();
            }
        }

        // ── 5) GÖREV KARTI DÜĞMELERİ ─────────────────────────────

        // Üç düğme kartın sağ kenarına yaslanıyor; kolon genişliği
        // değişince dışarı taşmaları kolay. Ayrıca 25x20'den 28x24'e
        // çıkarılmışlardı, tekrar küçülmesinler.
        [STATestMethod]
        public void GorevKartiDugmeleriKartinIcindeVeTiklanabilir()
        {
            Gorev("kart düğmesi denemesi", DateTime.Today);

            using (MainForm form = Ac(new MainForm()))
            {
                List<Button> dugmeler = new List<Button>();
                Control kart = null;

                foreach (Control c in Hepsi(form))
                {
                    Button btn = c as Button;
                    if (btn == null) continue;
                    if (btn.Text != "✎" && btn.Text != "✔" && btn.Text != "✕")
                        continue;

                    dugmeler.Add(btn);
                    kart = btn.Parent;
                }

                Assert.AreEqual(3, dugmeler.Count,
                    "Görev kartında üç düğme beklenir (✎ ✔ ✕).");

                foreach (Button btn in dugmeler)
                {
                    Assert.IsTrue(kart.ClientRectangle.Contains(btn.Bounds),
                        btn.Text + " kartın dışında: " + btn.Bounds
                        + ", kart alanı " + kart.ClientRectangle);

                    Assert.IsTrue(btn.Width >= 28 && btn.Height >= 24,
                        btn.Text + " tıklama hedefi küçüldü: " + btn.Size);
                }

                // Üst üste binmesinler.
                for (int i = 0; i < dugmeler.Count; i++)
                    for (int j = i + 1; j < dugmeler.Count; j++)
                        Assert.IsFalse(
                            dugmeler[i].Bounds.IntersectsWith(dugmeler[j].Bounds),
                            dugmeler[i].Text + " ile " + dugmeler[j].Text
                            + " üst üste biniyor.");

                form.Close();
            }
        }
    }
}
