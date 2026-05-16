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
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class AddMovieForm : Form
    {
        private Color clrBackground = Color.FromArgb(235, 240, 233);
        private Color clrHeader = Color.FromArgb(211, 120, 80);
        private Color clrAccent = Color.FromArgb(108, 120, 104);
        private Color clrText = Color.FromArgb(60, 50, 45);
        private Color clrSubText = Color.FromArgb(120, 120, 110);
        private Color clrBorder = Color.FromArgb(200, 195, 180);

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
            this.Text = "Add Movie / Show";
            this.Size = new Size(420, 420);
            this.MinimumSize = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = clrBackground;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = clrHeader;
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
            lblTitleSmall.ForeColor = clrSubText;
            lblTitleSmall.Location = new Point(25, 70);
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 11);
            txtTitle.Location = new Point(25, 88);
            txtTitle.Size = new Size(360, 28);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = clrBackground;
            txtTitle.ForeColor = clrText;
            this.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = new Point(25, 118);
            titleCizgi.Size = new Size(360, 1);
            titleCizgi.BackColor = clrAccent;
            this.Controls.Add(titleCizgi);

            // ── TÜR ──────────────────────────────────
            Label lblTypeSmall = new Label();
            lblTypeSmall.Text = "TYPE";
            lblTypeSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTypeSmall.ForeColor = clrSubText;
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
            lblStatusSmall.ForeColor = clrSubText;
            lblStatusSmall.Location = new Point(25, 200);
            lblStatusSmall.AutoSize = true;
            this.Controls.Add(lblStatusSmall);

            cmbStatus = new ComboBox();
            cmbStatus.Font = new Font("Segoe UI", 10);
            cmbStatus.Location = new Point(25, 218);
            cmbStatus.Size = new Size(170, 28);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.BackColor = Color.White;
            cmbStatus.Items.AddRange(new object[]
                { "Want to Watch", "Watching", "Completed" });
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            // ── PUAN ─────────────────────────────────
            Label lblRatingSmall = new Label();
            lblRatingSmall.Text = "RATING";
            lblRatingSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRatingSmall.ForeColor = clrSubText;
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
            altPanel.BackColor = Color.FromArgb(220, 225, 218);
            this.Controls.Add(altPanel);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.Size = new Size(90, 32);
            btnCancel.Location = new Point(15, 11);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(220, 225, 218);
            btnCancel.ForeColor = clrSubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            Button btnSave = new Button();
            btnSave.Text = "Add";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(110, 36);
            btnSave.Location = new Point(295, 9);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrHeader;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                GraphicsPath path = new GraphicsPath();
                int r = 16;
                Rectangle rect = new Rectangle(0, 0,
                    btnSave.Width - 1, btnSave.Height - 1);
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                btnSave.Region = new Region(path);
                using (SolidBrush brush = new SolidBrush(clrHeader))
                    e.Graphics.FillPath(brush, path);
                using (SolidBrush tb = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(btnSave.Text,
                        btnSave.Font, tb,
                        btnSave.ClientRectangle, sf);
                }
            };
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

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

            LibraryService.AddMovie(film);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
