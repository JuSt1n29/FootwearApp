using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FootwearApp.Repositories;
using FootwearApp.Tables;

namespace FootwearApp
{
    public partial class FootwearCatalogWindow : Window
    {
        private readonly FootwearCatalogRep repo = new FootwearCatalogRep();
        private List<FootwearCatalogTable> allItems = new List<FootwearCatalogTable>();

        public FootwearCatalogWindow()
        {
            InitializeComponent();
            ApplyRolePermissions();

            Opened += (_, _) =>
            {
                try
                {
                    if (Session.IsAdmin)
                    {
                        LoadLookups();
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка завантаження FootwearCatalogWindow: " + ex.Message);
                }
            };
        }

        private void ApplyRolePermissions()
        {
            // Гість: тільки перегляд таблиці (без пошуку/фільтрів та без редагування)
            SearchFilterPanel.IsVisible = !Session.IsGuest;
            // Адмін: може редагувати; user та guest — не бачать панель CRUD
            CrudPanel.IsVisible = Session.IsAdmin;
        }

        private void LoadLookups()
        {
            BrandCombo.ItemsSource = new BrandRep().GetAll().ToList();
            ShoeTypeCombo.ItemsSource = new ShoeTypeRep().GetAll().ToList();
            AudienceCombo.ItemsSource = new AudienceRep().GetAll().ToList();
            CategoryCombo.ItemsSource = new CategoryRep().GetAll().ToList();
            CountryCombo.ItemsSource = new CountryRep().GetAll().ToList();
            StyleCombo.ItemsSource = new StyleRep().GetAll().ToList();
            SoleCombo.ItemsSource = new SoleRep().GetAll().ToList();

            var materials = new MaterialRep().GetAll().ToList();
            UpperMatCombo.ItemsSource = materials;
            LiningMatCombo.ItemsSource = materials;
            SoleMatCombo.ItemsSource = materials;
        }

        private void LoadData()
        {
            allItems = repo.GetAll().ToList();
            PopulateFilterCombos();
            ApplyFilters();
        }

        private void PopulateFilterCombos()
        {
            var brands = new List<string> { "Всі" };
            brands.AddRange(allItems.Select(x => x.brand_name).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x));
            FilterBrandCombo.ItemsSource = brands;
            FilterBrandCombo.SelectedIndex = 0;

            var categories = new List<string> { "Всі" };
            categories.AddRange(allItems.Select(x => x.category_name).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x));
            FilterCategoryCombo.ItemsSource = categories;
            FilterCategoryCombo.SelectedIndex = 0;

            var countries = new List<string> { "Всі" };
            countries.AddRange(allItems.Select(x => x.country_name).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x));
            FilterCountryCombo.ItemsSource = countries;
            FilterCountryCombo.SelectedIndex = 0;

