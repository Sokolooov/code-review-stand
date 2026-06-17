using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public class SendCodeForm : UserControl
    {
        public SendCodeForm()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Отправить код на проверку",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30),
                Size = new Size(600, 40),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            // Название
            var lblName = new Label
            {
                Text = "Название файла",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(30, 90),
                Size = new Size(600, 20)
            };
            var txtName = new TextBox
            {
                Location = new Point(30, 112),
                Size = new Size(620, 32),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Например: AuthService.cs"
            };

            // Код
            var lblCode = new Label
            {
                Text = "Вставьте код",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(30, 160),
                Size = new Size(600, 20)
            };
            var txtCode = new TextBox
            {
                Location = new Point(30, 182),
                Size = new Size(620, 250),
                Font = new Font("Courier New", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.FromArgb(200, 200, 200),
                PlaceholderText = "// Вставьте ваш код здесь..."
            };

            // Кнопки
            var btnLoad = new Button
            {
                Text = "📂  Загрузить файл",
                Location = new Point(30, 450),
                Size = new Size(180, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 40),
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnLoad.Click += (s, e) =>
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "C# файлы (*.cs)|*.cs|Все файлы (*.*)|*.*",
                    Title = "Выберите файл с кодом"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtCode.Text = System.IO.File.ReadAllText(dialog.FileName);
                    txtName.Text = System.IO.Path.GetFileName(dialog.FileName);
                }
            };

            var btnSend = new Button
            {
                Text = "📤  Отправить на проверку",
                Location = new Point(470, 450),
                Size = new Size(180, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(24, 95, 165),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Заполните название и вставьте код!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Program.Db.SaveCode(txtName.Text, txtCode.Text, Program.CurrentUserId);
                MessageBox.Show("Код успешно отправлен на проверку!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Clear();
                txtCode.Clear();
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblName, txtName, lblCode, txtCode, btnLoad, btnSend });
        }
    }
}