using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    // Pencerenin kurulumu: başlık şeridi, görev tanımı, renk seçimi,
    // gün takvimi ve alt düğmeler.
    //
    // Bütün koordinatlar mantıksal piksel; yardımcılar Olcek.P'yi kendi
    // içinde uyguluyor, çağıranlar literal veriyor.
    public partial class MonthlyTaskForm : Form
    {
        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Monthly Plans";
            FormOlcusu.Uygula(this, 440, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            Baslik();
            GorevTanimi();
            RenkSecimi();
            TakvimBolumu();
            AltButonlar();

            this.ResumeLayout();
        }

        // ── HEADER ŞERİDİ ────────────────────────────────────────

        private void Baslik()
        {
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(60);
            headerPanel.BackColor = Theme.MonthlyHeader;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Monthly Plans";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(80, 15));
            headerPanel.Controls.Add(lblHeader);
        }

        // ── GÖREV TANIMI ─────────────────────────────────────────

        private void GorevTanimi()
        {
            AlanEtiketi("TASK DESCRIPTION", 80);

            txtTitle = new TextBox();
            txtTitle.Font = Yazi.Giris;
            txtTitle.Location = Olcek.P(new Point(25, 98));
            // Kutu 445px'ti: formun iç alanı 440 olduğu için sağdan 30px
            // kesiliyordu. Altındaki inputCizgi 390px — yazının niyeti
            // buydu, kutu da ona hizalandı.
            txtTitle.Size = Olcek.P(new Size(390, 28));
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Background;
            txtTitle.ForeColor = Theme.MonthlyInk;
            this.Controls.Add(txtTitle);

            // Input altı çizgi
            Panel inputCizgi = new Panel();
            inputCizgi.Location = Olcek.P(new Point(25, 128));
            inputCizgi.Size = Olcek.P(new Size(390, 1));
            inputCizgi.BackColor = Theme.MonthlyHeader;
            this.Controls.Add(inputCizgi);
        }

        // ── RENK SEÇİMİ ──────────────────────────────────────────

        private void RenkSecimi()
        {
            AlanEtiketi("SELECT COLOR", 148);

            pnlColorPicker = new Panel();
            pnlColorPicker.Location = Olcek.P(new Point(25, 165));
            pnlColorPicker.Size = Olcek.P(new Size(400, 40));
            pnlColorPicker.BackColor = Theme.Background;
            this.Controls.Add(pnlColorPicker);

            for (int i = 0; i < renkler.Length; i++)
                pnlColorPicker.Controls.Add(RenkDairesi(i));
        }

        // Tek renk dairesi. Seçili olan tik taşıyor; seçim değişince hem
        // eski hem yeni daire yeniden çiziliyor.
        //
        // sira döngü değişkeni değil parametre: kapanışın doğru değeri
        // yakalaması için eskiden ayrı bir kopya (idx) tutuluyordu.
        private Panel RenkDairesi(int sira)
        {
            Panel daire = new Panel();
            daire.Size = Olcek.P(new Size(36, 36));
            daire.Location = new Point(sira * Olcek.P(48), Olcek.P(4));
            daire.BackColor = renkler[sira];
            daire.Cursor = Cursors.Hand;
            daire.Tag = (sira == 0);

            // Yuvarlak daire şekli + tik çizimi
            daire.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Daire çiz
                using (SolidBrush brush = new SolidBrush(daire.BackColor))
                    e.Graphics.FillEllipse(brush, 0, 0,
                        daire.Width - 1, daire.Height - 1);

                // Seçiliyse tik çiz
                if (daire.Tag is bool secili && secili)
                {
                    using (Pen tikPen = new Pen(Color.White, 2.5f))
                    {
                        tikPen.LineJoin = LineJoin.Round;
                        tikPen.StartCap = LineCap.Round;
                        tikPen.EndCap = LineCap.Round;
                        e.Graphics.DrawLines(tikPen, new Point[]
                        {
                            Olcek.P(new Point(8, 18)),
                            Olcek.P(new Point(14, 24)),
                            Olcek.P(new Point(26, 11))
                        });
                    }
                }
            };

            // Önce dikdörtgen bir Region atanıp hemen ardından daire
            // ile eziliyordu; ilki hiç görünmüyordu.
            using (GraphicsPath dairePath = new GraphicsPath())
            {
                dairePath.AddEllipse(0, 0, Olcek.P(35), Olcek.P(35));
                daire.Region = new Region(dairePath);
            }

            daire.Click += (s, e) =>
            {
                if (secilenRenkPanel != null)
                {
                    secilenRenkPanel.Tag = false;
                    secilenRenkPanel.Invalidate();
                }
                daire.Tag = true;
                daire.Invalidate();
                secilenRenkPanel = daire;
                secilenRenk = renkler[sira];

                // Seçili günler yeni rengi hemen göstersin
                if (takvim != null)
                {
                    takvim.SelectedBackColor = secilenRenk;
                    takvim.Build();
                }
            };

            if (sira == 0)
                secilenRenkPanel = daire;

            return daire;
        }

        // ── TAKVİM ───────────────────────────────────────────────

        private void TakvimBolumu()
        {
            AlanEtiketi("SELECT DAYS", 225);

            pnlCalendar = new Panel();
            pnlCalendar.Location = Olcek.P(new Point(30, 242));
            // 445px iç alanın (440) dışına taşıyordu. İçindeki takvim
            // 15 + 7*46 = 337px yer istiyor; 380 hem ona bol bol yetiyor
            // hem de soldaki 30px boşluğu sağda da bırakıyor.
            pnlCalendar.Size = Olcek.P(new Size(380, 290));
            pnlCalendar.BackColor = Theme.Background;
            this.Controls.Add(pnlCalendar);

            BuildCalendar();
        }

        // ── ALT BUTONLAR ─────────────────────────────────────────

        private void AltButonlar()
        {
            Button btnVazgec = new Button();
            btnVazgec.Text = "Cancel";
            btnVazgec.Font = Yazi.Govde;
            btnVazgec.Size = Olcek.P(new Size(100, 38));
            btnVazgec.Location = Olcek.P(new Point(20, 540));
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.FlatAppearance.BorderSize = 0;
            btnVazgec.FlatAppearance.MouseOverBackColor = Theme.CardHover;
            btnVazgec.BackColor = Theme.Background;
            btnVazgec.ForeColor = Theme.MonthlySubText;
            btnVazgec.Cursor = Cursors.Hand;
            btnVazgec.Click += (s, e) => this.Close();
            this.Controls.Add(btnVazgec);

            // Vazgeç altı çizgi
            Panel vazgecCizgi = new Panel();
            vazgecCizgi.Location = Olcek.P(new Point(25, 580));
            vazgecCizgi.Size = Olcek.P(new Size(85, 2));
            vazgecCizgi.BackColor = Theme.MonthlySubText;
            this.Controls.Add(vazgecCizgi);

            btnSave = new RoundedButton();
            btnSave.Text = "Save";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(130, 42));
            btnSave.Location = Olcek.P(new Point(280, 540));
            btnSave.CornerRadius = Olcek.P(20);
            btnSave.BackColor = Theme.MonthlyHeader;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnVazgec;
        }

        // ── KÜÇÜK PARÇA ──────────────────────────────────────────

        // Bölümlerin üstündeki küçük büyük-harfli etiket. Üç yerde
        // birebir aynıydı ve hiçbiri sonradan kullanılmıyor, bu yüzden
        // döndürülmüyor.
        private void AlanEtiketi(string metin, int y)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Font = Yazi.Etiket;
            lbl.ForeColor = Theme.MonthlySubText;
            lbl.Location = Olcek.P(new Point(25, y));
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
        }
    }
}
