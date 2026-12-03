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
    // Hafta görünümü: yedi gün kolonu, hafta gezinme çubuğu ve
    // ilerleme çubuğu. Gövde panelini MainForm.GorunumuCiz çağırıyor.
    public partial class MainForm : Form
    {
        // Yedi gün adı sabit İngilizce: arayüzün tamamı İngilizce ve
        // gün adları Windows yereliyle değişmemeli.
        private static readonly string[] GunIsimleri = { "Monday", "Tuesday",
            "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        private void BuildWeekView(CultureInfo enUs)
        {
            DateTime bugun = DateTime.Today;
            DateTime haftaBaslangic = gosterilenHaftaBasi;

            int kolonGenisligi = (bodyPanel.Width - Olcek.P(30)) / 7;

            // Yedi günün görevleri tek blokta okunur. Gün gün okunsaydı
            // veritabanı okunamadığında kullanıcı yedi ayrı hata penceresiyle
            // karşılaşırdı; ayrıca hatada hafta boş ama düzgün çizilir.
            List<yappItem>[] gunlukGorevler = new List<yappItem>[7];
            bool gorevlerOkundu = DatabaseUi.Try(this, "Your tasks could not be loaded.",
                () =>
                {
                    for (int g = 0; g < 7; g++)
                        gunlukGorevler[g] = TaskService.GetTasksByDay(haftaBaslangic.AddDays(g));
                });

            if (!gorevlerOkundu)
            {
                for (int g = 0; g < 7; g++)
                    gunlukGorevler[g] = new List<yappItem>();
            }

            // Haftanın ilerlemesi okunan listeden sayılıyor; ek sorgu yok.
            // Tekrarlayan görev haftada kaç güne düşüyorsa o kadar sayılır:
            // ölçülen şey o haftanın iş yükü.
            int haftaToplam = 0;
            int haftaBiten = 0;
            for (int g = 0; g < 7; g++)
            {
                haftaToplam += gunlukGorevler[g].Count;
                foreach (yappItem gorev in gunlukGorevler[g])
                    if (gorev.IsCompleted) haftaBiten++;
            }

            BuildWeekNav(haftaBaslangic, enUs, haftaBiten, haftaToplam);

            for (int i = 0; i < 7; i++)
            {
                DateTime gun = haftaBaslangic.AddDays(i);
                GunKolonu(i, gun, gunlukGorevler[i], kolonGenisligi,
                    gun.Date == bugun.Date, enUs);
            }
        }

        // ── GÜN KOLONU ───────────────────────────────────────────

        // sira: 0 = pazartesi.
        // kolonGenisligi çalışma anında gövde panelinden hesaplanıyor, yani
        // ZATEN aygıt pikseli — ölçekten geçirilmemeli.
        private void GunKolonu(int sira, DateTime gun, List<yappItem> gunGorevleri,
            int kolonGenisligi, bool bugunMu, CultureInfo kultur)
        {
            Panel gunPanel = new Panel();
            gunPanel.Location = new Point(sira * kolonGenisligi + Olcek.P(10), 0);
            gunPanel.Size = new Size(kolonGenisligi - Olcek.P(5),
                bodyPanel.Height - Olcek.P(20));
            gunPanel.BackColor = bugunMu
                ? Theme.TodayColumn
                : Color.White;
            gunPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            // Kolon sağ kenarı ayırıcı çizgi
            gunPanel.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawLine(pen,
                        gunPanel.Width - 1, 0,
                        gunPanel.Width - 1, gunPanel.Height);
            };

            bodyPanel.Controls.Add(gunPanel);

            GunBasligi(gunPanel, sira, gun, gunGorevleri, kolonGenisligi,
                bugunMu, kultur);
            GunGorevleri(gunPanel, gun, gunGorevleri, kolonGenisligi);
        }

        // Kolonun üstündeki 60px'lik şerit: gün adı, tarih, bugün rozeti ve
        // günün sayacı.
        private void GunBasligi(Panel gunPanel, int sira, DateTime gun,
            List<yappItem> gunGorevleri, int kolonGenisligi, bool bugunMu,
            CultureInfo kultur)
        {
            Panel baslikPanel = new Panel();
            baslikPanel.Dock = DockStyle.Top;
            baslikPanel.Height = Olcek.P(60);
            baslikPanel.BackColor = bugunMu
                ? Theme.Accent
                : Theme.DayHeader;
            gunPanel.Controls.Add(baslikPanel);

            // Gün adı
            Label lblGunAdi = new Label();
            lblGunAdi.Text = GunIsimleri[sira];
            lblGunAdi.Font = Yazi.GovdeKalin;
            lblGunAdi.ForeColor = bugunMu
                ? Color.White
                : Theme.TaskSubText;
            lblGunAdi.Location = Olcek.P(new Point(8, 8));
            lblGunAdi.AutoSize = true;
            baslikPanel.Controls.Add(lblGunAdi);

            // Tarih
            Label lblTarih = new Label();
            lblTarih.Text = gun.ToString("dd MMM", kultur);
            lblTarih.Font = Yazi.Tarih;
            lblTarih.ForeColor = bugunMu
                ? Color.White
                : Theme.DayHeaderText;
            lblTarih.Location = Olcek.P(new Point(8, 26));
            lblTarih.AutoSize = true;
            baslikPanel.Controls.Add(lblTarih);

            // Bugün rozeti
            if (bugunMu)
            {
                Label lblBugun = new Label();
                lblBugun.Text = "TODAY";
                lblBugun.Font = Yazi.Etiket;
                lblBugun.ForeColor = Color.White;
                lblBugun.BackColor = Theme.TodayBadge;
                lblBugun.AutoSize = true;
                lblBugun.Location = new Point(kolonGenisligi - Olcek.P(70), Olcek.P(8));
                lblBugun.Padding = new Padding(
                    Olcek.P(4), Olcek.P(2), Olcek.P(4), Olcek.P(2));
                baslikPanel.Controls.Add(lblBugun);
            }

            // Günün sayacı. Görev yoksa yazılmıyor: boş kolonda "0/0"
            // gürültüden başka bir şey değil.
            int gunToplam = gunGorevleri.Count;
            if (gunToplam > 0)
            {
                int gunBiten = 0;
                foreach (yappItem g in gunGorevleri)
                    if (g.IsCompleted) gunBiten++;

                Label lblSayac = new Label();
                lblSayac.Text = gunBiten + "/" + gunToplam;
                lblSayac.Font = Yazi.Etiket;
                lblSayac.ForeColor = bugunMu
                    ? Color.White
                    : Theme.DayHeaderText;
                lblSayac.Size = Olcek.P(new Size(60, 16));
                lblSayac.Location = new Point(gunPanel.Width - Olcek.P(66), Olcek.P(36));
                lblSayac.TextAlign = ContentAlignment.MiddleRight;
                baslikPanel.Controls.Add(lblSayac);
            }
        }

        // Başlığın altındaki kaydırılabilir görev listesi.
        private void GunGorevleri(Panel gunPanel, DateTime gun,
            List<yappItem> gorevler, int kolonGenisligi)
        {
            Panel gorevlerPanel = new Panel();
            gorevlerPanel.Location = Olcek.P(new Point(0, 65));
            gorevlerPanel.Size = new Size(gunPanel.Width, gunPanel.Height - Olcek.P(65));
            gorevlerPanel.AutoScroll = true;
            gorevlerPanel.BackColor = Color.Transparent;
            gunPanel.Controls.Add(gorevlerPanel);

            int gorevY = Olcek.P(8);

            foreach (yappItem gorev in gorevler)
            {
                // 20 kartın iki yanındaki boşluk; mantıksal piksel.
                // Ölçekten geçmiyordu, yani %150'de kart kolondan
                // 10px geniş çıkıyordu.
                Panel gorevKart = CreateDayTaskCard(gorev, gun,
                    kolonGenisligi - Olcek.P(20));
                gorevKart.Location = new Point(Olcek.P(5), gorevY);
                gorevlerPanel.Controls.Add(gorevKart);
                gorevY += gorevKart.Height + Olcek.P(8);
            }
        }

        // Hafta gezinme çubuğu — gün kolonlarının üstünde durur.
        //
        // Görev takvimden herhangi bir güne eklenebiliyordu ama görünüm her
        // zaman içinde bulunulan haftayı çiziyordu: başka bir haftaya eklenen
        // göreve ulaşmanın yolu yoktu.
        private void BuildWeekNav(DateTime haftaBaslangic, CultureInfo kultur,
            int biten, int toplam)
        {
            // Metin en uzun halinde 215px ("29 Dec - 04 Jan 2027",
            // Georgia 13 Bold); kutu 210px'ti ve her hafta satir atliyordu.
            int etiketGenisligi = Olcek.P(250);
            int grupGenisligi = Olcek.P(32 + 6) + etiketGenisligi
                + Olcek.P(6 + 32);
            int grupX = (navPanel.Width - grupGenisligi) / 2;

            Button btnOnceki = HaftaOkButonu("‹", grupX);
            btnOnceki.Click += (s, e) => HaftaDegistir(-1);

            Label lblHafta = new Label();
            lblHafta.Name = "lblHafta";
            lblHafta.Text = haftaBaslangic.ToString("dd MMM", kultur) + "  –  "
                + haftaBaslangic.AddDays(6).ToString("dd MMM yyyy", kultur);
            lblHafta.Font = Yazi.Tarih;
            lblHafta.ForeColor = Theme.Text;
            lblHafta.Size = new Size(etiketGenisligi, Olcek.P(30));
            lblHafta.Location = new Point(grupX + Olcek.P(38), Olcek.P(3));
            lblHafta.TextAlign = ContentAlignment.MiddleCenter;
            // Kutu 250px. Bu etiket bir kez zaten kırpılmıştı (metin
            // 215px'ti, kutu 210px) ve Windows ölçeği %150 olsa metin
            // 321px'e çıkıp 71px taşıyor. Taşarsa "…" göstersin.
            Kirpma.Isaretle(ipucu, lblHafta, lblHafta.Text);
            NavEkle(lblHafta);

            Button btnSonraki = HaftaOkButonu("›",
                grupX + 38 + etiketGenisligi + 6);
            btnSonraki.Click += (s, e) => HaftaDegistir(1);

            IlerlemeGoster(biten, toplam);

            // "This Week" yalnızca başka bir haftaya bakılırken anlamlı.
            if (haftaBaslangic == HaftaBasi(DateTime.Today)) return;

            Button btnBuHafta = new Button();
            btnBuHafta.Text = "This Week";
            btnBuHafta.Font = Yazi.KucukKalin;
            btnBuHafta.Size = Olcek.P(new Size(100, 30));
            btnBuHafta.Location = new Point(grupX + grupGenisligi + Olcek.P(14), Olcek.P(3));
            btnBuHafta.FlatStyle = FlatStyle.Flat;
            btnBuHafta.FlatAppearance.BorderSize = 0;
            btnBuHafta.BackColor = Theme.Accent;
            btnBuHafta.ForeColor = Color.White;
            btnBuHafta.Cursor = Cursors.Hand;
            btnBuHafta.Click += (s, e) =>
            {
                gosterilenHaftaBasi = HaftaBasi(DateTime.Today);
                GorunumuCiz();
            };
            NavEkle(btnBuHafta);
        }

        // Haftanın sağ ucundaki ilerleme çubuğu. TaskCompletions gün gün
        // tamamlanmayı zaten tutuyordu ama hiçbir yerde gösterilmiyordu.
        private void IlerlemeGoster(int biten, int toplam)
        {
            // Görev yoksa gösterilecek bir ilerleme de yok.
            if (toplam == 0) return;

            int genislik = Olcek.P(160);
            int x = navPanel.Width - genislik;

            Label lblSayi = new Label();
            lblSayi.Text = biten + " of " + toplam + " done";
            lblSayi.Font = Yazi.Mikro;
            lblSayi.ForeColor = Theme.SubText;
            lblSayi.Size = new Size(genislik, Olcek.P(14));
            lblSayi.Location = new Point(x, Olcek.P(3));
            lblSayi.TextAlign = ContentAlignment.MiddleRight;
            // Pencere daralınca sağ kenarı takip etsin.
            lblSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            NavEkle(lblSayi);

            Panel yuva = new Panel();
            yuva.Size = new Size(genislik, Olcek.P(6));
            yuva.Location = new Point(x, Olcek.P(21));
            yuva.BackColor = Theme.TrackBos;
            yuva.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            NavEkle(yuva);

            // Bir görev bile bitmişse çubuk görünsün diye en az 2 piksel.
            int dolu = biten == 0
                ? 0
                : Math.Max(Olcek.P(2), genislik * biten / toplam);

            if (dolu > 0)
            {
                Panel doluParca = new Panel();
                doluParca.Size = new Size(dolu, Olcek.P(6));
                doluParca.Location = Olcek.P(new Point(0, 0));
                doluParca.BackColor = biten == toplam
                    ? Theme.Accent
                    : Theme.TaskAccent;
                yuva.Controls.Add(doluParca);
            }
        }

        private Button HaftaOkButonu(string yazi, int x)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = Yazi.Simge;
            btn.Size = Olcek.P(new Size(32, 30));
            btn.Location = new Point(x, Olcek.P(3));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Theme.ButonSessiz;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            NavEkle(btn);
            return btn;
        }

        // Verilen günün içinde bulunduğu haftanın pazartesisi.
        private static DateTime HaftaBasi(DateTime gun)
        {
            int fark = (int)gun.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            return gun.Date.AddDays(-fark);
        }

        private void HaftaDegistir(int fark)
        {
            gosterilenHaftaBasi = gosterilenHaftaBasi.AddDays(fark * 7);
            GorunumuCiz();
        }
    }
}
