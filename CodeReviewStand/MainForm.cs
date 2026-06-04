using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public class MainForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;

        public MainForm()
        {
            this.Text = "Code Review Stand — Главная";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            sidebar = new Panel
            {
                Size = new Size(180, 600),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(30, 30, 40)
            };

            var lblMenu = new Label
            {
                Text = "Code Review",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 20),
                Size = new Size(180, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnHome = CreateMenuButton("🏠  Главная", 70, true);
            var btnSend = CreateMenuButton("📤  Отправить код", 120);
            var btnMyCodes = CreateMenuButton("📋  Мои коды", 170);
            var btnReview = CreateMenuButton("✅  Проверка", 220);
            var btnProfile = CreateMenuButton("👤  Профиль", 270);
            var btnExit = CreateMenuButton("🚪  Выход", 500);

            btnHome.Click += (s, e) => ShowHome();
            btnSend.Click += (s, e) => MessageBox.Show("Раздел в разработке");
            btnMyCodes.Click += (s, e) => MessageBox.Show("Раздел в разработке");
            btnReview.Click += (s, e) => MessageBox.Show("Раздел в разработке");
            btnProfile.Click += (s, e) => MessageBox.Show("Раздел в разработке");
            btnExit.Click += (s, e) => { this.Close(); new LoginForm().Show(); };

            sidebar.Controls.AddRange(new Control[] { lblMenu, btnHome, btnSend, btnMyCodes, btnReview, btnProfile, btnExit });

            contentPanel = new Panel
            {
                Size = new Size(720, 600),
                Location = new Point(180, 0),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            this.Controls.Add(sidebar);
            this.Controls.Add(contentPanel);

            ShowHome();
        }

        private Button CreateMenuButton(string text, int y, bool active = false)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(180, 45),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                ForeColor = active ? Color.White : Color.FromArgb(180, 180, 180),
                BackColor = active ? Color.FromArgb(24, 95, 165) : Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ShowHome()
        {
            contentPanel.Controls.Clear();

            var lblTitle = new Label
            {
                Text = "Главная",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30),
                Size = new Size(300, 40),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var counts = Program.Db.GetStatusCounts();
            var cardPending = CreateStatCard("На проверке", counts["На проверке"].ToString(), Color.FromArgb(24, 95, 165), new Point(30, 90));
            var cardApproved = CreateStatCard("Одобрено", counts["Одобрено"].ToString(), Color.FromArgb(59, 109, 17), new Point(240, 90));
            var cardRejected = CreateStatCard("Отклонено", counts["Отклонено"].ToString(), Color.FromArgb(163, 45, 45), new Point(450, 90));

            var lblRecent = new Label
            {
                Text = "Последние задачи",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(30, 210),
                Size = new Size(300, 30),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            contentPanel.Controls.AddRange(new Control[] { lblTitle, cardPending, cardApproved, cardRejected, lblRecent });
        }

        private Panel CreateStatCard(string title, string value, Color color, Point location)
        {
            var card = new Panel
            {
                Size = new Size(190, 100),
                Location = location,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(0, 12),
                Size = new Size(190, 48),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(130, 130, 130),
                Location = new Point(0, 62),
                Size = new Size(190, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.AddRange(new Control[] { lblValue, lblTitle });
            return card;
        }
    }
}