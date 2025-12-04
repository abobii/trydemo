using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace trydemo
{
    public partial class LoginForm : Form
    {
        private RomanovTryDemoEntities _context;
        public static Users CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            _context = new RomanovTryDemoEntities();
            LoadSampleUsers(); // Загружаем тестовых пользователей при первом запуске
            SetFontToTimesNewRoman(this);
        }

        private void SetFontToTimesNewRoman(Control control)
        {
            control.Font = new Font("Times New Roman", control.Font.Size, control.Font.Style);
            foreach (Control child in control.Controls)
            {
                SetFontToTimesNewRoman(child);
            }
        }

        private void LoadSampleUsers()
        {
            try
            {
                // Проверяем, есть ли уже пользователи в базе
                if (!_context.Users.Any())
                {
                    // Добавляем тестовых пользователей из вашей таблицы
                    var users = new List<Users>
                    {
                        new Users { FullName = "Никифорова Весения Николаевна", Role = "Администратор", Email = "94d5ous@gmail.com", Password = "uzWC67" },
                        new Users { FullName = "Сазонов Руслан Германович", Role = "Администратор", Email = "uth4iz@mail.com", Password = "2L6KZG" },
                        new Users { FullName = "Одинцов Серафим Артёмович", Role = "Администратор", Email = "yzls62@outlook.com", Password = "JlFRCZ" },
                        new Users { FullName = "Степанов Михаил Артёмович", Role = "Менеджер", Email = "1diph5e@tutanota.com", Password = "8ntwUp" },
                        new Users { FullName = "Ворсин Петр Евгеньевич", Role = "Менеджер", Email = "tjde7c@yahoo.com", Password = "YOyhfR" },
                        new Users { FullName = "Старикова Елена Павловна", Role = "Менеджер", Email = "wpmrc3do@tutanota.com", Password = "RSbvHv" },
                        new Users { FullName = "Михайлюк Анна Вячеславовна", Role = "Авторизированный клиент", Email = "5d4zbu@tutanota.com", Password = "rwVDh9" },
                        new Users { FullName = "Ситдикова Елена Анатольевна", Role = "Авторизированный клиент", Email = "ptec8ym@yahoo.com", Password = "LdNyos" },
                        new Users { FullName = "Ворсин Петр Евгеньевич", Role = "Авторизированный клиент", Email = "1qz4kw@mail.com", Password = "gynQMT" },
                        new Users { FullName = "Старикова Елена Павловна", Role = "Авторизированный клиент", Email = "4np6se@mail.com", Password = "AtnDjr" }
                    };

                    _context.Users.AddRange(users);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тестовых пользователей: {ex.Message}",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите email и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Ищем пользователя по email и паролю
                var user = _context.Users
                    .FirstOrDefault(u => u.Email == email && u.Password == password);

                if (user != null)
                {
                    CurrentUser = user;

                    // Логируем вход
                    lblStatus.Text = $"Вы вошли как: {user.FullName} ({user.Role})";

                    // Немного задержки для отображения статуса
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(500);

                    // Открываем главную форму
                    OpenMainForm();
                }
                else
                {
                    MessageBox.Show("Неверный email или пароль", "Ошибка авторизации",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenMainForm()
        {
            try
            {
                var mainForm = new MainForm();
                mainForm.FormClosed += (s, args) =>
                {
                    // Когда MainForm закрывается, показываем LoginForm снова
                    this.Show();
                    // Очищаем поля
                    txtPassword.Text = "";
                    lblStatus.Text = "Введите данные для входа или войдите как гость";
                };

                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                // Если ошибка при создании MainForm, показываем сообщение
                MessageBox.Show($"Ошибка при открытии главной формы: {ex.Message}\n\n" +
                    $"Подробности: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Показываем LoginForm обратно
                this.Show();
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            // Вход как неавторизованный пользователь
            CurrentUser = new Users { Role = "Неавторизованный пользователь", FullName = "Гость" };
            lblStatus.Text = $"Вы вошли как: {CurrentUser.FullName} ({CurrentUser.Role})";

            Application.DoEvents();
            System.Threading.Thread.Sleep(500);

            OpenMainForm();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Автозаполнение для тестирования
            txtEmail.Text = "94d5ous@gmail.com";
            txtPassword.Text = "uzWC67";
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }
    }
}