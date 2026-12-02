using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Forms;
using yApp.Database;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class ProfileForm : Form
    {

        private int secilenYil = DateTime.Now.Year;
        private string aktifSekme = "Books"; // "Books" veya "Movies"

        private Panel solPanel;
        private Panel sagPanel;
        private Panel icerikPanel;

        private Label lblIsim;
        private Label lblKitapSayisi;
        private Label lblFilmSayisi;

        // Kesilen başlıkların tamamını gösteren ipucu. Tek örnek.
        private readonly ToolTip ipucu = new ToolTip();

        public ProfileForm()
        {
            InitializeComponent();
            BuildUI();
            ProfilYukle();
            IcerikYukle();

            this.FormClosed += (s, e) => ipucu.Dispose();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Profile";
            FormOlcusu.Uygula(this, 950, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(55);
            headerPanel.BackColor = Theme.Header;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "My Profile";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 13));
            headerPanel.Controls.Add(lblHeader);

            // ── SOL PANEL ────────────────────────────
            solPanel = new Panel();
            solPanel.Location = Olcek.P(new Point(0, 55));
            solPanel.Size = Olcek.P(new Size(250, 625));
            solPanel.BackColor = Theme.Card;
            this.Controls.Add(solPanel);

            BuildSolPanel();

            // ── SAĞ PANEL ────────────────────────────
            sagPanel = new Panel();
            sagPanel.Location = Olcek.P(new Point(250, 55));
            sagPanel.Size = Olcek.P(new Size(700, 625));
            sagPanel.BackColor = Theme.Background;
            this.Controls.Add(sagPanel);

            BuildSagPanel();

            this.ResumeLayout();
        }

        private void BuildSolPanel()
        {
            Kirpma.Temizle(ipucu, solPanel);

            // Profil ikonu
            Panel profilIkon = new Panel();
            profilIkon.Size = Olcek.P(new Size(80, 80));
            profilIkon.Location = Olcek.P(new Point(85, 25));
            profilIkon.BackColor = Theme.Header;
            using (GraphicsPath dairePath = new GraphicsPath())
            {
                dairePath.AddEllipse(0, 0, Olcek.P(80), Olcek.P(80));
                profilIkon.Region = new Region(dairePath);
            }
            solPanel.Controls.Add(profilIkon);

            profilIkon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Theme.Header))
                    e.Graphics.FillEllipse(brush, 0, 0,
                        Olcek.P(79), Olcek.P(79));
                using (SolidBrush tb = new SolidBrush(Color.White))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString("👤",
                        Yazi.Avatar, tb,
                        new Rectangle(0, 0, Olcek.P(80), Olcek.P(80)), sf);
                }
            };

            // İsim label
            lblIsim = new Label();
            lblIsim.Text = "Your Name";
            lblIsim.Font = Yazi.TarihOrta;
            lblIsim.ForeColor = Theme.Text;
            lblIsim.Size = Olcek.P(new Size(230, 25));
            lblIsim.Location = Olcek.P(new Point(10, 115));
            lblIsim.TextAlign = ContentAlignment.MiddleCenter;
            solPanel.Controls.Add(lblIsim);

            // Profil düzenle butonu
            Button btnDuzenle = new Button();
            btnDuzenle.Text = "Edit Profile";
            btnDuzenle.Font = Yazi.Mikro;
            btnDuzenle.Size = Olcek.P(new Size(100, 28));
            btnDuzenle.Location = Olcek.P(new Point(75, 145));
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderColor = Theme.Accent;
            btnDuzenle.FlatAppearance.BorderSize = 1;
            btnDuzenle.BackColor = Theme.Background;
            btnDuzenle.ForeColor = Theme.Accent;
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Click += BtnDuzenle_Click;
            solPanel.Controls.Add(btnDuzenle);

            // Ayırıcı
            Panel cizgi1 = new Panel();
            cizgi1.Location = Olcek.P(new Point(15, 185));
            cizgi1.Size = Olcek.P(new Size(220, 1));
            cizgi1.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi1);

            // Yıl seçici
            Label lblYilBaslik = new Label();
            lblYilBaslik.Text = "YEAR";
            lblYilBaslik.Font = Yazi.Etiket;
            lblYilBaslik.ForeColor = Theme.SubText;
            lblYilBaslik.Location = Olcek.P(new Point(15, 200));
            lblYilBaslik.AutoSize = true;
            solPanel.Controls.Add(lblYilBaslik);

            Panel pillYil = new Panel();
            pillYil.Size = Olcek.P(new Size(220, 36));
            pillYil.Location = Olcek.P(new Point(15, 218));
            pillYil.BackColor = Theme.Background;
            solPanel.Controls.Add(pillYil);

            pillYil.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int r = Olcek.P(18);

                // Yol her çizimde yeniden kuruluyor; atılması gerek.
                // Region kontrole ait, onu atmıyoruz.
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, r, r, 180, 90);
                    path.AddArc(pillYil.Width - r, 0, r, r, 270, 90);
                    path.AddArc(pillYil.Width - r,
                        pillYil.Height - r, r, r, 0, 90);
                    path.AddArc(0, pillYil.Height - r, r, r, 90, 90);
                    path.CloseAllFigures();
                    pillYil.Region = new Region(path);

                    using (SolidBrush brush = new SolidBrush(Theme.Background))
                        e.Graphics.FillPath(brush, path);
                    using (Pen pen = new Pen(Theme.Border, 1))
                        e.Graphics.DrawPath(pen, path);
                }
            };

            Button btnOncekiYil = new Button();
            btnOncekiYil.Text = "‹";
            btnOncekiYil.Font = Yazi.SimgeKucuk;
            btnOncekiYil.Size = Olcek.P(new Size(36, 36));
            btnOncekiYil.Location = Olcek.P(new Point(0, 0));
            btnOncekiYil.FlatStyle = FlatStyle.Flat;
            btnOncekiYil.FlatAppearance.BorderSize = 0;
            btnOncekiYil.BackColor = Color.Transparent;
            btnOncekiYil.ForeColor = Theme.Accent;
            btnOncekiYil.Cursor = Cursors.Hand;
            btnOncekiYil.Click += (s, e) =>
            {
                secilenYil--;
                YilGuncelle();
            };
            pillYil.Controls.Add(btnOncekiYil);

            Label lblYil = new Label();
            lblYil.Name = "lblYil";
            lblYil.Text = secilenYil.ToString();
            lblYil.Font = Yazi.TarihKucuk;
            lblYil.ForeColor = Theme.Text;
            lblYil.Size = Olcek.P(new Size(148, 36));
            lblYil.Location = Olcek.P(new Point(36, 0));
            lblYil.TextAlign = ContentAlignment.MiddleCenter;
            pillYil.Controls.Add(lblYil);

            Button btnSonrakiYil = new Button();
            btnSonrakiYil.Text = "›";
            btnSonrakiYil.Font = Yazi.SimgeKucuk;
            btnSonrakiYil.Size = Olcek.P(new Size(36, 36));
            btnSonrakiYil.Location = Olcek.P(new Point(184, 0));
            btnSonrakiYil.FlatStyle = FlatStyle.Flat;
            btnSonrakiYil.FlatAppearance.BorderSize = 0;
            btnSonrakiYil.BackColor = Color.Transparent;
            btnSonrakiYil.ForeColor = Theme.Accent;
            btnSonrakiYil.Cursor = Cursors.Hand;
            btnSonrakiYil.Click += (s, e) =>
            {
                secilenYil++;
                YilGuncelle();
            };
            pillYil.Controls.Add(btnSonrakiYil);

            // Ayırıcı
            Panel cizgi2 = new Panel();
            cizgi2.Location = Olcek.P(new Point(15, 270));
            cizgi2.Size = Olcek.P(new Size(220, 1));
            cizgi2.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi2);

            // İstatistikler
            Label lblIstatBaslik = new Label();
            lblIstatBaslik.Text = "STATISTICS";
            lblIstatBaslik.Font = Yazi.Etiket;
            lblIstatBaslik.ForeColor = Theme.SubText;
            lblIstatBaslik.Location = Olcek.P(new Point(15, 285));
            lblIstatBaslik.AutoSize = true;
            solPanel.Controls.Add(lblIstatBaslik);

            // Kitap istatistiği
            Panel kitapKart = new Panel();
            kitapKart.Location = Olcek.P(new Point(15, 308));
            kitapKart.Size = Olcek.P(new Size(220, 60));
            kitapKart.BackColor = Theme.Background;
            solPanel.Controls.Add(kitapKart);

            Label lblKitapIkon = new Label();
            lblKitapIkon.Text = "📚";
            lblKitapIkon.Font = Yazi.Ikon;
            lblKitapIkon.Location = Olcek.P(new Point(10, 10));
            lblKitapIkon.AutoSize = true;
            kitapKart.Controls.Add(lblKitapIkon);

            lblKitapSayisi = new Label();
            lblKitapSayisi.Text = "0 Books";
            lblKitapSayisi.Font = Yazi.TarihKucuk;
            lblKitapSayisi.ForeColor = Theme.Text;
            lblKitapSayisi.Location = Olcek.P(new Point(65, 8));
            lblKitapSayisi.AutoSize = true;
            kitapKart.Controls.Add(lblKitapSayisi);

            Label lblKitapAlt = new Label();
            lblKitapAlt.Text = "Read this year";
            lblKitapAlt.Font = Yazi.Mikro;
            lblKitapAlt.ForeColor = Theme.SubText;
            lblKitapAlt.Location = Olcek.P(new Point(65, 28));
            lblKitapAlt.AutoSize = true;
            kitapKart.Controls.Add(lblKitapAlt);

            // Film istatistiği
            Panel filmKart = new Panel();
            filmKart.Location = Olcek.P(new Point(15, 375));
            filmKart.Size = Olcek.P(new Size(220, 60));
            filmKart.BackColor = Theme.Background;
            solPanel.Controls.Add(filmKart);

            Label lblFilmIkon = new Label();
            lblFilmIkon.Text = "🎬";
            lblFilmIkon.Font = Yazi.Ikon;
            lblFilmIkon.Location = Olcek.P(new Point(10, 10));
            lblFilmIkon.AutoSize = true;
            filmKart.Controls.Add(lblFilmIkon);

            lblFilmSayisi = new Label();
            lblFilmSayisi.Text = "0 Movies & Shows";
            lblFilmSayisi.Font = Yazi.TarihKucuk;
            lblFilmSayisi.ForeColor = Theme.Text;
            lblFilmSayisi.Location = Olcek.P(new Point(65, 8));
            lblFilmSayisi.AutoSize = true;
            filmKart.Controls.Add(lblFilmSayisi);

            Label lblFilmAlt = new Label();
            lblFilmAlt.Text = "Watched this year";
            lblFilmAlt.Font = Yazi.Mikro;
            lblFilmAlt.ForeColor = Theme.SubText;
            lblFilmAlt.Location = Olcek.P(new Point(65, 28));
            lblFilmAlt.AutoSize = true;
            filmKart.Controls.Add(lblFilmAlt);

            // ── VERİ ─────────────────────────────────
            Panel cizgi3 = new Panel();
            cizgi3.Location = Olcek.P(new Point(15, 450));
            cizgi3.Size = Olcek.P(new Size(220, 1));
            cizgi3.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi3);

            Label lblVeriBaslik = new Label();
            lblVeriBaslik.Text = "DATA";
            lblVeriBaslik.Font = Yazi.Etiket;
            lblVeriBaslik.ForeColor = Theme.SubText;
            lblVeriBaslik.Location = Olcek.P(new Point(15, 465));
            lblVeriBaslik.AutoSize = true;
            solPanel.Controls.Add(lblVeriBaslik);

            solPanel.Controls.Add(VeriButonu("Back up…", 15, BtnYedekle_Click));
            solPanel.Controls.Add(VeriButonu("Restore…", 130, BtnGeriYukle_Click));

            Label lblVeriAlt = new Label();
            lblVeriAlt.Text = "A copy is kept automatically\r\nbefore data updates.";
            lblVeriAlt.Font = Yazi.Mikro;
            lblVeriAlt.ForeColor = Theme.SubText;
            lblVeriAlt.Location = Olcek.P(new Point(15, 525));
            lblVeriAlt.AutoSize = true;
            solPanel.Controls.Add(lblVeriAlt);
        }

        // x mantıksal piksel; çağıranlar literal veriyor.
        private Button VeriButonu(string yazi, int x, EventHandler tiklama)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = Yazi.Mikro;
            btn.Size = Olcek.P(new Size(105, 30));
            btn.Location = new Point(Olcek.P(x), Olcek.P(488));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Theme.Accent;
            btn.BackColor = Theme.Background;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            btn.Click += tiklama;
            return btn;
        }

        private void BtnYedekle_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog kutu = new SaveFileDialog())
            {
                kutu.Title = "Back up yApp data";
                kutu.Filter = "yApp backup (*.db)|*.db";
                kutu.FileName = BackupManager.OnerilenDosyaAdi();

                if (kutu.ShowDialog(this) != DialogResult.OK) return;

                if (DatabaseUi.Try(this, "The backup could not be saved.",
                        () => BackupManager.Yedekle(kutu.FileName)))
                {
                    MessageBox.Show(this,
                        "Your data was backed up.\n\n" + kutu.FileName,
                        "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnGeriYukle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog kutu = new OpenFileDialog())
            {
                kutu.Title = "Restore yApp data";
                kutu.Filter = "yApp backup (*.db)|*.db";

                if (kutu.ShowDialog(this) != DialogResult.OK) return;

                DialogResult cevap = MessageBox.Show(this,
                    "Replace your current data with this backup?\n\n"
                    + "Anything saved since the backup will be lost. A copy of "
                    + "the current data is kept in the backups folder.",
                    "Confirm restore",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes) return;

                if (!DatabaseUi.Try(this, "The backup could not be restored.",
                        () => BackupManager.GeriYukle(kutu.FileName)))
                    return;

                // Açık pencereler eski veriyi gösteriyor; temiz başlangıç
                // için uygulama yeniden başlatılıyor.
                MessageBox.Show(this,
                    "Your data was restored.\n\nyApp will restart now.",
                    "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tek örnek kilidi bırakılmazsa yeniden başlayan kopya
                // kendini "zaten çalışıyor" sanıp kapanır.
                Program.KilidiBirak();
                Application.Restart();
            }
        }

        private void BuildSagPanel()
        {
            Kirpma.Temizle(ipucu, sagPanel);

            // ── SEKME BUTONLARI ──────────────────────
            Panel sekmePanel = new Panel();
            sekmePanel.Location = Olcek.P(new Point(0, 0));
            sekmePanel.Size = Olcek.P(new Size(700, 50));
            sekmePanel.BackColor = Theme.Background;
            sagPanel.Controls.Add(sekmePanel);

            Button btnKitaplar = new Button();
            btnKitaplar.Text = "📚  Books";
            btnKitaplar.Font = Yazi.GovdeKalin;
            btnKitaplar.Size = Olcek.P(new Size(150, 40));
            btnKitaplar.Location = Olcek.P(new Point(15, 5));
            btnKitaplar.FlatStyle = FlatStyle.Flat;
            btnKitaplar.FlatAppearance.BorderSize = 0;
            btnKitaplar.BackColor = aktifSekme == "Books"
                ? Theme.Accent : Theme.Background;
            btnKitaplar.ForeColor = aktifSekme == "Books"
                ? Color.White : Theme.Text;
            btnKitaplar.Cursor = Cursors.Hand;
            btnKitaplar.Click += (s, e) =>
            {
                aktifSekme = "Books";
                BuildSagPanel();
                IcerikYukle();
            };
            sekmePanel.Controls.Add(btnKitaplar);

            Button btnFilmler = new Button();
            btnFilmler.Text = "🎬  Movies & Shows";
            btnFilmler.Font = Yazi.GovdeKalin;
            btnFilmler.Size = Olcek.P(new Size(180, 40));
            btnFilmler.Location = Olcek.P(new Point(170, 5));
            btnFilmler.FlatStyle = FlatStyle.Flat;
            btnFilmler.FlatAppearance.BorderSize = 0;
            btnFilmler.BackColor = aktifSekme == "Movies"
                ? Theme.Accent : Theme.Background;
            btnFilmler.ForeColor = aktifSekme == "Movies"
                ? Color.White : Theme.Text;
            btnFilmler.Cursor = Cursors.Hand;
            btnFilmler.Click += (s, e) =>
            {
                aktifSekme = "Movies";
                BuildSagPanel();
                IcerikYukle();
            };
            sekmePanel.Controls.Add(btnFilmler);

            // Ekle butonu
            Button btnEkle = new Button();
            btnEkle.Text = aktifSekme == "Books"
                ? "+ Add Book" : "+ Add Movie";
            btnEkle.Font = Yazi.KucukKalin;
            btnEkle.Size = Olcek.P(new Size(120, 34));
            btnEkle.Location = Olcek.P(new Point(560, 8));
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.BackColor = Theme.Header;
            btnEkle.ForeColor = Color.White;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Click += BtnEkle_Click;
            sekmePanel.Controls.Add(btnEkle);

            // Ayırıcı
            Panel sekmeCizgi = new Panel();
            sekmeCizgi.Location = Olcek.P(new Point(0, 50));
            sekmeCizgi.Size = Olcek.P(new Size(700, 1));
            sekmeCizgi.BackColor = Theme.Border;
            sagPanel.Controls.Add(sekmeCizgi);

            // İçerik paneli
            icerikPanel = new Panel();
            icerikPanel.Location = Olcek.P(new Point(0, 55));
            icerikPanel.Size = Olcek.P(new Size(700, 565));
            icerikPanel.BackColor = Theme.Background;
            icerikPanel.AutoScroll = true;
            sagPanel.Controls.Add(icerikPanel);
        }

        private void IcerikYukle()
        {
            if (icerikPanel == null) return;
            Kirpma.Temizle(ipucu, icerikPanel);

            // Kitaplar ve filmler tek blokta okunur; hem sekme içeriği hem de
            // istatistikler aynı listelerden beslenir. Önceden kitaplar iki kez
            // okunuyor, okuma hatası da yakalanmıyordu.
            List<BookItem> kitaplar = null;
            List<MovieItem> filmler = null;

            bool okundu = DatabaseUi.Try(this, "Your library could not be loaded.",
                () =>
                {
                    kitaplar = LibraryService.GetBooks(secilenYil);
                    filmler = LibraryService.GetMovies(secilenYil);
                });

            if (!okundu)
            {
                // "Henüz kitap yok" yazmak yanıltıcı olurdu — kayıtlar yerinde.
                icerikPanel.Controls.Add(OrtaMesaj(
                    "Your library could not be loaded.\nNothing was changed — try again.", 180));

                if (lblKitapSayisi != null) lblKitapSayisi.Text = "— Books";
                if (lblFilmSayisi != null) lblFilmSayisi.Text = "— Movies & Shows";
                return;
            }

            if (aktifSekme == "Books")
                KitaplariYukle(kitaplar);
            else
                FilmleriYukle(filmler);

            // İstatistikler sadece bitirilenleri sayar —
            // "okumak istediklerim" listesi bu sayıya girmemeli.
            int okunanKitap = kitaplar.Count(k => k.Status == LibraryStatus.Completed);
            int izlenenFilm = filmler.Count(f => f.Status == LibraryStatus.Completed);

            if (lblKitapSayisi != null)
                lblKitapSayisi.Text = okunanKitap + " Books";
            if (lblFilmSayisi != null)
                lblFilmSayisi.Text = izlenenFilm + " Movies & Shows";
        }

        // İçerik panelinin ortasında duran bilgi yazısı.
        // solKenar mantıksal piksel; çağıranlar literal veriyor.
        private Label OrtaMesaj(string metin, int solKenar)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Font = Yazi.Giris;
            lbl.ForeColor = Theme.SubText;
            lbl.Location = new Point(Olcek.P(solKenar), Olcek.P(150));
            lbl.AutoSize = true;
            return lbl;
        }

        private void KitaplariYukle(List<BookItem> kitaplar)
        {
            if (kitaplar.Count == 0)
            {
                icerikPanel.Controls.Add(OrtaMesaj(
                    "No books added yet.\nClick '+ Add Book' to get started!", 200));
                return;
            }

            int kartY = Olcek.P(10);
            foreach (BookItem kitap in kitaplar)
                kartY = KartYerlestir(KitapKartiOlustur(kitap), kartY);
        }

        private void FilmleriYukle(List<MovieItem> filmler)
        {
            if (filmler.Count == 0)
            {
                icerikPanel.Controls.Add(OrtaMesaj(
                    "No movies or shows added yet.\nClick '+ Add Movie' to get started!", 180));
                return;
            }

            int kartY = Olcek.P(10);
            foreach (MovieItem film in filmler)
                kartY = KartYerlestir(FilmKartiOlustur(film), kartY);
        }

        // Kartı içerik panelinde sıradaki yere koyar, bir sonrakinin Y'sini döner.
        private int KartYerlestir(Panel kart, int y)
        {
            kart.Location = new Point(Olcek.P(10), y);
            icerikPanel.Controls.Add(kart);
            return y + kart.Height + Olcek.P(8);
        }

        // ── KÜTÜPHANE KARTLARI ───────────────────────────────────
        //
        // Kitap ve film kartları aynı iskeleti paylaşıyor: ölçüler, kenarlık,
        // başlık, yıldız satırı, durum ve puan kutuları, sil düğmesi. İkisi
        // ayrı ayrı yazılmıştı ve 130 satırın tamamı birbirinin kopyasıydı;
        // aradaki gerçek fark bu tanımda toplanıyor.
        private class KartTanimi
        {
            public string Baslik;
            public string AltSatir;       // kitapta yazar, filmde tür
            public int Puan;
            public string Durum;
            public string[] Durumlar;
            public Color SeritRengi;
            public string Ikon;           // null ise kartta ikon yok
            public string SilmeSorusu;
            public string SilmeHatasi;
            public Action<string> DurumKaydet;
            public Action<int> PuanKaydet;
            public Action Sil;
        }

        private Panel KitapKartiOlustur(BookItem kitap)
        {
            KartTanimi tanim = new KartTanimi();
            tanim.Baslik = kitap.Title;
            tanim.AltSatir = string.IsNullOrEmpty(kitap.Author)
                ? "Unknown Author" : kitap.Author;
            tanim.Puan = kitap.Rating;
            tanim.Durum = kitap.Status;
            tanim.Durumlar = LibraryStatus.Books;
            tanim.SeritRengi = Theme.Accent;
            tanim.Ikon = null;
            tanim.SilmeSorusu = "Delete this book?";
            tanim.SilmeHatasi = "The book could not be deleted.";
            tanim.DurumKaydet = durum => LibraryService.UpdateBookStatus(kitap.Id, durum);
            tanim.PuanKaydet = puan => LibraryService.UpdateBookRating(kitap.Id, puan);
            tanim.Sil = () => LibraryService.DeleteBook(kitap.Id);

            return KartOlustur(tanim);
        }

        private Panel FilmKartiOlustur(MovieItem film)
        {
            KartTanimi tanim = new KartTanimi();
            tanim.Baslik = film.Title;
            tanim.AltSatir = film.Type;
            tanim.Puan = film.Rating;
            tanim.Durum = film.Status;
            tanim.Durumlar = LibraryStatus.Movies;
            tanim.SeritRengi = Theme.Header;
            tanim.Ikon = film.Type == "Movie" ? "🎬" : "📺";
            tanim.SilmeSorusu = "Delete this entry?";
            tanim.SilmeHatasi = "The entry could not be deleted.";
            tanim.DurumKaydet = durum => LibraryService.UpdateMovieStatus(film.Id, durum);
            tanim.PuanKaydet = puan => LibraryService.UpdateMovieRating(film.Id, puan);
            tanim.Sil = () => LibraryService.DeleteMovie(film.Id);

            return KartOlustur(tanim);
        }

        private Panel KartOlustur(KartTanimi tanim)
        {
            Panel kart = new Panel();
            kart.Size = Olcek.P(new Size(660, 80));
            kart.BackColor = Theme.Card;

            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol şerit
            Panel solSerit = new Panel();
            solSerit.Size = Olcek.P(new Size(4, 80));
            solSerit.Location = Olcek.P(new Point(0, 0));
            solSerit.BackColor = tanim.SeritRengi;
            kart.Controls.Add(solSerit);

            // İkon varsa metinler sağa kayıyor, başlık da o kadar daralıyor.
            int metinX = Olcek.P(15);
            int baslikGenisligi = Olcek.P(350);

            if (tanim.Ikon != null)
            {
                Label lblIkon = new Label();
                lblIkon.Text = tanim.Ikon;
                lblIkon.Font = Yazi.Ikon;
                lblIkon.Location = Olcek.P(new Point(10, 8));
                lblIkon.AutoSize = true;
                kart.Controls.Add(lblIkon);

                metinX = Olcek.P(50);
                baslikGenisligi = Olcek.P(320);
            }

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = tanim.Baslik;
            lblBaslik.Font = Yazi.TarihKucuk;
            lblBaslik.ForeColor = Theme.Text;
            lblBaslik.Location = new Point(metinX, Olcek.P(8));
            lblBaslik.Size = new Size(baslikGenisligi, Olcek.P(22));
            // Uzun kitap/film adı bu kutuya sığmıyordu ve sessizce
            // kesiliyordu (ölçüldü: 57 harflik bir ad 492px, kutu 350px).
            Kirpma.Isaretle(ipucu, lblBaslik, tanim.Baslik);
            kart.Controls.Add(lblBaslik);

            // Alt satır: yazar ya da tür
            Label lblAlt = new Label();
            lblAlt.Text = tanim.AltSatir;
            lblAlt.Font = Yazi.Kucuk;
            lblAlt.ForeColor = Theme.SubText;
            lblAlt.Location = new Point(metinX, Olcek.P(32));
            lblAlt.AutoSize = true;
            kart.Controls.Add(lblAlt);

            // Yıldız puanı
            Label lblYildiz = new Label();
            lblYildiz.Text = YildizOlustur(tanim.Puan);
            lblYildiz.Font = Yazi.Govde;
            lblYildiz.ForeColor = Theme.Star;
            lblYildiz.Location = new Point(metinX, Olcek.P(52));
            lblYildiz.AutoSize = true;
            kart.Controls.Add(lblYildiz);

            // Durum kutusu
            ComboBox cmbDurum = new ComboBox();
            cmbDurum.Font = Yazi.Mikro;
            cmbDurum.Size = Olcek.P(new Size(130, 24));
            cmbDurum.Location = Olcek.P(new Point(390, 15));
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Items.AddRange(tanim.Durumlar);
            cmbDurum.SelectedItem = tanim.Durum;
            cmbDurum.BackColor = Color.White;
            cmbDurum.SelectedIndexChanged += (s, e) =>
            {
                DatabaseUi.Try(this, "The change could not be saved.",
                    () => tanim.DurumKaydet(cmbDurum.SelectedItem.ToString()));
            };
            kart.Controls.Add(cmbDurum);

            // Puan kutusu
            ComboBox cmbPuan = new ComboBox();
            cmbPuan.Font = Yazi.Mikro;
            cmbPuan.Size = Olcek.P(new Size(70, 24));
            cmbPuan.Location = Olcek.P(new Point(390, 48));
            cmbPuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPuan.Items.AddRange(new object[]
                { "☆ 0", "★ 1", "★ 2", "★ 3", "★ 4", "★ 5" });
            cmbPuan.SelectedIndex = tanim.Puan;
            cmbPuan.SelectedIndexChanged += (s, e) =>
            {
                if (DatabaseUi.Try(this, "The rating could not be saved.",
                        () => tanim.PuanKaydet(cmbPuan.SelectedIndex)))
                    lblYildiz.Text = YildizOlustur(cmbPuan.SelectedIndex);
            };
            kart.Controls.Add(cmbPuan);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = Yazi.Kucuk;
            btnSil.Size = Olcek.P(new Size(30, 30));
            btnSil.Location = Olcek.P(new Point(620, 25));
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Theme.Danger;
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    tanim.SilmeSorusu, "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes
                    && DatabaseUi.Try(this, tanim.SilmeHatasi, tanim.Sil))
                {
                    IcerikYukle();
                }
            };
            kart.Controls.Add(btnSil);

            return kart;
        }
        private string YildizOlustur(int rating)
        {
            string yildiz = "";
            for (int i = 0; i < 5; i++)
                yildiz += i < rating ? "★" : "☆";
            return yildiz;
        }

        private void YilGuncelle()
        {
            // Yıl labelını güncelle
            foreach (Control ctrl in solPanel.Controls)
                foreach (Control alt in ctrl.Controls)
                    if (alt.Name == "lblYil")
                        alt.Text = secilenYil.ToString();

            IcerikYukle();
        }

        private void ProfilYukle()
        {
            // Ad okunamazsa varsayılan başlık kalır, form yine açılır.
            string[] profil = null;
            DatabaseUi.Try(this, "Your profile could not be loaded.",
                () => profil = LibraryService.GetProfile());

            if (lblIsim != null)
            {
                string isim = profil == null ? "" : profil[0] + " " + profil[1];
                lblIsim.Text = isim.Trim() == "" ? "Your Name" : isim.Trim();

                // Kutu 230px; uzun ad buraya sığmıyor ve sessizce
                // kesiliyordu (ölçüldü: 23+22 harflik bir ad 472px).
                Kirpma.Isaretle(ipucu, lblIsim, lblIsim.Text);
            }
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            using (ProfileEditForm form = new ProfileEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ProfilYukle();
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (aktifSekme == "Books")
            {
                using (AddBookForm form = new AddBookForm(secilenYil))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        IcerikYukle();
                }
            }
            else
            {
                using (AddMovieForm form = new AddMovieForm(secilenYil))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        IcerikYukle();
                }
            }
        }

    }
}
