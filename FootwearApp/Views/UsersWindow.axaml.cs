using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp
{
    public partial class UsersWindow : Window
    {
        private readonly UserRep repo = new UserRep();
        private List<UserTable> allUsers = new List<UserTable>();

        public UsersWindow()
        {
            InitializeComponent();
            EditPanel.IsVisible = Session.IsAdmin;

            Opened += (_, _) =>
            {
                if (!Session.IsAdmin)
                {
                    Close();
                    return;
                }

                try
                {
                    LoadData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка завантаження UsersWindow: " + ex.Message);
                }
            };
        }

        private void LoadData()
        {
            allUsers = repo.GetAll().ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (MainDataGrid == null) return;

            IEnumerable<UserTable> items = allUsers;

            string query = SearchBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(query))
            {
                items = items.Where(u => u.login.ToLower().Contains(query));
            }

            string roleTag = (FilterRoleCombo?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "all";
            if (roleTag != "all")
            {
                items = items.Where(u => u.role.Equals(roleTag, StringComparison.OrdinalIgnoreCase));
            }

            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = items.ToList();
        }

        private void OnFilterChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnSelectionFilterChanged(object? sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnResetFiltersClick(object? sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            FilterRoleCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (MainDataGrid.SelectedItem is UserTable item)
            {
                LoginBox.Text = item.login;
                PasswordBox.Text = ""; // Не подставляем хеш в поле пароля
                UpdateIdBox.Text = item.id.ToString();
                RoleCombo.SelectedIndex = item.role == "admin" ? 1 : 0;
            }
        }

        private string GetSelectedRole()
        {
            return (RoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "user";
        }

        private void ClearForm()
        {
            LoginBox.Text = "";
            PasswordBox.Text = "";
            UpdateIdBox.Text = "";
            RoleCombo.SelectedIndex = 0;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;

            string login = LoginBox.Text?.Trim() ?? "";
            string password = PasswordBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) return;

            if (repo.Add(new UserTable(0, login, password, GetSelectedRole())))
            {
                LoadData();
                ClearForm();
            }
        }

        private void OnUpdateClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;

            string login = LoginBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(login)) return;

            string password = PasswordBox.Text?.Trim() ?? "";

            if (repo.Update(new UserTable(id, login, password, GetSelectedRole())))
            {
                LoadData();
                PasswordBox.Text = "";
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;

            if (repo.Delete(new UserTable(id, "", "", "")))
            {
                LoadData();
                ClearForm();
            }
        }
    }
}