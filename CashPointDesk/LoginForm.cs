using System;
using System.Windows.Forms;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class LoginForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();

        public LoginForm()
        {
            InitializeComponent();
            if (DesignMode) return;
            btnEnter.Click += btnEnter_Click;
        }

        private void btnEnter_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(this, "Введите логин и пароль.", "Авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserInfo? user = _repository.GetUserByLogin(login);

            // Одинаковый текст для неверного логина и неверного пароля:
            // не подсказываем, существует ли такая учётная запись.
            if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
            {
                MessageBox.Show(this, "Неверный логин или пароль.", "Авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            if (!user.IsActive)
            {
                MessageBox.Show(this, "Учётная запись заблокирована администратором.", "Авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Session.Current = user;
            _repository.WriteAudit(user.Id, "Вход в систему", "users", user.Login, "—", "Роль: " + user.Role);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}