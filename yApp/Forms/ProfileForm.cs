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

        // Profil fotoğrafı. Yoksa null kalır ve avatar
        // varsayılan simgeyi çizer.
        private Image profilResmi;
        private Panel profilIkon;

        private Label lblIsim;
        private Label lblKitapSayisi;
        private Label lblFilmSayisi;

        // Kesilen başlıkların tamamını gösteren ipucu. Tek örnek.
        private readonly ToolTip ipucu = new ToolTip();

        public ProfileForm()
        {
            InitializeComponent();
            BuildUI();
            ProfilYukle();
            IcerikYukle();

            this.FormClosed += (s, e) => ipucu.Dispose();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Profile";
            FormOlcusu.Uygula(this, 950, 680);
            // Ana pencereler simge durumuna küçültülebilir. İletişim
            // kutuları (görev/kitap/film ekleme, profil düzenleme)
            // değil: onlar başka bir pencerenin üstünde açılan kısa
            // ömürlü kutular ve Windows'ta da küçültülmezler.
            //
            // FormOlcusu'ndan SONRA yazılıyor: o, pencere ekrana
            // sığmazsa kenarlık biçimini değiştiriyor.
            this.MinimizeBox = true;

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.BackColor = Theme.Canvas;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(55);
            headerPanel.BackColor = Theme.HeaderBar;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "My Profile";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 13));
            headerPanel.Controls.Add(lblHeader);

            // ── SOL PANEL ────────────────────────────
            solPanel = new Panel();
            solPanel.Location = Olcek.P(new Point(0, 55));
            solPanel.Size = Olcek.P(new Size(250, 625));
            solPanel.BackColor = Theme.Surface;
            this.Controls.Add(solPanel);

            BuildSolPanel();

            // ── SAĞ PANEL ────────────────────────────
            sagPanel = new Panel();
            sagPanel.Location = Olcek.P(new Point(250, 55));
            sagPanel.Size = Olcek.P(new Size(700, 625));
            sagPanel.BackColor = Theme.Canvas;
            this.Controls.Add(sagPanel);

            BuildSagPanel();

            this.ResumeLayout();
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

            // Fotoğraf ayrı okunuyor: adın okunması başarısız olsa
            // bile fotoğraf gösterilebilir, tersi de geçerli.
            byte[] ham = null;
            DatabaseUi.Try(this, "Your profile photo could not be loaded.",
                () => ham = LibraryService.GetProfilePhoto());

            // Eski resim önce atılıyor; düzenleme penceresi her
            // kapandığında buradan geçiliyor ve birikirlerdi.
            if (profilResmi != null)
            {
                profilResmi.Dispose();
                profilResmi = null;
            }
            profilResmi = ProfilResmi.Yukle(ham);
            if (profilIkon != null) profilIkon.Invalidate();

            if (lblIsim != null)
            {
                string isim = profil == null ? "" : profil[0] + " " + profil[1];
                lblIsim.Text = isim.Trim() == "" ? "Your Name" : isim.Trim();

                // Kutu 230px; uzun ad buraya sığmıyor ve sessizce
                // kesiliyordu (ölçüldü: 23+22 harflik bir ad 472px).
                Kirpma.Isaretle(ipucu, lblIsim, lblIsim.Text);
            }
        }

        // Resim yerel kaynak tutuyor; pencere kapanınca bırakılmalı.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (profilResmi != null)
            {
                profilResmi.Dispose();
                profilResmi = null;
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

    }
}