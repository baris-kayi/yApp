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
    // Sol panel: profil başlığı, yıl seçici, kitap/film sayıları ve
    // veri düğmeleri.
    public partial class ProfileForm : Form
    {
        private void BuildSolPanel()
        {
            Kirpma.Temizle(ipucu, solPanel);

            ProfilBasligi();

            Ayirici(185);
            BolumBasligi("YEAR", 200);
            YilSecici();

            Ayirici(270);
            BolumBasligi("STATISTICS", 285);
            lblKitapSayisi = IstatistikKarti(308, "📚",
                "0 Books", "Read this year");
            lblFilmSayisi = IstatistikKarti(375, "🎬",
                "0 Movies & Shows", "Watched this year");

            Ayirici(450);
            BolumBasligi("DATA", 465);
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

        // ── SOL PANEL PARÇALARI ──────────────────────────────────
        //
        // Bütün y değerleri mantıksal piksel: solPanel'in yerleşimi
        // yukarıdan aşağı sabit koordinatlarla kurulu ve Olcek.P burada
        // uygulanıyor. Çağıranlar literal veriyor.

        // Avatar, isim ve "Edit Profile" düğmesi.
        private void ProfilBasligi()
        {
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
                // TextRenderer, DrawString değil. GDI+ eksik glif için
                // yedek fonta geçmiyor: "Segoe UI"de emoji olmadığı için
                // 👤 boş kutu (tofu) çiziliyordu. Ölçüldü: aynı yolla iki
                // ayrı emoji aynı 254 pikseli veriyor, yani ikisi de aynı
                // kutu. TextRenderer (GDI/Uniscribe) font bağlama yapar ve
                // glifi bulur — 720 piksel. Kontrollerin kendi metni zaten
                // bu yoldan çiziliyor (Program.cs:
                // SetCompatibleTextRenderingDefault(false)); elle çizim de
                // aynı yolu kullanmalı ki iki yerde aynı görünsün.
                TextRenderer.DrawText(e.Graphics, "👤",
                    Yazi.Avatar,
                    new Rectangle(0, 0, Olcek.P(80), Olcek.P(80)),
                    Color.White,
                    TextFormatFlags.HorizontalCenter
                        | TextFormatFlags.VerticalCenter
                        | TextFormatFlags.NoPrefix);
            };

            lblIsim = new Label();
            lblIsim.Text = "Your Name";
            lblIsim.Font = Yazi.TarihOrta;
            lblIsim.ForeColor = Theme.Text;
            lblIsim.Size = Olcek.P(new Size(230, 25));
            lblIsim.Location = Olcek.P(new Point(10, 115));
            lblIsim.TextAlign = ContentAlignment.MiddleCenter;
            solPanel.Controls.Add(lblIsim);

            Button btnDuzenle = new Button();
            btnDuzenle.Text = "Edit Profile";
            btnDuzenle.Font = Yazi.Mikro;
            btnDuzenle.Size = Olcek.P(new Size(100, 28));
            btnDuzenle.Location = Olcek.P(new Point(75, 145));
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderColor = Theme.Accent;
            btnDuzenle.FlatAppearance.BorderSize = 1;
            btnDuzenle.BackColor = Theme.Canvas;
            btnDuzenle.ForeColor = Theme.Accent;
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Click += BtnDuzenle_Click;
            solPanel.Controls.Add(btnDuzenle);
        }

        // Yuvarlak kutu içinde ‹ yıl › üçlüsü.
        private void YilSecici()
        {
            Panel pillYil = new Panel();
            pillYil.Size = Olcek.P(new Size(220, 36));
            pillYil.Location = Olcek.P(new Point(15, 218));
            pillYil.BackColor = Theme.Canvas;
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

                    using (SolidBrush brush = new SolidBrush(Theme.Canvas))
                        e.Graphics.FillPath(brush, path);
                    using (Pen pen = new Pen(Theme.Border, 1))
                        e.Graphics.DrawPath(pen, path);
                }
            };

            pillYil.Controls.Add(YilOku("‹", 0, -1));

            Label lblYil = new Label();
            lblYil.Name = "lblYil";
            lblYil.Text = secilenYil.ToString();
            lblYil.Font = Yazi.TarihKucuk;
            lblYil.ForeColor = Theme.Text;
            lblYil.Size = Olcek.P(new Size(148, 36));
            lblYil.Location = Olcek.P(new Point(36, 0));
            lblYil.TextAlign = ContentAlignment.MiddleCenter;
            pillYil.Controls.Add(lblYil);

            pillYil.Controls.Add(YilOku("›", 184, 1));
        }

        // Yıl kutusunun iki oku. x mantıksal piksel.
        private Button YilOku(string yazi, int x, int fark)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = Yazi.SimgeKucuk;
            btn.Size = Olcek.P(new Size(36, 36));
            btn.Location = Olcek.P(new Point(x, 0));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) =>
            {
                secilenYil += fark;
                YilGuncelle();
            };
            return btn;
        }

        // Panel genişliğinde ince yatay çizgi. Üç yerde aynıydı.
        private void Ayirici(int y)
        {
            Panel cizgi = new Panel();
            cizgi.Location = Olcek.P(new Point(15, y));
            cizgi.Size = Olcek.P(new Size(220, 1));
            cizgi.BackColor = Theme.Border;
            solPanel.Controls.Add(cizgi);
        }

        // YEAR / STATISTICS / DATA başlıkları. Üçü de aynıydı.
        private void BolumBasligi(string metin, int y)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Font = Yazi.Etiket;
            lbl.ForeColor = Theme.SubText;
            lbl.Location = Olcek.P(new Point(15, y));
            lbl.AutoSize = true;
            solPanel.Controls.Add(lbl);
        }

        // Kitap ve film sayacı kartı. İkisi birebir aynı iskeletti;
        // sayı etiketi döndürülüyor çünkü çağıran onu alanında tutup
        // IcerikYukle'de güncelliyor.
        private Label IstatistikKarti(int y, string ikon, string sayiMetni,
            string altMetin)
        {
            Panel kart = new Panel();
            kart.Location = Olcek.P(new Point(15, y));
            kart.Size = Olcek.P(new Size(220, 60));
            kart.BackColor = Theme.Canvas;
            solPanel.Controls.Add(kart);

            Label lblIkon = new Label();
            lblIkon.Text = ikon;
            lblIkon.Font = Yazi.Ikon;
            lblIkon.Location = Olcek.P(new Point(10, 10));
            lblIkon.AutoSize = true;
            kart.Controls.Add(lblIkon);

            Label lblSayi = new Label();
            // "Movies & Shows" metni geçiyor: UseMnemonic açıkken "&"
            // klavye kısayolu işareti sayılıp yutuluyor ve ekranda
            // "Movies  Shows" kalıyordu. Bu bir menü öğesi değil.
            lblSayi.UseMnemonic = false;
            lblSayi.Text = sayiMetni;
            lblSayi.Font = Yazi.TarihKucuk;
            lblSayi.ForeColor = Theme.Text;
            lblSayi.Location = Olcek.P(new Point(65, 8));
            lblSayi.AutoSize = true;
            kart.Controls.Add(lblSayi);

            Label lblAlt = new Label();
            lblAlt.Text = altMetin;
            lblAlt.Font = Yazi.Mikro;
            lblAlt.ForeColor = Theme.SubText;
            lblAlt.Location = Olcek.P(new Point(65, 28));
            lblAlt.AutoSize = true;
            kart.Controls.Add(lblAlt);

            return lblSayi;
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
            btn.BackColor = Theme.Canvas;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            btn.Click += tiklama;
            return btn;
        }
    }
}
