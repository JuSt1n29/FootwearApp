using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Views;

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
                "admin" => "Експерт / Адміністратор",
                "user" => "Користувач ЕС",
                _ => "Гість"
            };
            UserInfoText.Text = $"Ви увійшли як: {Session.CurrentUser?.login ?? "Гість"} ({roleLabel})";

            DictionariesPanel.IsVisible = !Session.IsGuest;
            UsersMenuButton.IsVisible = Session.IsAdmin;
            KnowledgeBaseEditorBtn.IsVisible = Session.IsAdmin;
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

        private void OpenExpertSystemWin(object? sender, RoutedEventArgs e) => new ExpertSystemWindow().Show();

        private void OpenKbEditorWin(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            new KnowledgeBaseEditorWindow().Show();
        }

        private void OnLogoutClick(object? sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}