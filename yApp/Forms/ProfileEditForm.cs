using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using System.Drawing.Drawing2D;
using yApp.Services;

namespace yApp.Forms
{
    public partial class ProfileEditForm : Form
    {

        private Panel onizleme;
        private Button btnFotoKaldir;

        // Kaydedilecek PNG baytları. Kaydet'e basılana kadar
        // veritabanına dokunulmuyor; İptal her şeyi geri alıyor.
        private byte[] fotografBaytlari;
        private Image fotografOnizleme;

        // Fotoğraf bu oturumda değiştirildi mi. Değişmediyse
        // kaydederken BLOB'a hiç dokunulmuyor — adını düzeltmek için
        // pencereyi açan biri birkaç yüz KB'ı boşuna yeniden
        // yazmasın.
        private bool fotografDegisti;

        private TextBox txtFirstName;
        private TextBox txtLastName;

        public ProfileEditForm()
        {
            InitializeComponent();
            BuildUI();
            MevcutProfilYukle();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Edit Profile";
            FormOlcusu.Uygula(this, 400, 440);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Canvas;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(50);
            headerPanel.BackColor = Theme.HeaderBar;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Edit Profile";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 12));
            headerPanel.Controls.Add(lblHeader);

            // ── İSİM ─────────────────────────────────
            // FOTOĞRAF
            Label lblFoto = new Label();
            lblFoto.Text = "PHOTO";
            lblFoto.Font = Yazi.Etiket;
            lblFoto.ForeColor = Theme.SubText;
            lblFoto.Location = Olcek.P(new Point(25, 70));
            lblFoto.AutoSize = true;
            this.Controls.Add(lblFoto);

            // Önizleme: seçilen resim profil ekranında daire içinde
            // görüneceği için burada da öyle çiziliyor — köşeleri
            // kırpılan bir fotoğrafın kaydırmadan önce görülmesi için.
            onizleme = new Panel();
            onizleme.Size = Olcek.P(new Size(72, 72));
            onizleme.Location = Olcek.P(new Point(25, 92));
            onizleme.BackColor = Theme.Canvas;
            onizleme.Paint += OnizlemeCiz;
            this.Controls.Add(onizleme);

            Button btnSec = new Button();
            btnSec.Text = "Choose Photo...";
            btnSec.Font = Yazi.Kucuk;
            btnSec.Size = Olcek.P(new Size(130, 32));
            btnSec.Location = Olcek.P(new Point(115, 100));
            btnSec.FlatStyle = FlatStyle.Flat;
            btnSec.FlatAppearance.BorderSize = 1;
            btnSec.FlatAppearance.BorderColor = Theme.Border;
            btnSec.BackColor = Theme.Surface;
            btnSec.ForeColor = Theme.Accent;
            btnSec.Cursor = Cursors.Hand;
            btnSec.Click += BtnFotoSec_Click;
            this.Controls.Add(btnSec);

            btnFotoKaldir = new Button();
            btnFotoKaldir.Text = "Remove";
            btnFotoKaldir.Font = Yazi.Kucuk;
            btnFotoKaldir.Size = Olcek.P(new Size(90, 32));
            btnFotoKaldir.Location = Olcek.P(new Point(255, 100));
            btnFotoKaldir.FlatStyle = FlatStyle.Flat;
            btnFotoKaldir.FlatAppearance.BorderSize = 0;
            btnFotoKaldir.BackColor = Theme.ButonSessiz;
            btnFotoKaldir.ForeColor = Theme.ButonSessizYazi;
            btnFotoKaldir.Cursor = Cursors.Hand;
            btnFotoKaldir.Click += BtnFotoKaldir_Click;
            this.Controls.Add(btnFotoKaldir);

            Label lblFirstSmall = new Label();
            lblFirstSmall.Text = "FIRST NAME";
            lblFirstSmall.Font = Yazi.Etiket;
            lblFirstSmall.ForeColor = Theme.SubText;
            lblFirstSmall.Location = Olcek.P(new Point(25, 190));
            lblFirstSmall.AutoSize = true;
            this.Controls.Add(lblFirstSmall);

            txtFirstName = new TextBox();
            txtFirstName.Font = Yazi.Giris;
            txtFirstName.Location = Olcek.P(new Point(25, 208));
            txtFirstName.Size = Olcek.P(new Size(340, 28));
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.BackColor = Theme.Canvas;
            txtFirstName.ForeColor = Theme.Text;
            this.Controls.Add(txtFirstName);

            Panel firstCizgi = new Panel();
            firstCizgi.Location = Olcek.P(new Point(25, 238));
            firstCizgi.Size = Olcek.P(new Size(340, 1));
            firstCizgi.BackColor = Theme.Accent;
            this.Controls.Add(firstCizgi);

            // ── SOYİSİM ──────────────────────────────
            Label lblLastSmall = new Label();
            lblLastSmall.Text = "LAST NAME";
            lblLastSmall.Font = Yazi.Etiket;
            lblLastSmall.ForeColor = Theme.SubText;
            lblLastSmall.Location = Olcek.P(new Point(25, 255));
            lblLastSmall.AutoSize = true;
            this.Controls.Add(lblLastSmall);

            txtLastName = new TextBox();
            txtLastName.Font = Yazi.Giris;
            txtLastName.Location = Olcek.P(new Point(25, 273));
            txtLastName.Size = Olcek.P(new Size(340, 28));
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.BackColor = Theme.Canvas;
            txtLastName.ForeColor = Theme.Text;
            this.Controls.Add(txtLastName);

            Panel lastCizgi = new Panel();
            lastCizgi.Location = Olcek.P(new Point(25, 303));
            lastCizgi.Size = Olcek.P(new Size(340, 1));
            lastCizgi.BackColor = Theme.Accent;
            this.Controls.Add(lastCizgi);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = Olcek.P(new Point(0, 350));
            altPanel.Size = Olcek.P(new Size(400, 55));
            altPanel.BackColor = Theme.Surface;
            this.Controls.Add(altPanel);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = Yazi.Kucuk;
            btnCancel.Size = Olcek.P(new Size(90, 32));
            btnCancel.Location = Olcek.P(new Point(15, 11));
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Theme.ButonSessiz;
            btnCancel.ForeColor = Theme.ButonSessizYazi;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            RoundedButton btnSave = new RoundedButton();
            btnSave.Text = "Save";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(110, 36));
            btnSave.Location = Olcek.P(new Point(275, 9));
            btnSave.BackColor = Theme.ButonBirincil;
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.ResumeLayout();
        }

