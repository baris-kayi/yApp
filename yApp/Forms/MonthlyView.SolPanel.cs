using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Database;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    // Sol panel: ay takvimi kartı, aylık planların renkli noktaları ve
    // plan listesi.
    public partial class MonthlyView : Form
    {
        private void BuildLeftPanel()
        {
            Kirpma.Temizle(ipucu, leftPanel);

            DateTime gosterilen = new DateTime(gosterilenAy.Year, gosterilenAy.Month, 1);
            string yearMonth = gosterilen.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            List<MonthlyTaskItem> gorevler = aylikGorevler;

            int kareBoyutu = Olcek.P(70);
            int baslangicX = Olcek.P(5);
            int baslangicY = Olcek.P(40);

            Panel takvimCard = TakvimKarti(gosterilen);
            CalendarPanel takvim = TakvimIzgarasi(takvimCard, gosterilen, gorevler,
                kareBoyutu, baslangicX, baslangicY);

            // ── TAKVİM ALTI ──────────────────────────
            // Ay 4, 5 ya da 6 satır sürebiliyor; kartın yüksekliği ızgara
            // kurulduktan sonra belli oluyor.
            int gunY = baslangicY + Olcek.P(28);
            int takvimAlti = gunY + takvim.RowCount * kareBoyutu + Olcek.P(15);

            // Ayırıcı çizği
            Panel cizgi = new Panel();
            cizgi.Location = new Point(Olcek.P(15), takvimAlti + Olcek.P(20));
            cizgi.Size = new Size(leftPanel.Width - Olcek.P(60), Olcek.P(1));
            cizgi.BackColor = Theme.Border;
            leftPanel.Controls.Add(cizgi);

            // Takvim kartının yüksekliğini değişken aylara göre dinamik ayarla
            takvimCard.Size = new Size(leftPanel.Width - Olcek.P(20), takvimAlti);

            leftPanel.Controls.Add(GorevEkleDugmesi(takvimAlti, yearMonth));

            // ── GÖREV AÇIKLAMALARI ───────────────────
            int aciklamaY = takvimAlti + Olcek.P(75);

            foreach (MonthlyTaskItem gorev in gorevler)
            {
                PlanSatiri(gorev, aciklamaY, yearMonth);
                aciklamaY += Olcek.P(25);
            }
        }

        // ── TAKVİM KARTI ─────────────────────────────────────────

        // Kart, ay başlığı ve iki ay oku. Kartın yüksekliği burada
        // ayarlanmıyor: kaç satır çizildiği ızgara kurulmadan bilinmiyor,
        // çağıran sonradan veriyor.
        private Panel TakvimKarti(DateTime gosterilen)
        {
            Panel takvimCard = new Panel();
            takvimCard.Location = Olcek.P(new Point(13, 15));
            takvimCard.BackColor = Theme.MonthlyCard;
            takvimCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            leftPanel.Controls.Add(takvimCard);

            // Kart gölgesi efekti
            takvimCard.Paint += (s, e) =>
            {
                int radius = Olcek.P(12);
                Rectangle rect = new Rectangle(0, 0,
                    takvimCard.Width - 1, takvimCard.Height - 1);

                // Yol her çizimde yeniden kuruluyor ama atılmıyordu:
                // sonlandırıcıya kalıyordu. Region'ı atmıyoruz, onun
                // sahibi kontrol (ayarlayıcı eskisini kendi atıyor).
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                    path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                    path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                    path.CloseAllFigures();
                    takvimCard.Region = new Region(path);

                    using (Pen pen = new Pen(Theme.Border, 1))
                        e.Graphics.DrawPath(pen, path);
                }
            };

            // ── AY BAŞLIĞI ───────────────────────────
            // Eskiden başlık solda, iki ok sağ üst köşedeydi (x=420
            // ve x=460); aynı işi yapan üç öğenin birbiriyle bağı
            // görünmüyordu. Artık uygulamadaki diğer üç gezinme ile
            // aynı hap.
            Gezinme hap = new Gezinme(new Size(260, 30), 36, 36);
            hap.Location = Olcek.P(new Point(20, 10));
            hap.BackColor = Theme.MonthlyDay;
            hap.Geri += (s, e) => AyDegistir(-1);
            hap.Ileri += (s, e) => AyDegistir(1);

            Label lblAy = hap.Etiket;
            lblAy.Text = gosterilen.ToString("MMMM yyyy", Kultur.Arayuz).ToUpper();
            lblAy.Font = Yazi.AltBaslik;
            lblAy.ForeColor = Theme.MonthlyInk;
            takvimCard.Controls.Add(hap);

            return takvimCard;
        }

        // ── TAKVİM IZGARASI ──────────────────────────────────────

        // kareBoyutu / baslangicX / baslangicY zaten aygıt pikseli
        // (çağıran Olcek.P'den geçirmiş), burada tekrar ölçeklenmemeli.
        private CalendarPanel TakvimIzgarasi(Panel takvimCard, DateTime gosterilen,
            List<MonthlyTaskItem> gorevler, int kareBoyutu, int baslangicX,
            int baslangicY)
        {
            CalendarPanel takvim = new CalendarPanel();
            takvim.Location = new Point(baslangicX, baslangicY);
            takvim.BackColor = Theme.MonthlyCard;
            takvim.Month = gosterilen;
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = Olcek.P(4);
            takvim.DayGridTop = Olcek.P(30);
            takvim.DayHeaders = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            takvim.HeaderHeight = Olcek.P(20);
            takvim.HeaderFont = Yazi.Etiket;
            takvim.HeaderForeColor = Theme.MonthlySubText;
            takvim.DayFont = Yazi.Govde;
            takvim.DayLabelHeight = Olcek.P(24);
            takvim.DayBackColor = Theme.MonthlyDay;
            takvim.DayForeColor = Theme.MonthlyInk;
            takvim.TodayBackColor = Theme.MonthlyToday;
            takvim.SelectionMode = CalendarSelection.None;

            // Her günün altına o güne düşen görevlerin renkli noktaları
            takvim.DayCellCreated += (s, e) => GunNoktalari(e, gorevler);

            takvim.Build();
            takvim.Size = new Size(7 * kareBoyutu,
                takvim.DayGridTop + takvim.RowCount * kareBoyutu);
            takvimCard.Controls.Add(takvim);

            return takvim;
        }

        // Gün hücresinin altındaki renkli noktalar: o güne düşen her plan
        // için bir tane, soldan sağa dizilir.
        private void GunNoktalari(DayCellEventArgs e, List<MonthlyTaskItem> gorevler)
        {
            int noktaX = Olcek.P(4);
            int noktaY = e.Cell.Height - Olcek.P(12);

            foreach (MonthlyTaskItem gorev in gorevler)
            {
                if (!gorev.Days.Contains(e.Day)) continue;

                Panel nokta = new Panel();
                nokta.Size = Olcek.P(new Size(8, 8));
                nokta.Location = new Point(noktaX, noktaY);
                nokta.BackColor = ColorTranslator.FromHtml(gorev.Color);
                using (GraphicsPath noktaPath = new GraphicsPath())
                {
                    noktaPath.AddEllipse(0, 0, Olcek.P(8), Olcek.P(8));
                    nokta.Region = new Region(noktaPath);
                }
                e.Cell.Controls.Add(nokta);
                noktaX += Olcek.P(11);
            }
        }

        // ── TAKVİM ALTI ──────────────────────────────────────────

        // takvimAlti aygıt pikseli: ızgara kurulduktan sonra hesaplanıyor.
        private Button GorevEkleDugmesi(int takvimAlti, string yearMonth)
        {
            Button btn = new Button();
            btn.Text = "+ Add Task";
            btn.Font = Yazi.KucukKalin;
            btn.Size = Olcek.P(new Size(130, 34));
            btn.Location = new Point(Olcek.P(15), takvimAlti + Olcek.P(30));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Theme.ButonBirincil;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) =>
            {
                using (MonthlyTaskForm form = new MonthlyTaskForm(yearMonth))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        SolPaneliYenile();
                    }
                }
            };
            return btn;
        }

        // Takvimin altındaki tek plan satırı: renkli nokta + tıklanabilir ad.
        // y aygıt pikseli (çağıran takvimAlti üzerinden hesaplıyor).
        private void PlanSatiri(MonthlyTaskItem gorev, int y, string yearMonth)
        {
            Panel noktaAciklama = new Panel();
            noktaAciklama.Size = Olcek.P(new Size(12, 12));
            noktaAciklama.Location = new Point(Olcek.P(15), y + Olcek.P(4));
            noktaAciklama.BackColor = ColorTranslator.FromHtml(gorev.Color);
            using (GraphicsPath path2 = new GraphicsPath())
            {
                path2.AddEllipse(0, 0, Olcek.P(12), Olcek.P(12));
                noktaAciklama.Region = new Region(path2);
            }
            leftPanel.Controls.Add(noktaAciklama);

            Label lblGorevAdi = new Label();
            lblGorevAdi.Font = Yazi.Kucuk;
            lblGorevAdi.ForeColor = Theme.MonthlyInk;
            lblGorevAdi.Location = new Point(Olcek.P(33), y);
            lblGorevAdi.AutoSize = true;
            lblGorevAdi.Cursor = Cursors.Hand;

            // AutoSize olduğu için uzun başlık kesilmiyor, büyüyüp
            // panelin dışına taşıyor. Ölçüldü: 79 harflik bir başlıkta
            // sağ kenar 470px, panel 520px — payı 50px. Kutuyu
            // sabitlemek yerine metin kısaltılıyor; etiket tıklanabilir
            // (sağ tık menüsü) ve sabit geniş bir kutu boş alana
            // tıklayınca da menüyü açardı.
            //
            // 33 etiketin sol kenarı, 12 sağdaki pay — ikisi de mantıksal
            // piksel. Ölçekten geçmiyorlardı, yani %150'de bütçe 23px
            // fazla çıkıyor ve ad panelin dışına taşıyordu.
            Kirpma.MetniSigdir(ipucu, lblGorevAdi, gorev.Title,
                leftPanel.Width - Olcek.P(33) - Olcek.P(12));

            ContextMenuStrip menu = PlanMenusu(gorev, yearMonth);

            lblGorevAdi.Click += (s, e) =>
            {
                menu.Show(lblGorevAdi, new Point(0, lblGorevAdi.Height));
            };

            leftPanel.Controls.Add(lblGorevAdi);
        }

        // Plan adına sol tıklayınca açılan menü: düzenle / sil.
        private ContextMenuStrip PlanMenusu(MonthlyTaskItem gorev, string yearMonth)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem btnDuzenle = new ToolStripMenuItem();
            btnDuzenle.Text = "✏ Edit";
            btnDuzenle.Click += (s, e) =>
            {
                using (MonthlyTaskForm form = new MonthlyTaskForm(yearMonth, gorev))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        SolPaneliYenile();
                    }
                }
            };

            ToolStripMenuItem btnSil = new ToolStripMenuItem();
            btnSil.Text = "🗑 Delete";
            btnSil.ForeColor = Theme.Danger;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    "Delete \"" + gorev.Title + "\"?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes
                    && DatabaseUi.Try(this, "The plan could not be deleted.",
                        () => MonthlyTaskService.DeleteMonthlyTask(gorev.Id)))
                {
                    SolPaneliYenile();
                }
            };

            menu.Items.Add(btnDuzenle);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(btnSil);

            return menu;
        }
    }
}
