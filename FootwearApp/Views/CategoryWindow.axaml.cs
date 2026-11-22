using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp
{
    public partial class CategoryWindow : Window
    {
        private CategoryRep repo = new CategoryRep();

        public CategoryWindow()
        {
            InitializeComponent();
            EditPanel.IsVisible = Session.IsAdmin;
            LoadData();
        }

        private void LoadData()
        {
            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = repo.GetAll();
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (MainDataGrid.SelectedItem is CategoryTable item)
            {
                NameBox.Text = item.nazva;
                UpdateIdBox.Text = item.id.ToString();
            }
        }

        private int GetNextId()
        {
            int maxId = 0;
            foreach (var item in repo.GetAll())
            {
                if (item.id > maxId) maxId = item.id;
            }
            return maxId + 1;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            string name = NameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return;
            int nextId = GetNextId();
            if (repo.Add(new CategoryTable(nextId, name)))
            {
                LoadData();
                NameBox.Text = "";
                UpdateIdBox.Text = "";
            }
        }

        private void OnUpdateClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;
            string name = NameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return;
            if (repo.Update(new CategoryTable(id, name))) LoadData();
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;
            if (repo.Delete(new CategoryTable(id, "")))
            {
                LoadData();
                NameBox.Text = "";
                UpdateIdBox.Text = "";
            }
        }
    }
}