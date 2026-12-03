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
            FormOlcusu.Uygula(this, 400, 320);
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
            Label lblFirstSmall = new Label();
            lblFirstSmall.Text = "FIRST NAME";
            lblFirstSmall.Font = Yazi.Etiket;
            lblFirstSmall.ForeColor = Theme.SubText;
            lblFirstSmall.Location = Olcek.P(new Point(25, 70));
            lblFirstSmall.AutoSize = true;
            this.Controls.Add(lblFirstSmall);

            txtFirstName = new TextBox();
            txtFirstName.Font = Yazi.Giris;
            txtFirstName.Location = Olcek.P(new Point(25, 88));
            txtFirstName.Size = Olcek.P(new Size(340, 28));
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.BackColor = Theme.Canvas;
            txtFirstName.ForeColor = Theme.Text;
            this.Controls.Add(txtFirstName);

            Panel firstCizgi = new Panel();
            firstCizgi.Location = Olcek.P(new Point(25, 118));
            firstCizgi.Size = Olcek.P(new Size(340, 1));
            firstCizgi.BackColor = Theme.Accent;
            this.Controls.Add(firstCizgi);

            // ── SOYİSİM ──────────────────────────────
            Label lblLastSmall = new Label();
            lblLastSmall.Text = "LAST NAME";
            lblLastSmall.Font = Yazi.Etiket;
            lblLastSmall.ForeColor = Theme.SubText;
            lblLastSmall.Location = Olcek.P(new Point(25, 135));
            lblLastSmall.AutoSize = true;
            this.Controls.Add(lblLastSmall);

            txtLastName = new TextBox();
            txtLastName.Font = Yazi.Giris;
            txtLastName.Location = Olcek.P(new Point(25, 153));
            txtLastName.Size = Olcek.P(new Size(340, 28));
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.BackColor = Theme.Canvas;
            txtLastName.ForeColor = Theme.Text;
            this.Controls.Add(txtLastName);

            Panel lastCizgi = new Panel();
            lastCizgi.Location = Olcek.P(new Point(25, 183));
            lastCizgi.Size = Olcek.P(new Size(340, 1));
            lastCizgi.BackColor = Theme.Accent;
            this.Controls.Add(lastCizgi);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = Olcek.P(new Point(0, 230));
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

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
