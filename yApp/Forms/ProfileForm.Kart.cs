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
    // Kütüphane kartları (kitap ve film) ve yıldız satırı.
    public partial class ProfileForm : Form
    {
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
            kart.BackColor = Theme.Surface;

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
            // Metnin sağ kenarı sabit: durum kutusu Olcek.P(390)'da
            // başlıyor, araya boşluk kalıyor.
            int metinX = Olcek.P(15);
            const int metinSagKenari = 365;

            if (tanim.Ikon != null)
            {
                Label lblIkon = new Label();
                lblIkon.Text = tanim.Ikon;
                lblIkon.Font = Yazi.Ikon;
                lblIkon.Location = Olcek.P(new Point(10, 8));
                lblIkon.AutoSize = true;
                kart.Controls.Add(lblIkon);

                // Metin, ikonun ÖLÇÜLEN sağ kenarından sonra başlıyor.
                // Eskiden sabit Olcek.P(50) yazılıydı, yani ikona 40
                // piksel ayrılmıştı. 18 puntoluk emoji AutoSize ile 47
                // piksel geliyor ve 57'de bitiyor; ikon karta ilk
                // eklendiği için üstte çiziliyor ve kendi zeminiyle
                // başlığın ilk 7 pikselini siliyordu. "Inception"ın I'si
                // tamamen kayboluyor, "Movie"nin M'si yarım görünüyordu.
                // Türetilmiş değer font ya da ölçek değişse de tutar.
                metinX = lblIkon.Left + lblIkon.PreferredWidth + Olcek.P(8);
            }

            int baslikGenisligi = Olcek.P(metinSagKenari) - metinX;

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
    }
}
