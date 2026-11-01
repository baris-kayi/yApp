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
            this.Size = new Size(420, 420);
            this.MinimumSize = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = Theme.Header;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "🎬  Add Movie / Show";
            lblHeader.Font = new Font("Trebuchet MS", 13, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 12);
            headerPanel.Controls.Add(lblHeader);

            // ── BAŞLIK ────────────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TITLE";
            lblTitleSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTitleSmall.ForeColor = Theme.SubText;
            lblTitleSmall.Location = new Point(25, 70);
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 11);
            txtTitle.Location = new Point(25, 88);
            txtTitle.Size = new Size(360, 28);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Background;
            txtTitle.ForeColor = Theme.Text;
            this.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = new Point(25, 118);
            titleCizgi.Size = new Size(360, 1);
            titleCizgi.BackColor = Theme.Accent;
            this.Controls.Add(titleCizgi);

            // ── TÜR ──────────────────────────────────
            Label lblTypeSmall = new Label();
            lblTypeSmall.Text = "TYPE";
            lblTypeSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTypeSmall.ForeColor = Theme.SubText;
            lblTypeSmall.Location = new Point(25, 135);
            lblTypeSmall.AutoSize = true;
            this.Controls.Add(lblTypeSmall);

            cmbType = new ComboBox();
            cmbType.Font = new Font("Segoe UI", 10);
            cmbType.Location = new Point(25, 153);
            cmbType.Size = new Size(170, 28);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.BackColor = Color.White;
            cmbType.Items.AddRange(new object[] { "Movie", "TV Show" });
            cmbType.SelectedIndex = 0;
            this.Controls.Add(cmbType);

            // ── DURUM ────────────────────────────────
            Label lblStatusSmall = new Label();
            lblStatusSmall.Text = "STATUS";
            lblStatusSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblStatusSmall.ForeColor = Theme.SubText;
            lblStatusSmall.Location = new Point(25, 200);
            lblStatusSmall.AutoSize = true;
            this.Controls.Add(lblStatusSmall);

            cmbStatus = new ComboBox();
            cmbStatus.Font = new Font("Segoe UI", 10);
            cmbStatus.Location = new Point(25, 218);
            cmbStatus.Size = new Size(170, 28);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.BackColor = Color.White;
            cmbStatus.Items.AddRange(LibraryStatus.Movies);
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            // ── PUAN ─────────────────────────────────
            Label lblRatingSmall = new Label();
            lblRatingSmall.Text = "RATING";
            lblRatingSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRatingSmall.ForeColor = Theme.SubText;
            lblRatingSmall.Location = new Point(215, 200);
            lblRatingSmall.AutoSize = true;
            this.Controls.Add(lblRatingSmall);

            cmbRating = new ComboBox();
            cmbRating.Font = new Font("Segoe UI", 10);
            cmbRating.Location = new Point(215, 218);
            cmbRating.Size = new Size(170, 28);
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.BackColor = Color.White;
            cmbRating.Items.AddRange(new object[]
                { "☆ No Rating", "★ 1", "★★ 2",
                  "★★★ 3", "★★★★ 4", "★★★★★ 5" });
            cmbRating.SelectedIndex = 0;
            this.Controls.Add(cmbRating);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = new Point(0, 330);
            altPanel.Size = new Size(420, 55);
            altPanel.BackColor = Theme.Card;
            this.Controls.Add(altPanel);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.Size = new Size(90, 32);
            btnCancel.Location = new Point(15, 11);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Theme.Card;
            btnCancel.ForeColor = Theme.SubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            RoundedButton btnSave = new RoundedButton();
            btnSave.Text = "Add";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(110, 36);
            btnSave.Location = new Point(295, 9);
            btnSave.BackColor = Theme.Header;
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
