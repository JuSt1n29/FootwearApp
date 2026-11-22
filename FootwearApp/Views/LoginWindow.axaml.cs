using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp
{
    public partial class LoginWindow : Window
    {
        private readonly UserRep userRep = new UserRep();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void OnLoginClick(object? sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text?.Trim() ?? "";
            string password = PasswordBox.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Введіть логін та пароль.";
                ErrorText.IsVisible = true;
                return;
            }

            var user = userRep.Authenticate(login, password);
            if (user == null)
            {
                ErrorText.Text = "Невірний логін або пароль.";
                ErrorText.IsVisible = true;
                return;
            }

            Session.CurrentUser = user;
            new MainWindow().Show();
            Close();
        }

        private void OnGuestClick(object? sender, RoutedEventArgs e)
        {
            Session.CurrentUser = new UserTable(0, "Гість", "", "guest");
            new MainWindow().Show();
            Close();
        }
    }
}