using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FootwearApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            string roleLabel = Session.CurrentRole switch
            {
                "admin" => "Адміністратор",
                "user" => "Користувач",
                _ => "Гість"
            };
            UserInfoText.Text = $"Ви увійшли як: {Session.CurrentUser?.login ?? "Гість"} ({roleLabel})";

            // Гість може переглядати лише каталог — приховуємо довідники
            DictionariesPanel.IsVisible = !Session.IsGuest;

            // Керування користувачами доступне тільки адміністратору
            UsersMenuButton.IsVisible = Session.IsAdmin;
        }

        private void OpenCountryWin(object? sender, RoutedEventArgs e) => new CountryWindow().Show();
        private void OpenCategoryWin(object? sender, RoutedEventArgs e) => new CategoryWindow().Show();
        private void OpenMaterialWin(object? sender, RoutedEventArgs e) => new MaterialWindow().Show();
        private void OpenShoeTypeWin(object? sender, RoutedEventArgs e) => new ShoeTypeWindow().Show();
        private void OpenSoleWin(object? sender, RoutedEventArgs e) => new SoleWindow().Show();
        private void OpenStyleWin(object? sender, RoutedEventArgs e) => new StyleWindow().Show();
        private void OpenAudienceWin(object? sender, RoutedEventArgs e) => new AudienceWindow().Show();
        private void OpenBrandWin(object? sender, RoutedEventArgs e) => new BrandWindow().Show();
        private void OpenCatalogViewWin(object? sender, RoutedEventArgs e) => new FootwearCatalogWindow().Show();

        private void OpenUsersWin(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            new UsersWindow().Show();
        }

        private void OnLogoutClick(object? sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}