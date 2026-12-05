using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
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

        // Ölçek katsayısı paylaşılan statik; sızarsa buradaki bütün
        // yerleşim testlerini bozar.
        [TestCleanup]
        public void OlcegiSifirla()
        {
            Olcek.KatsayiSifirla();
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

        // Formun private alanına erişir. Arayüz kontrolleri kodla
        // kurulduğu için çoğu alan private; test onlara buradan bakıyor.
        private static object Alan(Form form, string ad)
        {
            FieldInfo alan = form.GetType().GetField(ad,
                BindingFlags.NonPublic | BindingFlags.Instance);

            Assert.IsNotNull(alan, "'" + ad + "' alanı bulunamadı.");
            return alan.GetValue(form);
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

        // ── 3) METİN KUTULARI BİRBİRİNİ ÖRTMİYOR ──────────────

        // Kontrolün pencere içinde olması yetmiyor: başka bir kontrolün
        // altında kalırsa yine okunmuyor. WinForms'ta önce eklenen kontrol
        // üstte çizilir, yani geç eklenen metni erken eklenen bir kutu
        // kendi zeminiyle boyayabilir.
        //
        // Bu test yazıldığında film kartlarında tam bu oluyordu: ikona
        // 40 piksel ayrılmış (metin sabit x=50'de başlıyor) ama 18
        // puntoluk emoji AutoSize ile 47 piksel geliyor ve 57'de bitiyor.
        // İkon karta ilk eklendiği için üstte kalıyor ve metnin ilk 7
        // pikselini siliyordu: "Inception" → "nception", "Movie"nin M'si
        // yarım. Adın ilk harfi kaybolmasına rağmen hiçbir test düşmüyordu,
        // çünkü kontrol pencerenin içindeydi ve metin kırpılmamıştı.
        //
        // Ölçüt neden "yarıdan fazla": alt alta duran etiketlerin
        // kutuları normalde birkaç piksel bindiriyor, çünkü Label kutusu
        // harflerin altında boşluk bırakıyor. Ölçüldü: MainForm'un gün
        // başlıklarında 5, ProfileForm istatistiklerinde 5, AddTaskForm
        // tarih seçicisinde 4 piksel — hiçbiri gözle görünmüyor. Bunları
        // gerçek hatadan ayıran şey piksel sayısı değil oran: ikon,
        // başlığın yüksekliğinin TAMAMINI örtüyordu (22/22), kenar
        // değmeleri ise dörtte birini bile geçmiyor (5/19). Ölçüt bu
        // yüzden "kısa olanın yüksekliğinin yarısından fazlası":
        // bir kutu ötekinin ÜSTÜNDE oturuyorsa yakalanır, yalnızca
        // kenarına değiyorsa yakalanmaz.
        [STATestMethod]
        public void MetinKutulariBirbiriniOrtmuyor()
        {
            // Kartların oluşması için kütüphanede kayıt gerekiyor;
            // boş listede örtüşecek kutu da olmaz.
            BookItem kitap = new BookItem();
            kitap.Title = "Sefiller";
            kitap.Author = "Victor Hugo";
            kitap.Status = LibraryStatus.Books[0];
            kitap.Rating = 5;
            kitap.Year = DateTime.Today.Year;
            LibraryService.AddBook(kitap);

            MovieItem film = new MovieItem();
            film.Title = "Inception";
            film.Type = "Movie";
            film.Status = LibraryStatus.Movies[0];
            film.Rating = 5;
            film.Year = DateTime.Today.Year;
            LibraryService.AddMovie(film);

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

            List<string> ortusenler = new List<string>();

            foreach (Func<Form> fabrika in fabrikalar)
            {
                using (Form form = Ac(fabrika()))
                {
                    Karsilastir(form, form, ortusenler);

                    // ProfileForm Kitaplar sekmesinde açılıyor ve orada
                    // kartlarda ikon yok. Hatanın yaşadığı yer Filmler
                    // sekmesi; sekme çevrilmezse test hiçbir ikon
                    // görmez ve boşuna geçer (yaşandı).
                    ProfileForm profil = form as ProfileForm;
                    if (profil != null)
                    {
                        FilmSekmesineGec(profil);
                        Karsilastir(form, form, ortusenler);
                    }

                    form.Close();
                }
                Application.DoEvents();
            }

            Assert.AreEqual(0, ortusenler.Count,
                "Birbirinin üzerine binen metin kutusu/kutuları:\n"
                + string.Join("\n", ortusenler.ToArray()));
        }

        // Sekme düğmesine tıklamak yerine formun kendi yenileme
        // yolunu çağırıyoruz: düğme tıklaması ekran dışı pencerede
        // güvenilir değil, bu yol ise kullanıcının tıklayınca
        // çalıştırdığı kodun aynısı.
        private static void FilmSekmesineGec(ProfileForm form)
        {
            FieldInfo sekme = typeof(ProfileForm).GetField("aktifSekme",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(sekme, "'aktifSekme' alanı bulunamadı.");
            sekme.SetValue(form, "Movies");

            foreach (string ad in new string[] { "BuildSagPanel", "IcerikYukle" })
            {
                MethodInfo yontem = typeof(ProfileForm).GetMethod(ad,
                    BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(yontem, "'" + ad + "' bulunamadı.");
                yontem.Invoke(form, null);
            }
            Application.DoEvents();
        }

        // Yalnızca kardeş kontroller karşılaştırılıyor: çocuk zaten
        // ebeveyninin kutusunun içinde durur, o örtüşme sayılmaz.
        private static void Karsilastir(Form form, Control kap,
            List<string> ortusenler)
        {
            List<Control> kardesler = new List<Control>();
            foreach (Control c in kap.Controls)
                if (c.Visible) kardesler.Add(c);

            for (int i = 0; i < kardesler.Count; i++)
            {
                for (int j = i + 1; j < kardesler.Count; j++)
                {
                    Label a = kardesler[i] as Label;
                    Label b = kardesler[j] as Label;
                    if (a == null || b == null) continue;
                    if (a.Text.Length == 0 || b.Text.Length == 0) continue;

                    Rectangle kesisim =
                        Rectangle.Intersect(a.Bounds, b.Bounds);
                    // Rectangle.IsEmpty yetmiyor: yalnızca dört değer
                    // de sıfırken doğru dönüyor. Yan yana duran etiketler
                    // kenar paylaşıyor ve kesişim {X=70,W=0} gibi geliyor;
                    // o bir örtüşme değil, temas.
                    if (kesisim.Width <= 0 || kesisim.Height <= 0)
                        continue;

                    // Yalnızca yükseklik oranına bakılıyor. Genişlik
                    // oranı eklenemez: gerçek hatada örtüşme 7 piksel
                    // genişlikteydi, ikon ise 47 — oran tutmaz ve hata
                    // kaçardı. Metnin başını yiyen bir kutu dar olabilir;
                    // önemli olan satırın tam yüksekliğini kaplaması.
                    int kisaYukseklik = Math.Min(a.Height, b.Height);

                    if (kesisim.Height * 2 > kisaYukseklik)
                    {
                        ortusenler.Add(form.GetType().Name + "  '"
                            + a.Text + "' " + a.Bounds + "  ile  '"
                            + b.Text + "' " + b.Bounds + "  "
                            + kesisim.Width + "x" + kesisim.Height
                            + " piksel örtüşüyor");
                    }
                }

                Karsilastir(form, kardesler[i], ortusenler);
            }
        }

        // Gezinme hapında etiket, ok bölmelerinin içine giremez.
        //
        // Bu testin yazılma sebebi gerçek bir hata: MainForm'da sağ
        // okun yeri "grupX + 38 + etiketGenisligi + 6" diye elle
        // toplanıyordu. 38 ve 6 ölçekten geçmiyor, etiketGenisligi
        // geçiyordu; ölçüldü: %125'te sağ okun 4, %150'de 13,
        // %175'te 23 pikseli etiketin altında kalıyordu. Etiket
        // düğmeden önce eklendiği için üstte çiziliyor ve oku
        // yiyordu — kullanıcının gördüğü "ok yok" buydu.
        //
        // Katsayı 1,0'da hata GÖRÜNMÜYOR; o yüzden test ölçekli
        // koşuyor. Oklar çizim, kontrol değil: kutuları karşılaştıran
        // MetinKutulariBirbiriniOrtmuyor bunu yakalayamaz.
        [STATestMethod]
        public void GezinmeHapindaEtiketOklaraGirmiyor()
        {
            Olcek.KatsayiAyarla(1.75);

            Gorev("yerlesim denemesi", DateTime.Today);

            List<Func<Form>> fabrikalar = new List<Func<Form>>
            {
                () => new MainForm(),
                () => new MonthlyView(),
                () => new ProfileForm(),
                () => new AddTaskForm(new DateTime(2026, 6, 1))
            };

            List<string> kusurlar = new List<string>();
            int bulunanHap = 0;

            foreach (Func<Form> fabrika in fabrikalar)
            {
                using (Form form = Ac(fabrika()))
                {
                    foreach (Control c in Hepsi(form))
                    {
                        Gezinme hap = c as Gezinme;
                        if (hap == null) continue;

                        bulunanHap++;
                        int ok = hap.OkGenisligi;
                        Label etiket = hap.Etiket;

                        if (etiket.Left < ok)
                            kusurlar.Add(form.GetType().Name
                                + " '" + etiket.Text + "': etiket sol oka "
                                + (ok - etiket.Left) + "px giriyor");

                        if (etiket.Right > hap.Width - ok)
                            kusurlar.Add(form.GetType().Name
                                + " '" + etiket.Text + "': etiket sağ oka "
                                + (etiket.Right - (hap.Width - ok))
                                + "px giriyor");
                    }

                    form.Close();
                }
                Application.DoEvents();
            }

            // Kurgu geçerliliği: hap bulunamazsa test hiçbir şey
            // sınamamış olur. Dört yerde kullanılıyor; MonthlyView'da
            // ikisi var.
            Assert.IsTrue(bulunanHap >= 4,
                "kurgu geçerliliği: en az dört gezinme hapı bulunmalı, "
                + "bulunan " + bulunanHap);

            Assert.AreEqual(0, kusurlar.Count,
                "Etiket ok bölmesine giriyor:\n"
                + string.Join("\n", kusurlar.ToArray()));
        }

        // FormOlcusu'nun sözleşmesi: verilen ölçü iç alandır. Bu bozulursa
        // yukarıdaki test de bozulur ama sebebi burada daha açık görünür.
        [STATestMethod]
        public void FormOlcusuVerilenOlcuyuIcAlanaUyguluyor()
        {
            using (MainForm form = Ac(new MainForm()))
            {
                Assert.AreEqual(Olcek.P(new Size(1300, 750)),
                    form.ClientSize,
                    "MainForm 1300x750 mantıksal iç alan istiyor.");
                Assert.IsTrue(form.Width > form.ClientSize.Width,
                    "Dış boyut kenarlık kadar büyük olmalı.");
                form.Close();
            }

            using (MonthlyTaskForm form = Ac(new MonthlyTaskForm("2026-06")))
            {
                Assert.AreEqual(Olcek.P(new Size(440, 640)),
                    form.ClientSize);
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

                Assert.AreEqual(Olcek.P(new Size(400, 300)),
                    form.ClientSize);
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

        // Kutusuna sığmayan hiçbir etiket sessizce kesilmemeli: ya "…"
        // göstermeli ya da hiç taşmamalı. Kullanıcının göremediği kırpma
        // en kötü hali — metnin devamı olduğunu bile anlamıyor.
        //
        // İlk yazıldığında ProfileForm'da iki yer düşüyordu: profil adı
        // (kutu 230px, ad 472px) ve kütüphane kartındaki kitap/film adı
        // (kutu 350px, ad 492px). Kitap ve film kartı aynı iskeletten
        // geldiği için ikisi tek yerden düzeldi.
        [STATestMethod]
        public void HicbirEtiketSessizceKesilmiyor()
        {
            // Gerçekçi uzunlukta veri: kısa veriyle test hiçbir şey ölçmez.
            string uzunBaslik = "Matematik final sınavına hazırlanmak ve "
                + "eski sınav sorularını çözmek";
            Gorev(uzunBaslik, DateTime.Today);

            LibraryService.SaveProfile("Abdurrahman Muhammeddin",
                "Küçükaydınoğlugillerden");

            BookItem kitap = new BookItem();
            kitap.Title = "Kürk Mantolu Madonna ve Diğer Bütün Hikâyeleri "
                + "Toplu Basım";
            kitap.Author = "Sabahattin Ali ve Yayına Hazırlayanlar Kurulu";
            kitap.Year = DateTime.Today.Year;
            kitap.Status = LibraryStatus.Books[0];
            kitap.Rating = 4;
            LibraryService.AddBook(kitap);

            MovieItem film = new MovieItem();
            film.Title = "Yedi Samuray: Akira Kurosawa Koleksiyonu Restore "
                + "Edilmiş Sürüm";
            film.Type = "Movie";
            film.Year = DateTime.Today.Year;
            film.Status = LibraryStatus.Movies[0];
            film.Rating = 5;
            LibraryService.AddMovie(film);

            List<Func<Form>> fabrikalar = new List<Func<Form>>
            {
                () => new MainForm(),
                () => new MonthlyView(),
                () => new ProfileForm()
            };

            List<string> sessizler = new List<string>();
            int tasanSayisi = 0;

            foreach (Func<Form> fabrika in fabrikalar)
            {
                using (Form form = Ac(fabrika()))
                {
                    foreach (Control c in Hepsi(form))
                    {
                        Label etiket = c as Label;
                        if (etiket == null || !etiket.Visible) continue;
                        if (etiket.AutoSize) continue;
                        if (string.IsNullOrEmpty(etiket.Text)) continue;

                        int olcu = TextRenderer.MeasureText(
                            etiket.Text, etiket.Font).Width;
                        if (olcu <= etiket.Width) continue;

                        tasanSayisi++;
                        if (!etiket.AutoEllipsis)
                            sessizler.Add(form.GetType().Name + "  kutu="
                                + etiket.Width + "px  metin=" + olcu
                                + "px  '" + etiket.Text + "'");
                    }

                    form.Close();
                }
                Application.DoEvents();
            }

            // Kurgunun geçerliliği: taşan etiket hiç yoksa test boşa geçer.
            Assert.IsTrue(tasanSayisi > 0,
                "Kurgu geçersiz: hiçbir etiket taşmadı, test bir şey ölçmedi.");

            Assert.AreEqual(0, sessizler.Count,
                "Sessizce kesilen etiket(ler):\n"
                + string.Join("\n", sessizler.ToArray()));
        }

        // ── 4a) MAINFORM ÖLÇEKLE BÜYÜYOR ─────────────────────────

        // 2. adımın sınavı: MainForm'un koordinatları artık Olcek.P'den
        // geçiyor mu?
        //
        // Katsayı 1,0'da Olcek.P(x) == x olduğu için piksel
        // karşılaştırması bunu yakalayamaz — ölçekli ölçmek gerek.
        //
        // Buradaki ölçüler kartın ve etiketin kendi sabitlerinden
        // geliyor, pencerenin ekrana sığmasına bağlı değil; o yüzden
        // katsayı 1,5 güvenle kullanılabiliyor. (Pencere 1,5'te
        // kırpılıyor, ama kart düğmesinin boyutu bundan etkilenmiyor.)
        [STATestMethod]
        public void MainFormOlculeriOlcekleBuyuyor()
        {
            Olcek.KatsayiAyarla(1.5);

            // Kurgunun geçerliliği: katsayı gerçekten uygulanıyor mu?
            Assert.AreNotEqual(28, Olcek.P(28),
                "Kurgu geçersiz: katsayı 1,5'te ölçek çalışmıyor.");

            Gorev("Ölçek denemesi", DateTime.Today);

            using (MainForm form = Ac(new MainForm()))
            {
                // Görev kartındaki üç düğme: Olcek.P(new Size(28, 24))
                List<Button> dugmeler = new List<Button>();
                foreach (Control c in Hepsi(form))
                {
                    Button btn = c as Button;
                    if (btn == null) continue;
                    if (btn.Text == "✎" || btn.Text == "✔" || btn.Text == "✕")
                        dugmeler.Add(btn);
                }

                Assert.AreEqual(3, dugmeler.Count,
                    "Görev kartında üç düğme beklenir.");

                foreach (Button btn in dugmeler)
                    Assert.AreEqual(Olcek.P(new Size(28, 24)), btn.Size,
                        btn.Text + " düğmesi ölçekten geçmiyor.");

                // Görev kartı yüksekliği ve sol şeridi
                Control kart = dugmeler[0].Parent;
                Assert.AreEqual(Olcek.P(80), kart.Height,
                    "Kart yüksekliği ölçekten geçmiyor.");

                // Hafta etiketi: etiketGenisligi = Olcek.P(250)
                Label hafta = (Label)Bul(form, "lblHafta");
                Assert.AreEqual(Olcek.P(250), hafta.Width,
                    "Hafta etiketinin kutusu ölçekten geçmiyor.");
                Assert.AreEqual(Olcek.P(30), hafta.Height,
                    "Hafta etiketinin yüksekliği ölçekten geçmiyor.");

                form.Close();
            }
        }

        // Ters yön: katsayı 1,0'da bugünkü ölçüler birebir korunmalı.
        // Bu, 335 koordinatın çevrilmesinin görünümü değiştirmediğinin
        // teste bağlı garantisi.
        [STATestMethod]
        public void KatsayiBirdeMainFormOlculeriDegismiyor()
        {
            Olcek.KatsayiAyarla(1.0);

            Gorev("Ölçek denemesi", DateTime.Today);

            using (MainForm form = Ac(new MainForm()))
            {
                foreach (Control c in Hepsi(form))
                {
                    Button btn = c as Button;
                    if (btn == null) continue;
                    if (btn.Text != "✎" && btn.Text != "✔" && btn.Text != "✕")
                        continue;

                    Assert.AreEqual(new Size(28, 24), btn.Size,
                        "Katsayı 1,0'da düğme 28x24 kalmalı.");
                }

                Label hafta = (Label)Bul(form, "lblHafta");
                Assert.AreEqual(250, hafta.Width,
                    "Katsayı 1,0'da hafta etiketi 250px kalmalı.");

                form.Close();
            }
        }

        // ProfileForm'un ölçüleri de ölçekten geçiyor mu? Kütüphane
        // kartı, sol şerit ve profil dairesi kendi sabitlerinden geliyor,
        // pencerenin sığmasına bağlı değil.
        [STATestMethod]
        public void ProfileFormOlculeriOlcekleBuyuyor()
        {
            Olcek.KatsayiAyarla(1.5);

            Assert.AreNotEqual(660, Olcek.P(660),
                "Kurgu geçersiz: katsayı uygulanmıyor.");

            BookItem kitap = new BookItem();
            kitap.Title = "Ölçek denemesi";
            kitap.Author = "Yazar";
            kitap.Year = DateTime.Today.Year;
            kitap.Status = LibraryStatus.Books[0];
            kitap.Rating = 3;
            LibraryService.AddBook(kitap);

            using (ProfileForm form = Ac(new ProfileForm()))
            {
                // Kütüphane kartı: Olcek.P(new Size(660, 80))
                Control kart = null;
                foreach (Control c in Hepsi(form))
                {
                    Panel panel = c as Panel;
                    if (panel == null) continue;
                    if (panel.Size == Olcek.P(new Size(660, 80))) kart = panel;
                }

                Assert.IsNotNull(kart,
                    "Kütüphane kartı ölçekli boyutta bulunamadı; beklenen "
                    + Olcek.P(new Size(660, 80)));

                // Kart başlığının kutusu: baslikGenisligi = Olcek.P(350)
                Label baslik = null;
                foreach (Control c in Hepsi(kart))
                {
                    Label etiket = c as Label;
                    if (etiket != null && !etiket.AutoSize
                        && etiket.Width == Olcek.P(350))
                        baslik = etiket;
                }

                Assert.IsNotNull(baslik,
                    "Kart başlığının kutusu ölçekten geçmiyor; beklenen "
                    + Olcek.P(350) + "px");

                form.Close();
            }
        }

        // Takvim ızgarası: CalendarPanel'in matematiği CellSize,
        // CellPadding, DayGridTop ve HeaderHeight'tan türüyor. Bu
        // özelliklere ölçekli değer gelmezse bütün ızgara ölçeksiz
        // kalır — zincirin en kolay kopacağı yeri.
        //
        // MonthlyTaskForm'un takvimi: kareBoyutu = Olcek.P(46),
        // CellPadding = Olcek.P(4), HeaderHeight = Olcek.P(20).
        [STATestMethod]
        public void TakvimIzgarasiOlcekleBuyuyor()
        {
            Olcek.KatsayiAyarla(1.5);

            Assert.AreNotEqual(46, Olcek.P(46),
                "Kurgu geçersiz: katsayı uygulanmıyor.");

            using (MonthlyTaskForm form =
                       Ac(new MonthlyTaskForm(DateTime.Today.ToString("yyyy-MM", EnUs))))
            {
                CalendarPanel takvim = null;
                foreach (Control c in Hepsi(form))
                {
                    CalendarPanel panel = c as CalendarPanel;
                    if (panel != null) takvim = panel;
                }

                Assert.IsNotNull(takvim, "Takvim bulunamadı.");

                Assert.AreEqual(Olcek.P(46), takvim.CellSize,
                    "Hücre boyutu ölçekten geçmiyor.");
                Assert.AreEqual(Olcek.P(4), takvim.CellPadding,
                    "Hücre payı ölçekten geçmiyor.");
                Assert.AreEqual(Olcek.P(20), takvim.HeaderHeight,
                    "Gün başlığı yüksekliği ölçekten geçmiyor.");

                // Izgara genişliği hücrelerden türüyor: 7 * kareBoyutu
                Assert.AreEqual(7 * Olcek.P(46), takvim.Width,
                    "Izgara genişliği hücre boyutundan türemiyor.");

                form.Close();
            }
        }

        // ── 4b) AUTOSIZE ETİKETLER: KESİLMEZ, BÜYÜR ──────────────

        // AutoSize etiketin kutusu metne göre oluşuyor, yani kırpılacak
        // bir kutu yok: uzun metin kesilmiyor, etiket büyüyüp komşusunun
        // üstüne biniyor ya da panelin dışına taşıyor. Kirpma.MetniSigdir
        // metnin kendisini kısaltıyor.
        //
        // Karşılama kullanıcının adını taşıyor ve saatin solunda duruyor.
        // Ölçüldü (2026-12-02): "Abdurrahman Muhammeddin" ile payı 76px
        // kalıyordu — birkaç harf daha uzun bir ad saatin üstüne binerdi.
        [STATestMethod]
        public void UzunKarsilamaSaatinUstuneBinmiyor()
        {
            string uzunAd = "Abdurrahman Muhammeddin Seyfullah Nureddin";
            LibraryService.SaveProfile(uzunAd, "Kayı");
            string tam = "Good day, " + uzunAd + "!";

            using (MainForm form = Ac(new MainForm()))
            {
                Label karsilama = (Label)Bul(form, "lblHosgeldin");
                Label saat = (Label)Alan(form, "lblSaat");
                ToolTip ipucu = (ToolTip)Alan(form, "ipucu");

                // Kurgunun geçerliliği: bu ad gerçekten taşıyor mu?
                int tamGenislik = TextRenderer.MeasureText(
                    tam, karsilama.Font).Width;
                Assert.IsTrue(karsilama.Left + tamGenislik > saat.Left,
                    "Kurgu geçersiz: bu ad kısaltmadan da sığıyor "
                    + "(x=" + karsilama.Left + " + metin=" + tamGenislik
                    + "px, saat=" + saat.Left + "px). Daha uzun bir ad gerek.");

                Assert.AreNotEqual(tam, karsilama.Text,
                    "Taşan karşılama kısaltılmalı.");
                Assert.IsTrue(karsilama.Text.EndsWith("…"),
                    "Kısaltılan metin '…' ile bitmeli: " + karsilama.Text);
                Assert.IsTrue(karsilama.Left + karsilama.Width <= saat.Left,
                    "Karşılama saatin üstüne biniyor.");
                Assert.AreEqual(tam, ipucu.GetToolTip(karsilama),
                    "Tamamı ipucunda olmalı.");

                form.Close();
            }
        }

        // Ters yön: kısa metin bozulmamalı ve gereksiz ipucu açılmamalı.
        [STATestMethod]
        public void KisaKarsilamaBozulmuyor()
        {
            LibraryService.SaveProfile("Barış", "Kayı");

            using (MainForm form = Ac(new MainForm()))
            {
                Label karsilama = (Label)Bul(form, "lblHosgeldin");
                ToolTip ipucu = (ToolTip)Alan(form, "ipucu");

                Assert.AreEqual("Good day, Barış!", karsilama.Text,
                    "Sığan metne dokunulmamalı.");
                Assert.IsTrue(
                    string.IsNullOrEmpty(ipucu.GetToolTip(karsilama)),
                    "Sığan metne ipucu bağlanmamalı.");

                form.Close();
            }
        }

        // Aylık plan adı da AutoSize ve 520px'lik sol panelde duruyor.
        // Ölçüldü: 79 harflik bir başlıkta payı 50px kalıyordu.
        //
        // Kutuyu sabitlemek yerine metin kısaltılıyor, çünkü bu etiket
        // tıklanabilir (sağ tık menüsü) ve sabit geniş bir kutu boş alana
        // tıklayınca da menüyü açardı.
        [STATestMethod]
        public void UzunAylikPlanAdiPaneliTasmiyor()
        {
            string uzunBaslik = "Dönem projesinin sunum slaytlarını hazırla, "
                + "provasını yap, kaynakçayı düzenle ve danışmana gönder";

            MonthlyTaskService.MonthlyTaskItem plan =
                new MonthlyTaskService.MonthlyTaskItem();
            plan.Title = uzunBaslik;
            plan.Color = "#6366F1";
            plan.Days = new List<int> { Math.Min(28, DateTime.Today.Day) };
            plan.YearMonth = DateTime.Today.ToString("yyyy-MM", EnUs);
            MonthlyTaskService.AddMonthlyTask(plan);

            using (MonthlyView form = Ac(new MonthlyView()))
            {
                Panel sol = (Panel)Alan(form, "leftPanel");
                ToolTip ipucu = (ToolTip)Alan(form, "ipucu");

                Label kisaltilan = null;
                foreach (Control c in Hepsi(sol))
                {
                    Label etiket = c as Label;
                    if (etiket != null && etiket.AutoSize
                        && etiket.Text.EndsWith("…"))
                        kisaltilan = etiket;
                }

                Assert.IsNotNull(kisaltilan,
                    "Uzun plan adı kısaltılmalıydı.");
                Assert.IsTrue(
                    kisaltilan.Left + kisaltilan.Width <= sol.Width,
                    "Kısaltılan etiket hâlâ panelin dışına taşıyor: "
                    + (kisaltilan.Left + kisaltilan.Width) + " > " + sol.Width);
                Assert.AreEqual(uzunBaslik, ipucu.GetToolTip(kisaltilan),
                    "Plan adının tamamı ipucunda olmalı.");

                form.Close();
            }
        }

        // ── 4c) ÖLÇEK DAYANIKLILIĞI ──────────────────────────────

        // Gerçek DPI durumunun tam taklidi: İKİSİ birlikte ölçekleniyor.
        //   - kutular: Olcek katsayısı enjekte edilerek
        //   - yazı:    punto cinsinden olduğu için DPI'da kendiliğinden
        //              büyür; ölçümde font katsayıyla büyütülerek taklit
        //
        // Bu test 2. adımın (335 koordinatın Olcek.P'den geçirilmesi)
        // asıl bekçisi. Ölçülen gelişme:
        //
        //   katsayı   2. adım öncesi   sonrası
        //   %100      0 / 141          0 / 141
        //   %125      2 / 141          0 / 141
        //   %150     11 / 141          2 / 141
        //   %175     37 / 141          2 / 141
        //
        // Kalan ikisi gün kolonundaki görev başlıkları: kutuları
        // kırpılmış pencereden türüyor (katsayı 1,5'te 141px, ideal
        // ~193px) çünkü 1300x750 mantıksal ölçü bu ekranda %150'de
        // sığmıyor. Dönüşüm eksiği değil, sığmama sonucu — ve ikisi de
        // AutoEllipsis taşıyor, yani "…" ile kırpılıp tamamı ipucunda
        // okunuyor.
        //
        // Dolayısıyla iddia "hiç taşma olmasın" değil: taşan her etiket
        // GÖRÜNÜR biçimde kırpılsın. Pay 8px, çünkü takvim gün
        // hücrelerinde iki haneli sayılar 1-3px taşıyor ve "13"ü "1…"
        // yapmak kırpmadan kötü olur.
        [STATestMethod]
        public void OlcekBuyuyunceCiddiKirpmaKalmiyor()
        {
            const int pay = 8;

            Gorev("Matematik tekrar", DateTime.Today);
            LibraryService.SaveProfile("Barış", "Kayı");

            List<string> korumasizlar = new List<string>();
            int tasanSayisi = 0;

            foreach (double olcek in new[] { 1.25, 1.50, 1.75 })
            {
                Olcek.KatsayiAyarla(olcek);

                List<Func<Form>> fabrikalar = new List<Func<Form>>
                {
                    () => new MainForm(),
                    () => new MonthlyView(),
                    () => new ProfileForm(),
                    () => new AddTaskForm(DateTime.Today)
                };

                foreach (Func<Form> fabrika in fabrikalar)
                {
                    using (Form form = Ac(fabrika()))
                    {
                        foreach (Control c in Hepsi(form))
                        {
                            Label etiket = c as Label;
                            if (etiket == null || !etiket.Visible) continue;
                            if (etiket.AutoSize) continue;
                            if (string.IsNullOrEmpty(etiket.Text)) continue;

                            using (Font buyuk = new Font(etiket.Font.FontFamily,
                                       (float)(etiket.Font.Size * olcek),
                                       etiket.Font.Style))
                            {
                                int olcu = TextRenderer.MeasureText(
                                    etiket.Text, buyuk).Width;

                                if (olcu - etiket.Width <= pay) continue;

                                tasanSayisi++;

                                if (!etiket.AutoEllipsis)
                                    korumasizlar.Add("x" + olcek + "  "
                                        + form.GetType().Name + "  kutu="
                                        + etiket.Width + "px  metin=" + olcu
                                        + "px  taşma=" + (olcu - etiket.Width)
                                        + "px  '" + etiket.Text + "'");
                            }
                        }

                        form.Close();
                    }
                    Application.DoEvents();
                }
            }

            // Kurgunun geçerliliği: hiç taşma yoksa test bir şey ölçmedi.
            // (Katsayı 1,75'te gün kolonu başlıkları taşıyor.)
            Assert.IsTrue(tasanSayisi > 0,
                "Kurgu geçersiz: hiçbir ölçekte taşma olmadı, test bir şey "
                + "ölçmedi.");

            Assert.AreEqual(0, korumasizlar.Count,
                "Ölçek büyüyünce görünmeden kesilecek etiket(ler):\n"
                + string.Join("\n", korumasizlar.ToArray()));
        }

        // ── 5) İPUCU KAYITLARI BİRİKMİYOR ────────────────────────

        // Kirpma.Temizle'nin sözleşmesi: kabın çocuklarını atar ve onlara
        // bağlı ipucu kayıtlarını bırakır.
        //
        // Controls.Clear() tek başına kontrolleri atmıyor ve kayıt duran
        // bir ToolTip onlara güçlü referans tutuyor; ikisi birleşince
        // kontroller hiç toplanmıyor ve pencere tanıtıcıları birikiyordu.
        [STATestMethod]
        public void KirpmaTemizleIpucuKaydiniBirakipKontroluAtiyor()
        {
            using (ToolTip ipucu = new ToolTip())
            using (Panel kap = new Panel())
            {
                Label etiket = new Label();
                etiket.AutoSize = false;
                etiket.Size = new Size(40, 20);
                etiket.Font = Yazi.Govde;
                etiket.Text = "kutusuna kesinlikle sığmayacak kadar uzun metin";
                kap.Controls.Add(etiket);

                Kirpma.Isaretle(ipucu, etiket, etiket.Text);
                Assert.AreEqual(etiket.Text, ipucu.GetToolTip(etiket),
                    "Kurgu geçersiz: ipucu hiç bağlanmamış.");

                Kirpma.Temizle(ipucu, kap);

                Assert.AreEqual(0, kap.Controls.Count, "Kap boşalmalı.");
                Assert.IsTrue(etiket.IsDisposed,
                    "Çıkarılan kontrol atılmalı; Controls.Clear() atmıyor.");
                Assert.IsTrue(string.IsNullOrEmpty(ipucu.GetToolTip(etiket)),
                    "İpucu kaydı bırakılmalı, yoksa ToolTip kontrolü "
                    + "canlı tutuyor.");
            }
        }

        // Yukarıdaki sözleşme tek bir kapta tutuyor; bu test aynı şeyi
        // gerçek çizim yolunda ölçüyor. Hata varken her çizim ~6 pencere
        // tanıtıcısı sızdırıyordu: 120 çizim ~720 tanıtıcı demek, yani
        // aşağıdaki 200'lük pay rahatça aşılırdı. Düzeltmeden sonra sayı
        // sabit kalıyor (ölçüldü: 1060 çizimde ~104).
        [STATestMethod]
        public void TekrarCizimPencereTanitiçisiSizdirmiyor()
        {
            // Kesilecek kadar uzun başlıklar: ipucu bağlanması şart,
            // yoksa test sızıntının olduğu durumu hiç kurmaz.
            for (int i = 1; i <= 3; i++)
                Gorev("Matematik final sınavına hazırlanmak ve eski sınav "
                    + "sorularını çözmek " + i, DateTime.Today);

            using (MainForm form = Ac(new MainForm()))
            {
                MethodInfo ciz = typeof(MainForm).GetMethod(
                    "GorunumuCiz", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(ciz, "GorunumuCiz bulunamadı.");

                // Önce ısın: ilk çizimler tembel kurulan şeyleri yaratıyor.
                for (int i = 0; i < 10; i++) ciz.Invoke(form, null);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                uint once = PencereTanitiçisi();

                for (int i = 0; i < 120; i++) ciz.Invoke(form, null);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                uint sonra = PencereTanitiçisi();

                Assert.IsTrue(sonra <= once + 200,
                    "120 çizimde pencere tanıtıcısı " + once + " -> " + sonra
                    + "; sızıntı var.");

                form.Close();
            }
        }

        // CalendarPanel.Build() eskiden Controls.Clear() ile yetiniyordu:
        // kontroller listeden çıkıyor ama ATILMIYOR, yani pencere
        // tanıtıcısı onlar toplanana kadar duruyor. MonthlyTaskForm her
        // renk tıklamasında Build() çağırdığı için çizim toplayıcıdan
        // hızlı oluyordu ve süreç 10.000lik USER kotasını aşıyordu.
        // Ölçüldü (2026-12-02): çizim başına ~69 tanıtıcı
        // (0:120, 30:2191, 60:4261, 120:8401), 150. çizimde
        // "pencere işleyicisi oluşturulamadı" ile çökme.
        //
        // Bu test bilerek GC.Collect ÇAĞIRMIYOR: toplamak hatayı
        // saklar, gerçek kullanımda da kimse toplamıyor. Bu yüzden
        // MainFormdaki ipucu sızıntısı testinden ayrı duruyor.
        //
        // 30 çizim bilinçli: düzeltme olmadan ~2.000 tanıtıcı birikir,
        // eşik 200, yani sinyal bol. Daha fazlası iki yönden kötü —
        // ~137. çizimde kota dolduğu için test düşmek yerine süreci
        // çökertirdi, ayrıca her çizim ~340 ms ve takım yavaşlardı.
        [STATestMethod]
        public void TakvimiTekrarCizmekTanitiçiBiriktirmiyor()
        {
            using (MonthlyTaskForm form = Ac(new MonthlyTaskForm("2026-06")))
            {
                CalendarPanel takvim = (CalendarPanel)Alan(form, "takvim");

                // Isın: ilk çizimler tembel kurulan şeyleri yaratıyor.
                for (int i = 0; i < 10; i++) takvim.Build();
                uint once = PencereTanitiçisi();

                for (int i = 0; i < 30; i++) takvim.Build();
                uint sonra = PencereTanitiçisi();

                // Kurgu geçerliliği: ızgara gerçekten kontrol üretmeli,
                // yoksa test hiçbir şeyi sınamaz. Haziran 2026 = 30 gün
                // kare + 7 gün başlığı.
                Assert.IsTrue(takvim.Controls.Count >= 30,
                    "kurgu geçerliliği: ızgara dolu olmalı, bulunan "
                    + takvim.Controls.Count);

                Assert.IsTrue(sonra <= once + 200,
                    "30 çizimde pencere tanıtıcısı " + once + " -> " + sonra
                    + "; Build() eskileri atmıyor.");

                form.Close();
            }
        }
        // Bir üst katman: AddTaskForm.BuildCalendar pnlCalendar'ı
        // temizleyip YENİ bir CalendarPanel kuruyor. Temizlik atmazsa
        // her ay gezinmesi tam bir takvim + ay düğmelerini bırakır.
        // Ölçüldü (2026-12-02): gezinme başına ~72 tanıtıcı
        // (0:189, 25:1988, 100:7387), 150. gezinmede çökme. Ay
        // gezinmesi gerçek bir kullanıcı yolu olduğu için bu, renk
        // tıklamasından daha kolay ulaşılan haliydi.
        //
        // CalendarPanel.Build() içindeki düzeltme bunu YAKALAMIYOR:
        // yeni kurulan takvimin ilk çiziminde atılacak bir şey yok.
        // Bu yüzden iki test ayrı duruyor.
        [STATestMethod]
        public void AyGezinmesiTanitiçiBiriktirmiyor()
        {
            using (AddTaskForm form = Ac(new AddTaskForm(DateTime.Today)))
            {
                MethodInfo ayDegistir = typeof(AddTaskForm).GetMethod(
                    "AyDegistir", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsNotNull(ayDegistir, "AyDegistir bulunamadı.");

                // Isın: ilk kurulumlar tembel şeyleri yaratıyor.
                for (int i = 0; i < 10; i++)
                    ayDegistir.Invoke(form, new object[] { 1 });
                uint once = PencereTanitiçisi();

                for (int i = 0; i < 30; i++)
                    ayDegistir.Invoke(form, new object[] { i % 2 == 0 ? 1 : -1 });
                uint sonra = PencereTanitiçisi();

                // Kurgu geçerliliği: gezinme gerçekten takvim kurmalı.
                // Eskiden "en az 3 kontrol" diye sayılıyordu (iki ok
                // düğmesi + etiket + takvim); oklar ve etiket tek bir
                // Gezinme hapına indi, yani sayı 2. Sayı yerine iki
                // parçanın TÜRÜNE bakılıyor — yerleşim değişse de
                // sözleşme aynı kalır.
                Panel pnlCalendar = (Panel)Alan(form, "pnlCalendar");
                bool hapVar = false;
                bool takvimVar = false;
                foreach (Control c in pnlCalendar.Controls)
                {
                    if (c is Gezinme) hapVar = true;
                    if (c is CalendarPanel) takvimVar = true;
                }
                Assert.IsTrue(hapVar && takvimVar,
                    "kurgu geçerliliği: gezinme hapı ve takvim kurulmalı; "
                    + "hap=" + hapVar + " takvim=" + takvimVar);

                Assert.IsTrue(sonra <= once + 200,
                    "30 ay gezinmesinde pencere tanıtıcısı " + once + " -> "
                    + sonra + "; BuildCalendar eskileri atmıyor.");

                form.Close();
            }
        }
        // ── 7) ÖLÇEKLENMEMİŞ KENAR PAYLARI ───────────────────────

        // Birkaç yerde kutuların kenar payı Olcek.P'den geçmiyordu:
        // literal aygıt pikseli sayıldığı için katsayı büyürken pay
        // SABİT kalıyor, içerik kenara dayanıp taşıyordu. Bu testler
        // iki yeri kilitliyor; ölçüm 2026-12-03:
        //
        //   uzun plan adının sol panelden taşması
        //     düzeltme öncesi  x1.25: 7px   x1.50: 21px  x1.75: 36px
        //     sonrası          x1.25: 1px   x1.50: -5px  x1.75: 1px
        //
        //   gün kartının kolon içindeki sağ payı
        //     öncesi           x1.25: 8px   x1.50: 4px   x1.75: 2px
        //     sonrası          x1.25: 13px  x1.50: 14px  x1.75: 17px
        //
        // Katsayı 1,0'da ikisi de değişmiyor (Olcek.P(x) == x), yani
        // bu testler yalnızca ölçekli halde bir şey söylüyor.

        private static MonthlyTaskService.MonthlyTaskItem UzunPlan()
        {
            MonthlyTaskService.MonthlyTaskItem plan =
                new MonthlyTaskService.MonthlyTaskItem();
            // Bütçeyi her katsayıda aşacak kadar uzun: kırpma
            // tetiklenmezse test bütçeyi hiç sınamaz.
            plan.Title = string.Concat(Enumerable.Repeat(
                "Her gun yurumeye cikmak defterine yazmak ve aksam tekrar etmek ", 4)).Trim();
            plan.Color = "#E01E00";
            plan.YearMonth = DateTime.Today.ToString("yyyy-MM", EnUs);
            plan.Days = new List<int>(new[] { 5 });
            return plan;
        }

        [STATestMethod]
        public void UzunPlanAdiOlcekliDePanelinIcindeKaliyor()
        {
            MonthlyTaskService.AddMonthlyTask(UzunPlan());
            Olcek.KatsayiAyarla(1.5);

            using (MonthlyView form = Ac(new MonthlyView()))
            {
                Panel solPanel = (Panel)Alan(form, "leftPanel");

                Label planAdi = null;
                foreach (Control ctrl in Hepsi(solPanel))
                {
                    Label lbl = ctrl as Label;
                    if (lbl != null && lbl.AutoSize
                            && lbl.Text.StartsWith("Her gun"))
                    {
                        planAdi = lbl;
                        break;
                    }
                }

                Assert.IsNotNull(planAdi,
                    "kurgu geçerliliği: plan adı etiketi kurulmalı.");

                // Kurgu geçerliliği: ad bütçeyi aşıp kırpılmış olmalı,
                // yoksa bütçenin genişliği hiç sınanmaz.
                Assert.IsTrue(planAdi.Text.EndsWith("…"),
                    "kurgu geçerliliği: ad kırpılmalıydı, bulunan: "
                    + planAdi.Text);

                int sagKenar = planAdi.Left + planAdi.Width;

                // 3px pay: Kirpma.MetniSigdir TextRenderer.MeasureText ile
                // ölçüyor, etiketin AutoSize genişliği ise bir iki piksel
                // farklı çıkıyor. Düzeltme öncesi taşma 21px, yani bu pay
                // hatayı gizlemiyor.
                Assert.IsTrue(sagKenar <= solPanel.ClientSize.Width + 3,
                    "Plan adı sol panelin dışına taşıyor: sağ kenar "
                    + sagKenar + ", panel " + solPanel.ClientSize.Width);

                form.Close();
            }
        }

        [STATestMethod]
        public void GorevKartiOlcekliDeKolonIcindeKalmaliyor()
        {
            Gorev("Matematik tekrar", DateTime.Today);
            Olcek.KatsayiAyarla(1.5);

            using (MainForm form = Ac(new MainForm()))
            {
                Panel bodyPanel = (Panel)Alan(form, "bodyPanel");

                Panel gorevlerPanel = null;
                Control kart = null;
                foreach (Control ctrl in Hepsi(bodyPanel))
                {
                    Panel kap = ctrl as Panel;
                    if (kap == null || !kap.AutoScroll) continue;
                    if (kap.Controls.Count == 0) continue;
                    gorevlerPanel = kap;
                    kart = kap.Controls[0];
                    break;
                }

                Assert.IsNotNull(kart,
                    "kurgu geçerliliği: gün kolonunda görev kartı olmalı.");

                int pay = gorevlerPanel.ClientSize.Width
                    - (kart.Left + kart.Width);

                // Pay mantıksal 10px; katsayıyla büyümeli. Düzeltme öncesi
                // 1,5'te 4px'e düşüyordu, yani kart kolonun ayırıcı
                // çizgisine dayanıyordu.
                Assert.IsTrue(pay >= Olcek.P(10) - 3,
                    "Gün kartının sağ payı ölçekle büyümüyor: bulunan "
                    + pay + ", beklenen en az " + (Olcek.P(10) - 3));

                form.Close();
            }
        }
        [DllImport("user32.dll")]
        private static extern uint GetGuiResources(IntPtr islem, uint tur);

        // tur 1 = USER nesneleri (pencere tanıtıcıları dahil)
        private static uint PencereTanitiçisi()
        {
            return GetGuiResources(
                Process.GetCurrentProcess().Handle, 1);
        }

        // ── 6) GÖREV KARTI DÜĞMELERİ ─────────────────────────────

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