        private void MevcutProfilYukle()
        {
            // Kayıtlı profil okunamazsa alanlar boş kalır ama form açılır;
            // önceden hata yapıcıdan yukarı gidiyor ve pencere hiç görünmüyordu.
            string[] profil = null;
            DatabaseUi.Try(this, "Your saved profile could not be loaded.",
                () => profil = LibraryService.GetProfile());

            if (profil == null) return;

            txtFirstName.Text = profil[0];
            txtLastName.Text = profil[1];

            byte[] ham = null;
            DatabaseUi.Try(this, "Your profile photo could not be loaded.",
                () => ham = LibraryService.GetProfilePhoto());
            FotografiAl(ham, false);
        }

        // Seçilen/kaldırılan fotoğrafı alana yazıp önizlemeyi
        // tazeler. degisti = false yalnızca açılıştaki yükleme için.
        private void FotografiAl(byte[] ham, bool degisti)
        {
            fotografBaytlari = ham;
            if (degisti) fotografDegisti = true;

            if (fotografOnizleme != null)
            {
                fotografOnizleme.Dispose();
                fotografOnizleme = null;
            }
            fotografOnizleme = ProfilResmi.Yukle(ham);

            // Fotoğraf yoksa kaldıracak bir şey de yok.
            if (btnFotoKaldir != null)
                btnFotoKaldir.Enabled = fotografBaytlari != null;
            if (onizleme != null) onizleme.Invalidate();
        }

        private void OnizlemeCiz(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int kenar = Olcek.P(72);

            using (SolidBrush firca = new SolidBrush(Theme.Header))
                e.Graphics.FillEllipse(firca, 0, 0, kenar - 1, kenar - 1);

            if (fotografOnizleme != null)
            {
                ProfilResmi.DaireCiz(e.Graphics, fotografOnizleme,
                    new Rectangle(0, 0, kenar, kenar));
                return;
            }

            // Profil ekranındaki avatarla aynı yol: TextRenderer,
            // DrawString değil. GDI+ eksik glif için yedek fonta
            // geçmiyor ve emoji boş kutu çıkıyor.
            TextRenderer.DrawText(e.Graphics, "👤",
                Yazi.Avatar,
                new Rectangle(0, 0, kenar, kenar),
                Color.White,
                TextFormatFlags.HorizontalCenter
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.NoPrefix);
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog kutu = new OpenFileDialog())
            {
                kutu.Title = "Choose a profile photo";
                kutu.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
                    + "|All files|*.*";
                if (kutu.ShowDialog(this) != DialogResult.OK) return;

                byte[] hazir = ProfilResmi.Hazirla(kutu.FileName);
                if (hazir == null)
                {
                    MessageBox.Show(this,
                        "That file could not be read as an image.",
                        "Warning", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                FotografiAl(hazir, true);
            }
        }

        private void BtnFotoKaldir_Click(object sender, EventArgs e)
        {
            FotografiAl(null, true);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (fotografOnizleme != null)
            {
                fotografOnizleme.Dispose();
                fotografOnizleme = null;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter your first name.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DatabaseUi.Try(this, "Your profile could not be saved.",
                    () => LibraryService.SaveProfile(
                        txtFirstName.Text.Trim(),
                        txtLastName.Text.Trim())))
                return;

            // Ad kaydedildikten sonra: fotoğraf yazılamasa bile ad
            // kaydedilmiş olur ve kullanıcı hatayı görür.
            if (fotografDegisti
                && !DatabaseUi.Try(this,
                    "Your profile photo could not be saved.",
                    () => LibraryService.SaveProfilePhoto(fotografBaytlari)))
                return;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
