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
            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = repo.GetAll();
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