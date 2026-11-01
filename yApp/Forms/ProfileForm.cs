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

        public ProfileForm()
        {
            InitializeComponent();
            BuildUI();
            ProfilYukle();
            IcerikYukle();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Profile";
            this.Size = new Size(950, 680);
            this.MinimumSize = new Size(950, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 55;
            headerPanel.BackColor = Theme.Header;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "My Profile";
            lblHeader.Font = new Font("Trebuchet MS", 15, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 13);
            headerPanel.Controls.Add(lblHeader);

            // ── SOL PANEL ────────────────────────────
            solPanel = new Panel();
            solPanel.Location = new Point(0, 55);
            solPanel.Size = new Size(250, 625);
            solPanel.BackColor = Theme.Card;
            this.Controls.Add(solPanel);

            BuildSolPanel();

            // ── SAĞ PANEL ────────────────────────────
            sagPanel = new Panel();
            sagPanel.Location = new Point(250, 55);
            sagPanel.Size = new Size(700, 625);
            sagPanel.BackColor = Theme.Background;
            this.Controls.Add(sagPanel);

            BuildSagPanel();

            this.ResumeLayout();
        }

        private void BuildSolPanel()
        {
            solPanel.Controls.Clear();

            // Profil ikonu
            Panel profilIkon = new Panel();
            profilIkon.Size = new Size(80, 80);
            profilIkon.Location = new Point(85, 25);
            profilIkon.BackColor = Theme.Header;
            GraphicsPath dairePath = new GraphicsPath();
            dairePath.AddEllipse(0, 0, 80, 80);
            profilIkon.Region = new Region(dairePath);
            solPanel.Controls.Add(profilIkon);

            profilIkon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Theme.Header))
                    e.Graphics.FillEllipse(brush, 0, 0, 79, 79);
                using (SolidBrush tb = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString("👤",
                        new Font("Segoe UI", 28), tb,
                        new Rectangle(0, 0, 80, 80), sf);
                }
            };

            // İsim label
            lblIsim = new Label();
            lblIsim.Text = "Your Name";
            lblIsim.Font = new Font("Georgia", 12, FontStyle.Bold);
            lblIsim.ForeColor = Theme.Text;
            lblIsim.Size = new Size(230, 25);
            lblIsim.Location = new Point(10, 115);
            lblIsim.TextAlign = ContentAlignment.MiddleCenter;
            solPanel.Controls.Add(lblIsim);

            // Profil düzenle butonu
            Button btnDuzenle = new Button();
            btnDuzenle.Text = "Edit Profile";
            btnDuzenle.Font = new Font("Segoe UI", 8);
            btnDuzenle.Size = new Size(100, 28);
            btnDuzenle.Location = new Point(75, 145);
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
            cizgi1.Location = new Point(15, 185);
            cizgi1.Size = new Size(220, 1);
            cizgi1.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi1);

            // Yıl seçici
            Label lblYilBaslik = new Label();
            lblYilBaslik.Text = "YEAR";
            lblYilBaslik.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblYilBaslik.ForeColor = Theme.SubText;
            lblYilBaslik.Location = new Point(15, 200);
            lblYilBaslik.AutoSize = true;
            solPanel.Controls.Add(lblYilBaslik);

            Panel pillYil = new Panel();
            pillYil.Size = new Size(220, 36);
            pillYil.Location = new Point(15, 218);
            pillYil.BackColor = Theme.Background;
            solPanel.Controls.Add(pillYil);

            pillYil.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                GraphicsPath path = new GraphicsPath();
                int r = 18;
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
            };

            Button btnOncekiYil = new Button();
            btnOncekiYil.Text = "‹";
            btnOncekiYil.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnOncekiYil.Size = new Size(36, 36);
            btnOncekiYil.Location = new Point(0, 0);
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
            lblYil.Font = new Font("Georgia", 11, FontStyle.Bold);
            lblYil.ForeColor = Theme.Text;
            lblYil.Size = new Size(148, 36);
            lblYil.Location = new Point(36, 0);
            lblYil.TextAlign = ContentAlignment.MiddleCenter;
            pillYil.Controls.Add(lblYil);

            Button btnSonrakiYil = new Button();
            btnSonrakiYil.Text = "›";
            btnSonrakiYil.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSonrakiYil.Size = new Size(36, 36);
            btnSonrakiYil.Location = new Point(184, 0);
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
            cizgi2.Location = new Point(15, 270);
            cizgi2.Size = new Size(220, 1);
            cizgi2.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi2);

            // İstatistikler
            Label lblIstatBaslik = new Label();
            lblIstatBaslik.Text = "STATISTICS";
            lblIstatBaslik.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblIstatBaslik.ForeColor = Theme.SubText;
            lblIstatBaslik.Location = new Point(15, 285);
            lblIstatBaslik.AutoSize = true;
            solPanel.Controls.Add(lblIstatBaslik);

            // Kitap istatistiği
            Panel kitapKart = new Panel();
            kitapKart.Location = new Point(15, 308);
            kitapKart.Size = new Size(220, 60);
            kitapKart.BackColor = Theme.Background;
            solPanel.Controls.Add(kitapKart);

            Label lblKitapIkon = new Label();
            lblKitapIkon.Text = "📚";
            lblKitapIkon.Font = new Font("Segoe UI", 18);
            lblKitapIkon.Location = new Point(10, 10);
            lblKitapIkon.AutoSize = true;
            kitapKart.Controls.Add(lblKitapIkon);

            lblKitapSayisi = new Label();
            lblKitapSayisi.Text = "0 Books";
            lblKitapSayisi.Font = new Font("Georgia", 10, FontStyle.Bold);
            lblKitapSayisi.ForeColor = Theme.Text;
            lblKitapSayisi.Location = new Point(65, 8);
            lblKitapSayisi.AutoSize = true;
            kitapKart.Controls.Add(lblKitapSayisi);

            Label lblKitapAlt = new Label();
            lblKitapAlt.Text = "Read this year";
            lblKitapAlt.Font = new Font("Segoe UI", 8);
            lblKitapAlt.ForeColor = Theme.SubText;
            lblKitapAlt.Location = new Point(65, 28);
            lblKitapAlt.AutoSize = true;
            kitapKart.Controls.Add(lblKitapAlt);

            // Film istatistiği
            Panel filmKart = new Panel();
            filmKart.Location = new Point(15, 375);
            filmKart.Size = new Size(220, 60);
            filmKart.BackColor = Theme.Background;
            solPanel.Controls.Add(filmKart);

            Label lblFilmIkon = new Label();
            lblFilmIkon.Text = "🎬";
            lblFilmIkon.Font = new Font("Segoe UI", 18);
            lblFilmIkon.Location = new Point(10, 10);
            lblFilmIkon.AutoSize = true;
            filmKart.Controls.Add(lblFilmIkon);

            lblFilmSayisi = new Label();
            lblFilmSayisi.Text = "0 Movies & Shows";
            lblFilmSayisi.Font = new Font("Georgia", 10, FontStyle.Bold);
            lblFilmSayisi.ForeColor = Theme.Text;
            lblFilmSayisi.Location = new Point(65, 8);
            lblFilmSayisi.AutoSize = true;
            filmKart.Controls.Add(lblFilmSayisi);

            Label lblFilmAlt = new Label();
            lblFilmAlt.Text = "Watched this year";
            lblFilmAlt.Font = new Font("Segoe UI", 8);
            lblFilmAlt.ForeColor = Theme.SubText;
            lblFilmAlt.Location = new Point(65, 28);
            lblFilmAlt.AutoSize = true;
            filmKart.Controls.Add(lblFilmAlt);

            // ── VERİ ─────────────────────────────────
            Panel cizgi3 = new Panel();
            cizgi3.Location = new Point(15, 450);
            cizgi3.Size = new Size(220, 1);
            cizgi3.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi3);

            Label lblVeriBaslik = new Label();
            lblVeriBaslik.Text = "DATA";
            lblVeriBaslik.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblVeriBaslik.ForeColor = Theme.SubText;
            lblVeriBaslik.Location = new Point(15, 465);
            lblVeriBaslik.AutoSize = true;
            solPanel.Controls.Add(lblVeriBaslik);

            solPanel.Controls.Add(VeriButonu("Back up…", 15, BtnYedekle_Click));
            solPanel.Controls.Add(VeriButonu("Restore…", 130, BtnGeriYukle_Click));

            Label lblVeriAlt = new Label();
            lblVeriAlt.Text = "A copy is kept automatically\r\nbefore data updates.";
            lblVeriAlt.Font = new Font("Segoe UI", 7);
            lblVeriAlt.ForeColor = Theme.SubText;
            lblVeriAlt.Location = new Point(15, 525);
            lblVeriAlt.AutoSize = true;
            solPanel.Controls.Add(lblVeriAlt);
        }

        private Button VeriButonu(string yazi, int x, EventHandler tiklama)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = new Font("Segoe UI", 8);
            btn.Size = new Size(105, 30);
            btn.Location = new Point(x, 488);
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

                Application.Restart();
            }
        }

        private void BuildSagPanel()
        {
            sagPanel.Controls.Clear();

            // ── SEKME BUTONLARI ──────────────────────
            Panel sekmePanel = new Panel();
            sekmePanel.Location = new Point(0, 0);
            sekmePanel.Size = new Size(700, 50);
            sekmePanel.BackColor = Theme.Background;
            sagPanel.Controls.Add(sekmePanel);

            Button btnKitaplar = new Button();
            btnKitaplar.Text = "📚  Books";
            btnKitaplar.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
            btnKitaplar.Size = new Size(150, 40);
            btnKitaplar.Location = new Point(15, 5);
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
            btnFilmler.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
            btnFilmler.Size = new Size(180, 40);
            btnFilmler.Location = new Point(170, 5);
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
            btnEkle.Font = new Font("Trebuchet MS", 9, FontStyle.Bold);
            btnEkle.Size = new Size(120, 34);
            btnEkle.Location = new Point(560, 8);
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.BackColor = Theme.Header;
            btnEkle.ForeColor = Color.White;
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Click += BtnEkle_Click;
            sekmePanel.Controls.Add(btnEkle);

            // Ayırıcı
            Panel sekmeCizgi = new Panel();
            sekmeCizgi.Location = new Point(0, 50);
            sekmeCizgi.Size = new Size(700, 1);
            sekmeCizgi.BackColor = Theme.Border;
            sagPanel.Controls.Add(sekmeCizgi);

            // İçerik paneli
            icerikPanel = new Panel();
            icerikPanel.Location = new Point(0, 55);
            icerikPanel.Size = new Size(700, 565);
            icerikPanel.BackColor = Theme.Background;
            icerikPanel.AutoScroll = true;
            sagPanel.Controls.Add(icerikPanel);
        }

        private void IcerikYukle()
        {
            if (icerikPanel == null) return;
            icerikPanel.Controls.Clear();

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
        private Label OrtaMesaj(string metin, int solKenar)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Font = new Font("Segoe UI", 11);
            lbl.ForeColor = Theme.SubText;
            lbl.Location = new Point(solKenar, 150);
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

            int kartY = 10;
            foreach (BookItem kitap in kitaplar)
            {
                Panel kart = KitapKartiOlustur(kitap);
                kart.Location = new Point(10, kartY);
                icerikPanel.Controls.Add(kart);
                kartY += kart.Height + 8;
            }
        }

        private Panel KitapKartiOlustur(BookItem kitap)
        {
            Panel kart = new Panel();
            kart.Size = new Size(660, 80);
            kart.BackColor = Theme.Card;

            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol şerit
            Panel solSerit = new Panel();
            solSerit.Size = new Size(4, 80);
            solSerit.Location = new Point(0, 0);
            solSerit.BackColor = Theme.Accent;
            kart.Controls.Add(solSerit);

            // Kitap başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = kitap.Title;
            lblBaslik.Font = new Font("Georgia", 11, FontStyle.Bold);
            lblBaslik.ForeColor = Theme.Text;
            lblBaslik.Location = new Point(15, 8);
            lblBaslik.Size = new Size(350, 22);
            kart.Controls.Add(lblBaslik);

            // Yazar
            Label lblYazar = new Label();
            lblYazar.Text = string.IsNullOrEmpty(kitap.Author)
                ? "Unknown Author" : kitap.Author;
            lblYazar.Font = new Font("Calibri", 9);
            lblYazar.ForeColor = Theme.SubText;
            lblYazar.Location = new Point(15, 32);
            lblYazar.AutoSize = true;
            kart.Controls.Add(lblYazar);

            // Yıldız puanı
            Label lblYildiz = new Label();
            lblYildiz.Text = YildizOlustur(kitap.Rating);
            lblYildiz.Font = new Font("Segoe UI", 10);
            lblYildiz.ForeColor = Theme.Star;
            lblYildiz.Location = new Point(15, 52);
            lblYildiz.AutoSize = true;
            kart.Controls.Add(lblYildiz);

            // Durum ComboBox
            ComboBox cmbDurum = new ComboBox();
            cmbDurum.Font = new Font("Segoe UI", 8);
            cmbDurum.Size = new Size(130, 24);
            cmbDurum.Location = new Point(390, 15);
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Items.AddRange(LibraryStatus.Books);
            cmbDurum.SelectedItem = kitap.Status;
            cmbDurum.BackColor = Color.White;
            cmbDurum.SelectedIndexChanged += (s, e) =>
            {
                DatabaseUi.Try(this, "The change could not be saved.",
                    () => LibraryService.UpdateBookStatus(
                        kitap.Id, cmbDurum.SelectedItem.ToString()));
            };
            kart.Controls.Add(cmbDurum);

            // Puan ComboBox
            ComboBox cmbPuan = new ComboBox();
            cmbPuan.Font = new Font("Segoe UI", 8);
            cmbPuan.Size = new Size(70, 24);
            cmbPuan.Location = new Point(390, 48);
            cmbPuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPuan.Items.AddRange(new object[]
                { "☆ 0", "★ 1", "★ 2", "★ 3", "★ 4", "★ 5" });
            cmbPuan.SelectedIndex = kitap.Rating;
            cmbPuan.SelectedIndexChanged += (s, e) =>
            {
                if (DatabaseUi.Try(this, "The rating could not be saved.",
                        () => LibraryService.UpdateBookRating(
                            kitap.Id, cmbPuan.SelectedIndex)))
                    lblYildiz.Text = YildizOlustur(cmbPuan.SelectedIndex);
            };
            kart.Controls.Add(cmbPuan);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = new Font("Segoe UI", 9);
            btnSil.Size = new Size(30, 30);
            btnSil.Location = new Point(620, 25);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Theme.Danger;
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    "Delete this book?", "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes
                    && DatabaseUi.Try(this, "The book could not be deleted.",
                        () => LibraryService.DeleteBook(kitap.Id)))
                {
                    IcerikYukle();
                }
            };
            kart.Controls.Add(btnSil);

            return kart;
        }

        private void FilmleriYukle(List<MovieItem> filmler)
        {
            if (filmler.Count == 0)
            {
                icerikPanel.Controls.Add(OrtaMesaj(
                    "No movies or shows added yet.\nClick '+ Add Movie' to get started!", 180));
                return;
            }

            int kartY = 10;
            foreach (MovieItem film in filmler)
            {
                Panel kart = FilmKartiOlustur(film);
                kart.Location = new Point(10, kartY);
                icerikPanel.Controls.Add(kart);
                kartY += kart.Height + 8;
            }
        }

        private Panel FilmKartiOlustur(MovieItem film)
        {
            Panel kart = new Panel();
            kart.Size = new Size(660, 80);
            kart.BackColor = Theme.Card;

            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol şerit
            Panel solSerit = new Panel();
            solSerit.Size = new Size(4, 80);
            solSerit.Location = new Point(0, 0);
            solSerit.BackColor = Theme.Header;
            kart.Controls.Add(solSerit);

            // İkon
            Label lblIkon = new Label();
            lblIkon.Text = film.Type == "Movie" ? "🎬" : "📺";
            lblIkon.Font = new Font("Segoe UI", 16);
            lblIkon.Location = new Point(10, 8);
            lblIkon.AutoSize = true;
            kart.Controls.Add(lblIkon);

            // Film başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = film.Title;
            lblBaslik.Font = new Font("Georgia", 11, FontStyle.Bold);
            lblBaslik.ForeColor = Theme.Text;
            lblBaslik.Location = new Point(50, 8);
            lblBaslik.Size = new Size(320, 22);
            kart.Controls.Add(lblBaslik);

            // Tür
            Label lblTur = new Label();
            lblTur.Text = film.Type;
            lblTur.Font = new Font("Calibri", 9);
            lblTur.ForeColor = Theme.SubText;
            lblTur.Location = new Point(50, 32);
            lblTur.AutoSize = true;
            kart.Controls.Add(lblTur);

            // Yıldız
            Label lblYildiz = new Label();
            lblYildiz.Text = YildizOlustur(film.Rating);
            lblYildiz.Font = new Font("Segoe UI", 10);
            lblYildiz.ForeColor = Theme.Star;
            lblYildiz.Location = new Point(50, 52);
            lblYildiz.AutoSize = true;
            kart.Controls.Add(lblYildiz);

            // Durum ComboBox
            ComboBox cmbDurum = new ComboBox();
            cmbDurum.Font = new Font("Segoe UI", 8);
            cmbDurum.Size = new Size(130, 24);
            cmbDurum.Location = new Point(390, 15);
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Items.AddRange(LibraryStatus.Movies);
            cmbDurum.SelectedItem = film.Status;
            cmbDurum.BackColor = Color.White;
            cmbDurum.SelectedIndexChanged += (s, e) =>
            {
                DatabaseUi.Try(this, "The change could not be saved.",
                    () => LibraryService.UpdateMovieStatus(
                        film.Id, cmbDurum.SelectedItem.ToString()));
            };
            kart.Controls.Add(cmbDurum);

            // Puan ComboBox
            ComboBox cmbPuan = new ComboBox();
            cmbPuan.Font = new Font("Segoe UI", 8);
            cmbPuan.Size = new Size(70, 24);
            cmbPuan.Location = new Point(390, 48);
            cmbPuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPuan.Items.AddRange(new object[]
                { "☆ 0", "★ 1", "★ 2", "★ 3", "★ 4", "★ 5" });
            cmbPuan.SelectedIndex = film.Rating;
            cmbPuan.SelectedIndexChanged += (s, e) =>
            {
                if (DatabaseUi.Try(this, "The rating could not be saved.",
                        () => LibraryService.UpdateMovieRating(
                            film.Id, cmbPuan.SelectedIndex)))
                    lblYildiz.Text = YildizOlustur(cmbPuan.SelectedIndex);
            };
            kart.Controls.Add(cmbPuan);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = new Font("Segoe UI", 9);
            btnSil.Size = new Size(30, 30);
            btnSil.Location = new Point(620, 25);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Theme.Danger;
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    "Delete this entry?", "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes
                    && DatabaseUi.Try(this, "The entry could not be deleted.",
                        () => LibraryService.DeleteMovie(film.Id)))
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
