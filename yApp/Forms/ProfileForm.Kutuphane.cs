using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using yApp.Database;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    // Sağ panel: kitap/film sekmeleri ve seçilen yılın listesi.
    public partial class ProfileForm : Form
    {
        private void BuildSagPanel()
        {
            Kirpma.Temizle(ipucu, sagPanel);

            // ── SEKME BUTONLARI ──────────────────────
            Panel sekmePanel = new Panel();
            sekmePanel.Location = Olcek.P(new Point(0, 0));
            sekmePanel.Size = Olcek.P(new Size(700, 50));
            sekmePanel.BackColor = Theme.Canvas;
            sagPanel.Controls.Add(sekmePanel);

            Button btnKitaplar = new Button();
            btnKitaplar.Text = "📚  Books";
            btnKitaplar.Font = Yazi.GovdeKalin;
            btnKitaplar.Size = Olcek.P(new Size(150, 40));
            btnKitaplar.Location = Olcek.P(new Point(15, 5));
            btnKitaplar.FlatStyle = FlatStyle.Flat;
            btnKitaplar.FlatAppearance.BorderSize = 0;
            btnKitaplar.BackColor = aktifSekme == "Books"
                ? Theme.Accent : Theme.Canvas;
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
            // "&" kısayol işareti sayılıp yutulmasın; sekme adı bu.
            btnFilmler.UseMnemonic = false;
            btnFilmler.Text = "🎬  Movies & Shows";
            btnFilmler.Font = Yazi.GovdeKalin;
            btnFilmler.Size = Olcek.P(new Size(180, 40));
            btnFilmler.Location = Olcek.P(new Point(170, 5));
            btnFilmler.FlatStyle = FlatStyle.Flat;
            btnFilmler.FlatAppearance.BorderSize = 0;
            btnFilmler.BackColor = aktifSekme == "Movies"
                ? Theme.Accent : Theme.Canvas;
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
            icerikPanel.BackColor = Theme.Canvas;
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
