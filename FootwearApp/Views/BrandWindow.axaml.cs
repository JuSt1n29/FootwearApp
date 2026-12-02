using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp
{
    public partial class BrandWindow : Window
    {
        private readonly BrandRep repo = new BrandRep();
        private readonly CountryRep countryRepo = new CountryRep();
        private List<CountryTable> countries = new List<CountryTable>();
        private List<BrandTable> allBrands = new List<BrandTable>();

        public BrandWindow()
        {
            InitializeComponent();
            EditPanel.IsVisible = Session.IsAdmin;
            Opened += (_, _) =>
            {
                try
                {
                    if (Session.IsAdmin)
                    {
                        countries = countryRepo.GetAll().ToList();
                        CountryCombo.ItemsSource = countries;
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка завантаження BrandWindow: " + ex.Message);
                }
            };
        }

        private void LoadData()
        {
            allBrands = repo.GetAll().ToList();
            PopulateCountryFilter();
            ApplyFilters();
        }

        private void PopulateCountryFilter()
        {
            var countryNames = new List<string> { "Всі" };
            countryNames.AddRange(allBrands
                .Select(b => b.country_name)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .OrderBy(c => c));

            FilterCountryCombo.ItemsSource = countryNames;
            FilterCountryCombo.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (MainDataGrid == null) return;

            string sortTag = (SortCombo?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "default";

            // Виклик методів сортування з репозиторію BrandRep (ЛР 4)
            IEnumerable<BrandTable> items = sortTag switch
            {
                "name_asc" => repo.GetAllSortedByName(true),
                "name_desc" => repo.GetAllSortedByName(false),
                _ => repo.GetAll()
            };

            string query = SearchBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(query))
            {
                items = items.Where(b => b.nazva.ToLower().Contains(query));
            }

            if (FilterCountryCombo?.SelectedItem is string country && country != "Всі")
            {
                items = items.Where(b => b.country_name == country);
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
            FilterCountryCombo.SelectedIndex = 0;
            SortCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (MainDataGrid.SelectedItem is BrandTable item)
            {
                NameBox.Text = item.nazva;
                UpdateIdBox.Text = item.id.ToString();
                CountryCombo.SelectedItem = countries.FirstOrDefault(c => c.nazva == item.country_name);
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

            int countryId = CountryCombo.SelectedItem is CountryTable selectedCountry ? selectedCountry.id : 0;
            int nextId = GetNextId();

            if (repo.Add(new BrandTable(nextId, name, countryId)))
            {
                LoadData();
                NameBox.Text = "";
                UpdateIdBox.Text = "";
                CountryCombo.SelectedItem = null;
            }
        }

        private void OnUpdateClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;
            string name = NameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return;

            int countryId = CountryCombo.SelectedItem is CountryTable selectedCountry ? selectedCountry.id : 0;

            if (repo.Update(new BrandTable(id, name, countryId)))
            {
                LoadData();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(UpdateIdBox.Text, out int id) || id <= 0) return;

            if (repo.Delete(new BrandTable(id, "", 0)))
            {
                LoadData();
                NameBox.Text = "";
                UpdateIdBox.Text = "";
                CountryCombo.SelectedItem = null;
            }
        }
    }
}