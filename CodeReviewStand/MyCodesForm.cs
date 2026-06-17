using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public class MyCodesForm : UserControl
    {
        public MyCodesForm()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Мои коды",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(30, 30),
                Size = new Size(300, 40),
                ForeColor = Color.FromArgb(30, 30, 40)
            };

            var lblFilter = new Label
            {
                Text = "Фильтр:",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(30, 85),
                Size = new Size(50, 25)
            };

            var cmbFilter = new ComboBox
            {
                Location = new Point(85, 83),
                Size = new Size(160, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbFilter.Items.AddRange(new object[] { "Все", "На проверке", "Одобрено", "Отклонено" });
            cmbFilter.SelectedIndex = 0;

            var headerPanel = new Panel
            {
                Location = new Point(30, 125),
                Size = new Size(640, 35),
                BackColor = Color.FromArgb(24, 95, 165)
            };

            var headers = new[] { ("Название", 0, 280), ("Дата", 290, 120), ("Статус", 420, 130), ("Действие", 560, 80) };
            foreach (var (text, x, width) in headers)
            {
                var lbl = new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(x + 10, 8),
                    Size = new Size(width, 20)
                };
                headerPanel.Controls.Add(lbl);
            }

            var codesPanel = new Panel
            {
                Location = new Point(30, 160),
                Size = new Size(640, 380),
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            LoadCodes(codesPanel, "Все");

            cmbFilter.SelectedIndexChanged += (s, e) =>
            {
                LoadCodes(codesPanel, cmbFilter.SelectedItem.ToString());
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblFilter, cmbFilter, headerPanel, codesPanel });
        }

        private void LoadCodes(Panel codesPanel, string filter)
        {
            codesPanel.Controls.Clear();
            var codes = Program.Db.GetCodesByAuthor(Program.CurrentUserId);
            int yPos = 0;

            foreach (var code in codes)
            {
                if (filter != "Все" && code.Status != filter) continue;

                var rowPanel = new Panel
                {
                    Location = new Point(0, yPos),
                    Size = new Size(640, 42),
                    BackColor = yPos % 84 == 0 ? Color.White : Color.FromArgb(250, 250, 250),
                    BorderStyle = BorderStyle.FixedSingle
                };

                var lblName = new Label
                {
                    Text = code.Title,
                    Font = new Font("Segoe UI", 10),
                    Location = new Point(10, 11),
                    Size = new Size(275, 20),
                    ForeColor = Color.FromArgb(30, 30, 40)
                };

                var lblDate = new Label
                {
                    Text = code.CreatedAt.Length >= 10 ? code.CreatedAt.Substring(0, 10) : code.CreatedAt,
                    Font = new Font("Segoe UI", 9),
                    Location = new Point(300, 11),
                    Size = new Size(115, 20),
                    ForeColor = Color.Gray
                };

                var statusColor = code.Status == "Одобрено" ? Color.FromArgb(59, 109, 17) :
                                  code.Status == "Отклонено" ? Color.FromArgb(163, 45, 45) :
                                  Color.FromArgb(24, 95, 165);

                var lblStatus = new Label
                {
                    Text = code.Status,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Location = new Point(425, 11),
                    Size = new Size(125, 20),
                    ForeColor = statusColor
                };

                var btnView = new Button
                {
                    Text = "👁",
                    Location = new Point(565, 8),
                    Size = new Size(55, 26),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10),
                    BackColor = Color.FromArgb(240, 240, 240),
                    ForeColor = Color.FromArgb(30, 30, 40),
                    Cursor = Cursors.Hand
                };
                btnView.FlatAppearance.BorderSize = 0;
                var codeId = code.Id;
                btnView.Click += (s, e) => MessageBox.Show($"Просмотр кода #{codeId}\n\n{code.Content}", "Просмотр", MessageBoxButtons.OK);

                rowPanel.Controls.AddRange(new Control[] { lblName, lblDate, lblStatus, btnView });
                codesPanel.Controls.Add(rowPanel);
                yPos += 43;
            }

            if (codesPanel.Controls.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "Нет кодов для отображения",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.Gray,
                    Location = new Point(180, 150),
                    Size = new Size(280, 30),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                codesPanel.Controls.Add(lblEmpty);
            }
        }
    }
}