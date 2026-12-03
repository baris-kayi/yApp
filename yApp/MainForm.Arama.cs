using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    // Arama sonuçları görünümü. Arama kutusu boş değilken hafta
    // görünümünün yerine bu çiziliyor (bkz. MainForm.GorunumuCiz).
    public partial class MainForm : Form
    {
        // ── ARAMA SONUÇLARI ──────────────────────────────────────

        private void BuildAramaSonuclari(CultureInfo kultur)
        {
            string terim = aramaMetni.Trim();

            List<yappItem> sonuclar = null;
            bool okundu = DatabaseUi.Try(this, "The search could not be run.",
                () => sonuclar = TaskService.SearchTasks(terim));

            if (!okundu) sonuclar = new List<yappItem>();

            Label lblOzet = new Label();
            lblOzet.Text = sonuclar.Count == 0
                ? "Nothing matches \"" + terim + "\""
                : sonuclar.Count
                  + (sonuclar.Count == 1 ? " match for \"" : " matches for \"")
                  + terim + "\"";
            lblOzet.Font = Yazi.TarihOrta;
            lblOzet.ForeColor = Theme.Text;
            lblOzet.Location = Olcek.P(new Point(12, 4));
            lblOzet.AutoSize = true;
            bodyPanel.Controls.Add(lblOzet);

            Panel liste = new Panel();
            liste.Location = Olcek.P(new Point(10, 36));
            liste.Size = new Size(bodyPanel.Width - Olcek.P(20), bodyPanel.Height - Olcek.P(56));
            liste.AutoScroll = true;
            liste.BackColor = Theme.Background;
            bodyPanel.Controls.Add(liste);

            int y = 0;
            foreach (yappItem gorev in sonuclar)
            {
                Panel satir = AramaSatiri(gorev, kultur,
                    liste.Width - Olcek.P(30));
                satir.Location = new Point(0, y);
                liste.Controls.Add(satir);
                y += satir.Height + Olcek.P(6);
            }
        }

        private Panel AramaSatiri(yappItem gorev, CultureInfo kultur, int genislik)
        {
            Panel kart = new Panel();
            kart.Size = new Size(genislik, Olcek.P(56));
            kart.BackColor = Color.White;

            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            Panel serit = new Panel();
            serit.Size = Olcek.P(new Size(4, 56));
            serit.Location = Olcek.P(new Point(0, 0));
            serit.BackColor = gorev.IsRecurring
                ? Theme.Accent
                : Theme.TaskAccent;
            kart.Controls.Add(serit);

            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = Yazi.GovdeKalin;
            lblBaslik.ForeColor = Theme.Text;
            lblBaslik.Location = Olcek.P(new Point(14, 8));
            lblBaslik.Size = new Size(genislik - Olcek.P(380), Olcek.P(20));
            Kirpma.Isaretle(ipucu, lblBaslik, gorev.Title);
            kart.Controls.Add(lblBaslik);

            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblAciklama = new Label();
                lblAciklama.Text = gorev.Description;
                lblAciklama.Font = Yazi.Kucuk;
                lblAciklama.ForeColor = Theme.TaskSubText;
                lblAciklama.Location = Olcek.P(new Point(14, 30));
                lblAciklama.Size = new Size(genislik - Olcek.P(380), Olcek.P(18));
                kart.Controls.Add(lblAciklama);
            }

            Label lblNe = new Label();
            lblNe.Text = GorevZamani.NeZaman(gorev, kultur);
            lblNe.Font = Yazi.Kucuk;
            lblNe.ForeColor = Theme.SubText;
            lblNe.Size = Olcek.P(new Size(260, 20));
            lblNe.Location = new Point(genislik - Olcek.P(365), Olcek.P(18));
            lblNe.TextAlign = ContentAlignment.MiddleRight;
            kart.Controls.Add(lblNe);

            Button btnGit = new Button();
            btnGit.Text = "Go to week";
            btnGit.Font = Yazi.Etiket;
            btnGit.Size = Olcek.P(new Size(80, 26));
            btnGit.Location = new Point(genislik - Olcek.P(95), Olcek.P(15));
            btnGit.FlatStyle = FlatStyle.Flat;
            btnGit.FlatAppearance.BorderSize = 0;
            btnGit.BackColor = Theme.Accent;
            btnGit.ForeColor = Color.White;
            btnGit.Cursor = Cursors.Hand;
            btnGit.Click += (s, e) =>
            {
                gosterilenHaftaBasi = HaftaBasi(GorevZamani.Gunu(gorev));

                // Kutuyu temizlemek görünümü yeniden çizip bu düğmeyi de
                // yok ediyor; olaydan çıkıldıktan sonra yapılsın.
                BeginInvoke(new Action(() => txtArama.Clear()));
            };
            kart.Controls.Add(btnGit);

            return kart;
        }
    }
}
