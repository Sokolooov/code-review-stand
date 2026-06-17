using System;
using System.Drawing;
using System.Windows.Forms;

namespace CodeReviewStand
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Code Review Stand — Вход";
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildUI();
        }

        private void BuildUI()
        {
            var panel = new Panel
            {
                Size = new Size(340, 340),
                Location = new Point(55, 30),
                BackColor = Color.White
            };
            panel.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, Color.FromArgb(220, 220, 220), ButtonBorderStyle.Solid);

            var lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(0, 25),
                Size = new Size(340, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(24, 95, 165)
            };

            var lblLogin = new Label { Text = "Логин", Location = new Point(30, 85), Size = new Size(280, 20), Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            var txtLogin = new TextBox
            {
                Location = new Point(30, 107),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPassword = new Label { Text = "Пароль", Location = new Point(30, 155), Size = new Size(280, 20), Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            var txtPassword = new TextBox
            {
                Location = new Point(30, 177),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };

            var lblRole = new Label { Text = "Роль", Location = new Point(30, 225), Size = new Size(280, 20), Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            var cmbRole = new ComboBox
            {
                Location = new Point(30, 247),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbRole.Items.AddRange(new object[] { "Автор", "Проверяющий" });
            cmbRole.SelectedIndex = 0;

            var btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(30, 295),
                Size = new Size(280, 40),
                BackColor = Color.FromArgb(24, 95, 165),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Program.Db.CheckUser(txtLogin.Text, txtPassword.Text, out string role, out int userId))
                {
                    Program.CurrentUserId = userId;
                    Program.CurrentUserRole = role;
                    Program.CurrentUserLogin = txtLogin.Text;
                    var main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            panel.Controls.AddRange(new Control[] { lblTitle, lblLogin, txtLogin, lblPassword, txtPassword, lblRole, cmbRole, btnLogin });
            this.Controls.Add(panel);
        }
    }
}