            var seasons = new List<string> { "Всі", "Крім літнього", "Зима або Демісезон" };
            seasons.AddRange(allItems.Select(x => x.season).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x));
            FilterSeasonCombo.ItemsSource = seasons;
            FilterSeasonCombo.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (MainDataGrid == null) return;

            string query = SearchBox?.Text?.Trim() ?? "";
            string? brand = FilterBrandCombo?.SelectedItem as string;
            string? category = FilterCategoryCombo?.SelectedItem as string;
            string? country = FilterCountryCombo?.SelectedItem as string;
            string? seasonMode = FilterSeasonCombo?.SelectedItem as string;
            string sortBy = (SortCombo?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "default";

            int? minPrice = int.TryParse(MinPriceBox?.Text?.Trim(), out int minP) && minP > 0 ? minP : null;
            int? maxPrice = int.TryParse(MaxPriceBox?.Text?.Trim(), out int maxP) && maxP > 0 ? maxP : null;
            int? minWarranty = int.TryParse(MinWarrantyBox?.Text?.Trim(), out int minW) && minW > 0 ? minW : null;
            bool onlyMembrane = FilterMembraneCheck?.IsChecked == true;

            var result = repo.SearchAndSort(
                nameQuery: query,
                brand: brand,
                category: category,
                seasonMode: seasonMode,
                country: country,
                minPrice: minPrice,
                maxPrice: maxPrice,
                minWarranty: minWarranty,
                onlyWithMembrane: onlyMembrane,
                sortBy: sortBy
            ).ToList();

            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = result;
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnFilterSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnFilterCheckChanged(object? sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnResetFiltersClick(object? sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            FilterBrandCombo.SelectedIndex = 0;
            FilterCategoryCombo.SelectedIndex = 0;
            FilterCountryCombo.SelectedIndex = 0;
            FilterSeasonCombo.SelectedIndex = 0;
            MinPriceBox.Text = "";
            MaxPriceBox.Text = "";
            MinWarrantyBox.Text = "";
            FilterMembraneCheck.IsChecked = false;
            SortCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin) return;

            if (MainDataGrid.SelectedItem is FootwearCatalogTable item)
            {
                ArticleBox.Text = item.article.ToString();
                NameBox.Text = item.name;
                PriceBox.Text = item.price.ToString();
                ColorBox.Text = item.color;
                SizesBox.Text = item.sizes;
                SeasonBox.Text = item.season;
                ShaftHeightBox.Text = item.shaft_height;
                WidthFitBox.Text = item.width_fit;
                FastenerBox.Text = item.fastener;
                CollectionBox.Text = item.collection;
                WarrantyBox.Text = item.warranty_months.ToString();
                MembraneCheck.IsChecked = item.membrane == "Мембрана є";

                SelectComboByName(BrandCombo, item.brand_name);
                SelectComboByName(ShoeTypeCombo, item.shoe_type_name);
                SelectComboByName(AudienceCombo, item.audience_name);
                SelectComboByName(CategoryCombo, item.category_name);
                SelectComboByName(CountryCombo, item.country_name);
                SelectComboByName(StyleCombo, item.style_name);
                SelectComboByName(SoleCombo, item.sole_name);
                SelectComboByName(UpperMatCombo, item.upper_material_name);
                SelectComboByName(LiningMatCombo, item.lining_material_name);
                SelectComboByName(SoleMatCombo, item.sole_material_name);
            }
        }

        private static void SelectComboByName(ComboBox combo, string targetName)
        {
            if (combo.ItemsSource is IEnumerable items)
            {
                foreach (var obj in items)
                {
                    var prop = obj.GetType().GetProperty("nazva");
                    if (prop?.GetValue(obj)?.ToString() == targetName)
                    {
                        combo.SelectedItem = obj;
                        return;
                    }
                }
            }
            combo.SelectedItem = null;
        }

        private static int GetSelectedId(ComboBox combo)
        {
            if (combo.SelectedItem == null) return 0;
            var prop = combo.SelectedItem.GetType().GetProperty("id");
            return prop != null ? Convert.ToInt32(prop.GetValue(combo.SelectedItem)) : 0;
        }

        private FootwearCatalogTable? BuildEntityFromForm()
        {
            if (!int.TryParse(ArticleBox.Text?.Trim(), out int article) || article <= 0) return null;
            string name = NameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return null;

            if (!int.TryParse(PriceBox.Text?.Trim(), out int price) || price <= 0) return null;

            int.TryParse(WarrantyBox.Text?.Trim(), out int warranty);
            if (warranty < 0) warranty = 0;

            return new FootwearCatalogTable
            {
                article = article,
                name = name,
                color = ColorBox.Text?.Trim() ?? "",
                sizes = SizesBox.Text?.Trim() ?? "",
                season = SeasonBox.Text?.Trim() ?? "",
                price = price,
                shaft_height = ShaftHeightBox.Text?.Trim() ?? "",
                width_fit = WidthFitBox.Text?.Trim() ?? "",
                fastener = FastenerBox.Text?.Trim() ?? "",
                collection = CollectionBox.Text?.Trim() ?? "",
                warranty_months = warranty,
                has_membrane = MembraneCheck.IsChecked == true ? 1 : 0,
                id_brand = GetSelectedId(BrandCombo),
                id_shoe_type = GetSelectedId(ShoeTypeCombo),
                id_audience = GetSelectedId(AudienceCombo),
                id_category = GetSelectedId(CategoryCombo),
                id_country = GetSelectedId(CountryCombo),
                id_style = GetSelectedId(StyleCombo),
                id_sole_type = GetSelectedId(SoleCombo),
                id_upper_material = GetSelectedId(UpperMatCombo),
                id_lining_material = GetSelectedId(LiningMatCombo),
                id_sole_material = GetSelectedId(SoleMatCombo)
            };
        }

        private void ClearForm()
        {
            ArticleBox.Text = "";
            NameBox.Text = "";
            PriceBox.Text = "";
            ColorBox.Text = "";
            SizesBox.Text = "";
            SeasonBox.Text = "";
            ShaftHeightBox.Text = "";
            WidthFitBox.Text = "";
            FastenerBox.Text = "";
            CollectionBox.Text = "";
            WarrantyBox.Text = "";
            MembraneCheck.IsChecked = false;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            var entity = BuildEntityFromForm();
            if (entity == null) return;

            if (repo.Add(entity))
            {
                LoadData();
                ClearForm();
            }
        }

        private void OnUpdateClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            var entity = BuildEntityFromForm();
            if (entity == null) return;

            if (repo.Update(entity))
            {
                LoadData();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin) return;
            if (!int.TryParse(ArticleBox.Text?.Trim(), out int article) || article <= 0) return;

            if (repo.Delete(new FootwearCatalogTable { article = article }))
            {
                LoadData();
                ClearForm();
            }
        }
    }
}