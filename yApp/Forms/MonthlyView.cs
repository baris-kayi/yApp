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
    public partial class MonthlyView : Form
    {

        private Panel leftPanel;
        private Panel rightPanel;

        private DateTime gosterilenAy = DateTime.Today;

        // Sağ paneldeki hedef satırları. Kaydederken kontrolleri koordinata
        // göre aramak yerine doğrudan bu listeden okunur.
        private class HedefSatiri
        {
            public TextBox Metin;
            public CheckBox Tamamlandi;
        }

        private List<HedefSatiri> hedefSatirlari = new List<HedefSatiri>();
        private string aktifYearMonth;

        // Ayın verisi panelleri kurmadan önce tek blokta okunur: iki ayrı
        // hata penceresi çıkmaz ve hedefler okunamadıysa satırlar hiç
        // kurulmaz — böylece boş satırlar kayıtlı hedeflerin üzerine yazmaz.
        private List<MonthlyTaskItem> aylikGorevler = new List<MonthlyTaskItem>();
        private List<GoalService.GoalItem> aylikHedefler;   // null: okunamadı

        // Kırpılan plan adlarının tamamını gösteren ipucu. Tek örnek.
        private readonly ToolTip ipucu = new ToolTip();

        public MonthlyView()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();

            // Form kapanırken son düzenlemeler kaybolmasın. Kaydedilemezse
            // kullanıcıyı formda kilitlemeden kararı ona bırakıyoruz.
            this.FormClosing += (s, e) =>
            {
                if (HedefleriKaydet(sessiz: true)) return;

                DialogResult cevap = MessageBox.Show(this,
                    "Your monthly goals could not be saved.\n\n"
                    + "Close anyway? Unsaved changes will be lost.",
                    "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap == DialogResult.No) e.Cancel = true;
            };

            this.FormClosed += (s, e) => ipucu.Dispose();
        }

        // Gösterilen ayın görevlerini ve hedeflerini okur. Paneller çizilmeden
        // önce çağrılır; okuma başarısızsa hata bir kez gösterilir.
        private void VeriYukle()
        {
            string yearMonth = gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            List<MonthlyTaskItem> gorevler = null;
            List<GoalService.GoalItem> hedefler = null;

            bool okundu = DatabaseUi.Try(this, "This month could not be loaded.",
                () =>
                {
                    gorevler = MonthlyTaskService.GetMonthlyTasks(yearMonth);
                    hedefler = GoalService.GetGoals(yearMonth);
                });

            aylikGorevler = gorevler ?? new List<MonthlyTaskItem>();
            aylikHedefler = okundu ? hedefler : null;
        }

        // Sol paneli, aylık görevleri yeniden okuyarak çizer.
        //
        // Plan eklendikten/silindikten sonra yalnızca BuildLeftPanel
        // çağrılıyordu; panel elindeki eski listeyle çizildiği için yeni plan
        // görünmüyor, silinen plan ekranda kalıyordu.
        //
        // Hedeflere dokunulmaz: onlar sağ panelde açık duran satırlardan
        // besleniyor, buradan yeniden okumak kullanıcının yazdığını geri alırdı.
        private void SolPaneliYenile()
        {
            List<MonthlyTaskItem> gorevler = null;

            DatabaseUi.Try(this, "This month's plans could not be loaded.",
                () => gorevler = MonthlyTaskService.GetMonthlyTasks(
                    gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture)));

            // Okuma başarısızsa eldeki liste korunur: hata kullanıcıya zaten
            // gösterildi, paneli boşaltmak durumu daha da belirsiz yapardı.
            if (gorevler != null) aylikGorevler = gorevler;

            BuildLeftPanel();
        }

        // Sol ve sağ panel her zaman aynı ayı göstermeli — tek giriş noktası.
        private void AyDegistir(int fark)
        {
            HedefleriKaydet();
            gosterilenAy = gosterilenAy.AddMonths(fark);
            VeriYukle();

            BuildLeftPanel();

            Kirpma.Temizle(ipucu, rightPanel);
            BuildRightPanel();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "yApp — Monthly View";
            FormOlcusu.Uygula(this, 1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── SOL PANEL ────────────────────────────
            leftPanel = new Panel();
            leftPanel.Location = Olcek.P(new Point(0, 0));
            leftPanel.Size = new Size(Olcek.P(520), this.ClientSize.Height);
            leftPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            this.Controls.Add(leftPanel);

            // ── SAĞ PANEL ────────────────────────────
            rightPanel = new Panel();
            rightPanel.Location = Olcek.P(new Point(520, 0));
            rightPanel.Size = new Size(this.ClientSize.Width - Olcek.P(520), this.ClientSize.Height);
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            this.Controls.Add(rightPanel);

            // Ayırıcı çizgi ======= bu kısım silinebilir daha sonra kontrol et çünkü gölge efekti ekledik sağ panelin soluna
            Panel ayirici = new Panel();
            ayirici.Location = Olcek.P(new Point(519, 0));
            ayirici.Size = new Size(Olcek.P(1), this.ClientSize.Height);
            ayirici.BackColor = Theme.MonthlyBorder;
            this.Controls.Add(ayirici);

            this.ResumeLayout();

            VeriYukle();
            BuildLeftPanel();
            BuildRightPanel();
        }

        // Ay gezinme oku. Dört tane var — takvim kartında iki, hedef
        // panelinde iki — ve dördü on iki özelliği birebir aynı yazıyordu.
        // Yalnızca metin, yer, zemin rengi ve yön değişiyor.
        //
        // x ve y mantıksal piksel; çağıranlar literal veriyor.
        private Button AyOku(string yazi, int x, int y, Color zemin, int fark)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = Yazi.Simge;
            btn.Size = Olcek.P(new Size(32, 32));
            btn.Location = Olcek.P(new Point(x, y));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = zemin;
            btn.ForeColor = Theme.MonthlyInk;
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) => AyDegistir(fark);
            return btn;
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            leftPanel.BackColor = Theme.Background;
            rightPanel.BackColor = Theme.NotePaper;
        }
    }

}