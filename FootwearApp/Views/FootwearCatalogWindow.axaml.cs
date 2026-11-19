using System;
using System.Collections;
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

        public FootwearCatalogWindow()
        {
            InitializeComponent();
            Opened += (_, _) =>
            {
                try
                {
                    LoadLookups();
                    LoadData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка завантаження FootwearCatalogWindow: " + ex.Message);
                }
            };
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
            MainDataGrid.ItemsSource = null;
            MainDataGrid.ItemsSource = repo.GetAll();
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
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

            // В БД стоїть CHECK (price > 0)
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
            var entity = BuildEntityFromForm();
            if (entity == null) return;

            if (repo.Update(entity))
            {
                LoadData();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ArticleBox.Text?.Trim(), out int article) || article <= 0) return;

            if (repo.Delete(new FootwearCatalogTable { article = article }))
            {
                LoadData();
                ClearForm();
            }
        }
    }
}