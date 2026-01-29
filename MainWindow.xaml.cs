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
using UP_Mozgunova_422.Pages;

namespace UP_Mozgunova_422
{
    public partial class MainWindow : Window
    {
        private Users _currentUser;
        private string _currentUserRole;

        public MainWindow()
        {
            InitializeComponent();
            LoadLoginPage();
            Title = "Конференции по информационной безопасности - Авторизация";
        }

        private void LoadLoginPage()
        {
            var loginPage = new LoginPage();
            loginPage.UserLoggedIn += OnUserLoggedIn;
            loginPage.GuestLoggedIn += OnGuestLoggedIn;
            MainFrame.Navigate(loginPage);
            LogoutButton.Visibility = Visibility.Collapsed;
            UserInfoTextBlock.Text = "";
        }

        private void OnUserLoggedIn(object sender, UserLoggedInEventArgs e)
        {
            _currentUser = e.User;
            _currentUserRole = e.RoleName;

            UserInfoTextBlock.Text = _currentUser.FullName;

            LogoutButton.Visibility = Visibility.Visible;
            Title = $"Конференции по информационной безопасности - {e.RoleName}";
            NavigateBasedOnRole(e.RoleName);
        }

        private void OnGuestLoggedIn(object sender, EventArgs e)
        {
            _currentUser = null;
            _currentUserRole = "Гость";

            UserInfoTextBlock.Text = "Гость";

            LogoutButton.Visibility = Visibility.Visible;
            Title = "Конференции по информационной безопасности - Гость";
            NavigateToGuestEventsPage();
        }

        private void NavigateBasedOnRole(string role)
        {
            switch (role)
            {
                case "Организатор":
                    var organizerPage = new OrganizerMainPage(_currentUser);
                    MainFrame.Navigate(organizerPage);
                    break;
                default:
                    var eventsPage = new EventsPage(false, false);
                    MainFrame.Navigate(eventsPage);
                    break;
            }
        }

        private void NavigateToGuestEventsPage()
        {
            var eventsPage = new EventsPage(false, false);
            MainFrame.Navigate(eventsPage);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы хотите выйти из системы?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _currentUser = null;
                _currentUserRole = null;
                LoadLoginPage();
            }
        }
    }

    public class UserLoggedInEventArgs : EventArgs
    {
        public Users User { get; }
        public string RoleName { get; }

        public UserLoggedInEventArgs(Users user, string roleName)
        {
            User = user;
            RoleName = roleName;
        }
    }
}
