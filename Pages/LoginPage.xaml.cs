using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP_Mozgunova_422.Pages
{
    public partial class LoginPage : Page
    {
        public event EventHandler<UserLoggedInEventArgs> UserLoggedIn;
        public event EventHandler GuestLoggedIn;

        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButtonClick(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите ID Number", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                PasswordBox.Focus();
                return;
            }

            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    var user = context.Users.FirstOrDefault(u => u.IdNumber == login && u.Password == password);

                    if (user != null)
                    {
                        var role = context.Roles.Find(user.RoleID);
                        string roleName = role?.RoleName ?? "Гость";

                        MessageBox.Show($"{user.FullName}!\nВаша роль в системе: {roleName}", "Авторизация успешна",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        OnUserLoggedIn(user, roleName);
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Неверный ID Number или пароль\nПроверьте введенные данные",
                            "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                        PasswordBox.SelectAll();
                        PasswordBox.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}\n\nУбедитесь, что база данных доступна.",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButtonClick(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы хотите войти как гость?\n\nВ режиме гостя доступен только просмотр мероприятий.",
                "Вход как гость", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("Вы вошли как гость\nДоступен просмотр мероприятий", "Гостевой доступ",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                OnGuestLoggedIn();
                ClearFields();
            }
        }

        private void ClearFields()
        {
            PasswordBox.Clear();
            LoginTextBox.Clear();
        }

        protected virtual void OnUserLoggedIn(Users user, string roleName)
        {
            UserLoggedIn?.Invoke(this, new UserLoggedInEventArgs(user, roleName));
        }

        protected virtual void OnGuestLoggedIn()
        {
            GuestLoggedIn?.Invoke(this, EventArgs.Empty);
        }
    }
}