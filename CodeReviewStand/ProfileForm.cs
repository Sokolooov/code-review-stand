using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public class ProfileForm : UserControl
    {
        public ProfileForm()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Профиль",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30),
                Size = new Size(300, 40),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            // Карточка профиля
            var profileCard = new Panel
            {
                Location = new Point(30, 90),
                Size = new Size(640, 180),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Аватар
            var avatar = new Panel
            {
                Location = new Point(30, 30),
                Size = new Size(80, 80),
                BackColor = Color.FromArgb(24, 95, 165)
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(24, 95, 165)), 0, 0, 80, 80);
                var initials = Program.CurrentUserLogin.Length > 0 ? Program.CurrentUserLogin.Substring(0, 1).ToUpper() : "U";
                e.Graphics.DrawString(initials, new Font("Segoe UI", 28, FontStyle.Bold), Brushes.White,
                    new RectangleF(0, 0, 80, 80), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };

            var lblLogin = new Label
            {
                Text = Program.CurrentUserLogin,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(130, 30),
                Size = new Size(350, 35),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var roleColor = Program.CurrentUserRole == "Проверяющий" ? Color.FromArgb(59, 109, 17) : Color.FromArgb(24, 95, 165);
            var lblRole = new Label
            {
                Text = Program.CurrentUserRole,
                Font = new Font("Segoe UI", 11),
                Location = new Point(130, 70),
                Size = new Size(200, 25),
                ForeColor = roleColor
            };

            var lblId = new Label
            {
                Text = $"ID пользователя: {Program.CurrentUserId}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(130, 100),
                Size = new Size(300, 20),
                ForeColor = Color.Gray
            };

            profileCard.Controls.AddRange(new Control[] { avatar, lblLogin, lblRole, lblId });

            // Статистика
            var lblStats = new Label
            {
                Text = "Статистика",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(30, 290),
                Size = new Size(200, 30),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var counts = Program.Db.GetStatusCounts();
            var statPending = CreateStatCard("На проверке", counts["На проверке"].ToString(), Color.FromArgb(24, 95, 165), new Point(30, 330));
            var statApproved = CreateStatCard("Одобрено", counts["Одобрено"].ToString(), Color.FromArgb(59, 109, 17), new Point(240, 330));
            var statRejected = CreateStatCard("Отклонено", counts["Отклонено"].ToString(), Color.FromArgb(163, 45, 45), new Point(450, 330));

            // Смена пароля
            var changePassCard = new Panel
            {
                Location = new Point(30, 450),
                Size = new Size(640, 90),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblChangePass = new Label
            {
                Text = "Сменить пароль",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 12),
                Size = new Size(200, 22),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var txtOldPass = new TextBox
            {
                Location = new Point(15, 42),
                Size = new Size(170, 28),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                PlaceholderText = "Старый пароль"
            };

            var txtNewPass = new TextBox
            {
                Location = new Point(200, 42),
                Size = new Size(170, 28),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                PlaceholderText = "Новый пароль"
            };

            var btnChangePass = new Button
            {
                Text = "Сохранить",
                Location = new Point(390, 40),
                Size = new Size(110, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(24, 95, 165),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnChangePass.FlatAppearance.BorderSize = 0;
            btnChangePass.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtOldPass.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text))
                {
                    MessageBox.Show("Заполните оба поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Program.Db.ChangePassword(Program.CurrentUserId, txtOldPass.Text, txtNewPass.Text))
                {
                    MessageBox.Show("Пароль успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtOldPass.Clear();
                    txtNewPass.Clear();
                }
                else
                {
                    MessageBox.Show("Старый пароль неверный!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            changePassCard.Controls.AddRange(new Control[] { lblChangePass, txtOldPass, txtNewPass, btnChangePass });

            this.Controls.AddRange(new Control[] { lblTitle, profileCard, lblStats, statPending, statApproved, statRejected, changePassCard });
        }

        private Panel CreateStatCard(string title, string value, Color color, Point location)
        {
            var card = new Panel
            {
                Size = new Size(190, 90),
                Location = location,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(0, 10),
                Size = new Size(190, 42),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(130, 130, 130),
                Location = new Point(0, 55),
                Size = new Size(190, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.AddRange(new Control[] { lblValue, lblTitle });
            return card;
        }
    }
}