using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Önceki/sonraki gezinme hapı: iki okun ve ortadaki etiketin tek
    // bir yuvarlak hatlı kutuda durduğu bileşen.
    //
    // Dört yerde (hafta, ay, yıl, takvim) birbirinden habersiz dört ok
    // çifti vardı: 32x30, 36x36, 26x24 ve bir dördüncüsü; üç ayrı yazı
    // tipi, iki ayrı renk. Hepsi buraya indi.
    //
    // Asıl kazanç görünüm değil. Eski kodda okun yeri elle
    // toplanıyordu ve MainForm'daki hesap yanlıştı:
    //
    //     HaftaOkButonu("›", grupX + 38 + etiketGenisligi + 6)
    //
    // 38 ve 6 ölçekten geçmiyor, etiketGenisligi geçiyordu. Ölçüldü:
    // %125'te sağ okun 4, %150'de 13, %175'te 23 pikseli etiketin
    // altında kalıyordu — etiket düğmeden önce eklendiği için üstte
    // çiziliyor ve oku yiyordu. Burada üç bölmenin yeri tek yerden,
    // aynı birimden türüyor; ayrışmaları mümkün değil.
    //
    // Oklar yazı karakteri değil vektör. "‹" glifi fonta bağlı ve
    // hangi fontun geleceği ölçüm yoluna göre değişiyor (bu depoda
    // bir kez başımıza geldi); çizilen çizginin böyle bir bağı yok ve
    // her ölçekte keskin çıkıyor.
    internal sealed class Gezinme : Panel
    {
        private readonly int okGenisligi;
        private readonly Label etiket;
        private Region mevcutBolge;

        // 0 hiçbiri, -1 sol ok, +1 sağ ok.
        private int uzerinde;

        public event EventHandler Geri;
        public event EventHandler Ileri;

        // Ortadaki etiket. Çağıran adını, yazı tipini ve metnini
        // kendisi veriyor; testler bu etikete adıyla bakıyor.
        public Label Etiket { get { return etiket; } }

        // Ok bölmesinin genişliği (aygıt pikseli). Test etiketin
        // bu bölmelere girmediğini buradan doğrular.
        public int OkGenisligi { get { return okGenisligi; } }

        // Ölçüler MANTIKSAL piksel; burada bir kez çevriliyor.
        public Gezinme(Size metinKutusu, int okGenisligiMantiksal,
            int yukseklikMantiksal)
        {
            okGenisligi = Olcek.P(okGenisligiMantiksal);

            Size kutu = Olcek.P(metinKutusu);
            Size = new Size(okGenisligi * 2 + kutu.Width,
                Olcek.P(yukseklikMantiksal));

            // Varsayılan beyaz: hap çoğunlukla Canvas zemin üzerinde
            // duruyor ve aynı renk olsaydı yalnızca çerçevesi
            // seçilirdi. Beyaz panel üzerine konacaksa çağıran
            // BackColor'ı değiştirir; etiket kendiliğinden uyar.
            BackColor = Theme.Surface;
            Cursor = Cursors.Default;

            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            etiket = new Label();
            etiket.Size = kutu;
            // Dikeyde ortalanıyor: hafta hapında etiket 30, hap 36.
            etiket.Location = new Point(okGenisligi,
                (Height - kutu.Height) / 2);
            etiket.TextAlign = ContentAlignment.MiddleCenter;
            etiket.BackColor = BackColor;
            etiket.ForeColor = Theme.Text;
            Controls.Add(etiket);

            BolgeyiGuncelle();
        }

        // ── ÇİZİM ────────────────────────────────────────────────

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            // Etiket ayrı bir kontrol; hapın zemini değişince
            // onunki de değişmezse ortada başka renkte bir
            // dikdörtgen kalır.
            if (etiket != null) etiket.BackColor = BackColor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle solKutu = new Rectangle(0, 0, okGenisligi, Height);
            Rectangle sagKutu = new Rectangle(Width - okGenisligi, 0,
                okGenisligi, Height);

            if (uzerinde == -1) VurguBoya(e.Graphics, solKutu);
            if (uzerinde == 1) VurguBoya(e.Graphics, sagKutu);

            // Ayraçlar: bölmelerin sınırı belli olsun ama çerçeveye
            // değmesin, yoksa hap üç parçaya bölünmüş gibi durur.
            int payDikey = Height / 4;
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawLine(pen, okGenisligi, payDikey,
                    okGenisligi, Height - payDikey);
                e.Graphics.DrawLine(pen, Width - okGenisligi, payDikey,
                    Width - okGenisligi, Height - payDikey);
            }

            OkCiz(e.Graphics, solKutu, -1);
            OkCiz(e.Graphics, sagKutu, 1);

            Rectangle cerceve = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = KoseliYol(cerceve, Height))
            using (Pen pen = new Pen(Theme.Border, 1))
                e.Graphics.DrawPath(pen, yol);
        }

        private static void VurguBoya(Graphics g, Rectangle kutu)
        {
            using (SolidBrush fircaa = new SolidBrush(Theme.Border))
                g.FillRectangle(fircaa, kutu);
        }

        // yon: -1 sola bakan, +1 sağa bakan.
        private static void OkCiz(Graphics g, Rectangle kutu, int yon)
        {
            // Okun yarı yüksekliği kutunun dörtte biri: hangi ölçekte
            // olursa olsun aynı oranda görünür.
            int yari = Math.Max(Olcek.P(3), kutu.Height / 5);
            int cx = kutu.X + kutu.Width / 2;
            int cy = kutu.Y + kutu.Height / 2;

            // Görsel ağırlık merkezi uca doğru kaydığı için uç yarım
            // piksel geri alınıyor; yoksa ok bölmede sağa yaslı durur.
            int uc = yari / 2;

            // Dış uçlar yönün TERSİNE, sivri uç yönün kendisine
            // bakar: yon = -1 için ‹, yon = +1 için ›.
            Point[] nokta = new Point[]
            {
                new Point(cx - uc * yon, cy - yari),
                new Point(cx + uc * yon, cy),
                new Point(cx - uc * yon, cy + yari)
            };

            using (Pen pen = new Pen(Theme.Accent, Math.Max(1, Olcek.P(2))))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, nokta);
            }
        }

        // ── FARE ─────────────────────────────────────────────────

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            int yeni = 0;
            if (e.X < okGenisligi) yeni = -1;
            else if (e.X >= Width - okGenisligi) yeni = 1;

            if (yeni == uzerinde) return;

            uzerinde = yeni;
            Cursor = yeni == 0 ? Cursors.Default : Cursors.Hand;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (uzerinde == 0) return;

            uzerinde = 0;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            if (e.X < okGenisligi)
            {
                if (Geri != null) Geri(this, EventArgs.Empty);
            }
            else if (e.X >= Width - okGenisligi)
            {
                if (Ileri != null) Ileri(this, EventArgs.Empty);
            }
        }

        // ── BÖLGE ────────────────────────────────────────────────

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            BolgeyiGuncelle();
        }

        private void BolgeyiGuncelle()
        {
            if (Width <= 0 || Height <= 0) return;

            using (GraphicsPath yol = KoseliYol(
                new Rectangle(0, 0, Width, Height), Height))
            {
                Region eski = mevcutBolge;
                mevcutBolge = new Region(yol);
                Region = mevcutBolge;

                if (eski != null) eski.Dispose();
            }
        }

        // Yarıçap yüksekliğin yarısı: uçlar tam yarım daire olur,
        // yani "hap". Ölçek değişse de oran korunur.
        private static GraphicsPath KoseliYol(Rectangle kutu, int yukseklik)
        {
            int c = Math.Max(2, yukseklik);
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(kutu.X, kutu.Y, c, c, 90, 180);
            yol.AddArc(kutu.Right - c, kutu.Y, c, c, 270, 180);
            yol.CloseAllFigures();
            return yol;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && mevcutBolge != null)
            {
                mevcutBolge.Dispose();
                mevcutBolge = null;
            }
            base.Dispose(disposing);
        }
    }
}
