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
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class AddMovieForm : Form
    {

        private TextBox txtTitle;
        private ComboBox cmbType;
        private ComboBox cmbStatus;
        private ComboBox cmbRating;
        private int yil;
        public AddMovieForm(int yil)
        {
            InitializeComponent();
            this.yil = yil;
            BuildUI();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Movie / Show";
            FormOlcusu.Uygula(this, 420, 420);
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
            lblHeader.Text = "🎬  Add Movie / Show";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 12));
            headerPanel.Controls.Add(lblHeader);

            // ── BAŞLIK ────────────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TITLE";
            lblTitleSmall.Font = Yazi.Etiket;
            lblTitleSmall.ForeColor = Theme.SubText;
            lblTitleSmall.Location = Olcek.P(new Point(25, 70));
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = Yazi.Giris;
            txtTitle.Location = Olcek.P(new Point(25, 88));
            txtTitle.Size = Olcek.P(new Size(360, 28));
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Canvas;
            txtTitle.ForeColor = Theme.Text;
            this.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = Olcek.P(new Point(25, 118));
            titleCizgi.Size = Olcek.P(new Size(360, 1));
            titleCizgi.BackColor = Theme.Accent;
            this.Controls.Add(titleCizgi);

            // ── TÜR ──────────────────────────────────
            Label lblTypeSmall = new Label();
            lblTypeSmall.Text = "TYPE";
            lblTypeSmall.Font = Yazi.Etiket;
            lblTypeSmall.ForeColor = Theme.SubText;
            lblTypeSmall.Location = Olcek.P(new Point(25, 135));
            lblTypeSmall.AutoSize = true;
            this.Controls.Add(lblTypeSmall);

            cmbType = new ComboBox();
            cmbType.Font = Yazi.Govde;
            cmbType.Location = Olcek.P(new Point(25, 153));
            cmbType.Size = Olcek.P(new Size(170, 28));
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.BackColor = Color.White;
            cmbType.Items.AddRange(new object[] { "Movie", "TV Show" });
            cmbType.SelectedIndex = 0;
            this.Controls.Add(cmbType);

            // ── DURUM ────────────────────────────────
            Label lblStatusSmall = new Label();
            lblStatusSmall.Text = "STATUS";
            lblStatusSmall.Font = Yazi.Etiket;
            lblStatusSmall.ForeColor = Theme.SubText;
            lblStatusSmall.Location = Olcek.P(new Point(25, 200));
            lblStatusSmall.AutoSize = true;
            this.Controls.Add(lblStatusSmall);

            cmbStatus = new ComboBox();
            cmbStatus.Font = Yazi.Govde;
            cmbStatus.Location = Olcek.P(new Point(25, 218));
            cmbStatus.Size = Olcek.P(new Size(170, 28));
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.BackColor = Color.White;
            cmbStatus.Items.AddRange(LibraryStatus.Movies);
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            // ── PUAN ─────────────────────────────────
            Label lblRatingSmall = new Label();
            lblRatingSmall.Text = "RATING";
            lblRatingSmall.Font = Yazi.Etiket;
            lblRatingSmall.ForeColor = Theme.SubText;
            lblRatingSmall.Location = Olcek.P(new Point(215, 200));
            lblRatingSmall.AutoSize = true;
            this.Controls.Add(lblRatingSmall);

            cmbRating = new ComboBox();
            cmbRating.Font = Yazi.Govde;
            cmbRating.Location = Olcek.P(new Point(215, 218));
            cmbRating.Size = Olcek.P(new Size(170, 28));
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.BackColor = Color.White;
            cmbRating.Items.AddRange(new object[]
                { "☆ No Rating", "★ 1", "★★ 2",
                  "★★★ 3", "★★★★ 4", "★★★★★ 5" });
            cmbRating.SelectedIndex = 0;
            this.Controls.Add(cmbRating);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = Olcek.P(new Point(0, 330));
            altPanel.Size = Olcek.P(new Size(420, 55));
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
            btnSave.Text = "Add";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(110, 36));
            btnSave.Location = Olcek.P(new Point(295, 9));
            btnSave.BackColor = Theme.ButonBirincil;
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.ResumeLayout();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MovieItem film = new MovieItem();
            film.Title = txtTitle.Text.Trim();
            film.Type = cmbType.SelectedItem.ToString();
            film.Status = cmbStatus.SelectedItem.ToString();
            film.Rating = cmbRating.SelectedIndex;
            film.Year = yil;

            if (!DatabaseUi.Try(this, "The entry could not be saved.",
                    () => LibraryService.AddMovie(film)))
                return;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
