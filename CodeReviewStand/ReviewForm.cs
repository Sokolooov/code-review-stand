using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public class ReviewForm : UserControl
    {
        private Panel listPanel;
        private Panel detailPanel;

        public ReviewForm()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Проверка кода",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30),
                Size = new Size(300, 40),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            // Левая панель — список кодов
            listPanel = new Panel
            {
                Location = new Point(30, 85),
                Size = new Size(250, 460),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            // Правая панель — детали
            detailPanel = new Panel
            {
                Location = new Point(295, 85),
                Size = new Size(390, 460),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblEmpty = new Label
            {
                Text = "Выберите код\nдля проверки",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(80, 200),
                Size = new Size(230, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            detailPanel.Controls.Add(lblEmpty);

            LoadCodeList();

            this.Controls.AddRange(new Control[] { lblTitle, listPanel, detailPanel });
        }

        private void LoadCodeList()
        {
            listPanel.Controls.Clear();
            var codes = Program.Db.GetAllCodesForReview();
            int yPos = 0;

            if (codes.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "Нет кодов\nна проверке",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.Gray,
                    Location = new Point(30, 150),
                    Size = new Size(190, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                listPanel.Controls.Add(lblEmpty);
                return;
            }

            foreach (var code in codes)
            {
                var itemPanel = new Panel
                {
                    Location = new Point(0, yPos),
                    Size = new Size(248, 65),
                    BackColor = Color.White,
                    Cursor = Cursors.Hand
                };
                itemPanel.Paint += (s, e) =>
                {
                    e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 230, 230)), 0, itemPanel.Height - 1, itemPanel.Width, itemPanel.Height - 1);
                };

                var lblName = new Label
                {
                    Text = code.Title,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Location = new Point(10, 10),
                    Size = new Size(228, 20),
                    ForeColor = Color.FromArgb(30, 30, 40)
                };

                var lblAuthor = new Label
                {
                    Text = $"Автор: {code.AuthorLogin}",
                    Font = new Font("Segoe UI", 8),
                    Location = new Point(10, 32),
                    Size = new Size(228, 18),
                    ForeColor = Color.Gray
                };

                var lblDate = new Label
                {
                    Text = code.CreatedAt.Length >= 10 ? code.CreatedAt.Substring(0, 10) : code.CreatedAt,
                    Font = new Font("Segoe UI", 8),
                    Location = new Point(10, 48),
                    Size = new Size(228, 16),
                    ForeColor = Color.FromArgb(150, 150, 150)
                };

                var codeData = code;
                itemPanel.Click += (s, e) => ShowCodeDetail(codeData);
                lblName.Click += (s, e) => ShowCodeDetail(codeData);
                lblAuthor.Click += (s, e) => ShowCodeDetail(codeData);
                lblDate.Click += (s, e) => ShowCodeDetail(codeData);

                itemPanel.Controls.AddRange(new Control[] { lblName, lblAuthor, lblDate });
                listPanel.Controls.Add(itemPanel);
                yPos += 66;
            }
        }

        private void ShowCodeDetail((int Id, string Title, string Content, string Status, string CreatedAt, string AuthorLogin) code)
        {
            detailPanel.Controls.Clear();

            var lblName = new Label
            {
                Text = code.Title,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(10, 15),
                Size = new Size(370, 28),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var lblAuthor = new Label
            {
                Text = $"Автор: {code.AuthorLogin}  |  Дата: {(code.CreatedAt.Length >= 10 ? code.CreatedAt.Substring(0, 10) : code.CreatedAt)}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 45),
                Size = new Size(370, 20),
                ForeColor = Color.Gray
            };

            var lblCode = new Label
            {
                Text = "Код:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 75),
                Size = new Size(50, 20),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var txtCode = new TextBox
            {
                Text = code.Content,
                Location = new Point(10, 97),
                Size = new Size(370, 180),
                Font = new Font("Courier New", 9),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.FromArgb(200, 200, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblComment = new Label
            {
                Text = "Комментарий:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 285),
                Size = new Size(150, 20),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var txtComment = new TextBox
            {
                Location = new Point(10, 307),
                Size = new Size(370, 60),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Напишите комментарий к коду..."
            };

            var btnApprove = new Button
            {
                Text = "✅ Одобрить",
                Location = new Point(10, 385),
                Size = new Size(115, 38),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(59, 109, 17),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtComment.Text))
                    Program.Db.AddComment(code.Id, Program.CurrentUserId, 0, txtComment.Text);
                Program.Db.UpdateCodeStatus(code.Id, "Одобрено", Program.CurrentUserId);
                MessageBox.Show("Код одобрен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCodeList();
                detailPanel.Controls.Clear();
            };

            var btnReject = new Button
            {
                Text = "❌ Отклонить",
                Location = new Point(135, 385),
                Size = new Size(115, 38),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(163, 45, 45),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    MessageBox.Show("Напишите комментарий при отклонении!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Program.Db.AddComment(code.Id, Program.CurrentUserId, 0, txtComment.Text);
                Program.Db.UpdateCodeStatus(code.Id, "Отклонено", Program.CurrentUserId);
                MessageBox.Show("Код отклонён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCodeList();
                detailPanel.Controls.Clear();
            };

            var btnComment = new Button
            {
                Text = "💬 Комментарий",
                Location = new Point(260, 385),
                Size = new Size(120, 38),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(24, 95, 165),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnComment.FlatAppearance.BorderSize = 0;
            btnComment.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    MessageBox.Show("Введите комментарий!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Program.Db.AddComment(code.Id, Program.CurrentUserId, 0, txtComment.Text);
                MessageBox.Show("Комментарий добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtComment.Clear();
            };

            detailPanel.Controls.AddRange(new Control[] { lblName, lblAuthor, lblCode, txtCode, lblComment, txtComment, btnApprove, btnReject, btnComment });
        }
    }
}