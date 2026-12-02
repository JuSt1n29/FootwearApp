using System;
using System.Collections.Generic;
using System.Linq;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class FootwearCatalogRep : IRepository<FootwearCatalogTable>
    {
        private readonly DB db = DB.getInstance();

        private const string BaseSelect =
            "SELECT article, name, color, sizes, season, price, " +
            "shaft_height, width_fit, fastener, collection, warranty_months, " +
            "shoe_type_name, audience_name, brand_name, upper_material_name, " +
            "lining_material_name, sole_material_name, category_name, country_name, " +
            "sole_name, style_name, membrane " +
            "FROM footwear_catalog_view";

        private static string Esc(string? val) => (val ?? "").Replace("'", "''");
        private static string NullableFk(int id) => id > 0 ? id.ToString() : "NULL";

        private List<FootwearCatalogTable> ExecuteViewQuery(string sql)
        {
            var list = new List<FootwearCatalogTable>();
            try
            {
                using var reader = db.execSelect(sql);
                if (reader == null) return list;

                while (reader.Read())
                {
                    list.Add(new FootwearCatalogTable
                    {
                        article = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                        name = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                        color = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? "",
                        sizes = reader.IsDBNull(3) ? "" : reader.GetValue(3).ToString() ?? "",
                        season = reader.IsDBNull(4) ? "" : reader.GetValue(4).ToString() ?? "",
                        price = reader.IsDBNull(5) ? 0 : Convert.ToInt32(reader.GetValue(5)),
                        shaft_height = reader.IsDBNull(6) ? "" : reader.GetValue(6).ToString() ?? "",
                        width_fit = reader.IsDBNull(7) ? "" : reader.GetValue(7).ToString() ?? "",
                        fastener = reader.IsDBNull(8) ? "" : reader.GetValue(8).ToString() ?? "",
                        collection = reader.IsDBNull(9) ? "" : reader.GetValue(9).ToString() ?? "",
                        warranty_months = reader.IsDBNull(10) ? 0 : Convert.ToInt32(reader.GetValue(10)),
                        shoe_type_name = reader.IsDBNull(11) ? "" : reader.GetValue(11).ToString() ?? "",
                        audience_name = reader.IsDBNull(12) ? "" : reader.GetValue(12).ToString() ?? "",
                        brand_name = reader.IsDBNull(13) ? "" : reader.GetValue(13).ToString() ?? "",
                        upper_material_name = reader.IsDBNull(14) ? "" : reader.GetValue(14).ToString() ?? "",
                        lining_material_name = reader.IsDBNull(15) ? "" : reader.GetValue(15).ToString() ?? "",
                        sole_material_name = reader.IsDBNull(16) ? "" : reader.GetValue(16).ToString() ?? "",
                        category_name = reader.IsDBNull(17) ? "" : reader.GetValue(17).ToString() ?? "",
                        country_name = reader.IsDBNull(18) ? "" : reader.GetValue(18).ToString() ?? "",
                        sole_name = reader.IsDBNull(19) ? "" : reader.GetValue(19).ToString() ?? "",
                        style_name = reader.IsDBNull(20) ? "" : reader.GetValue(20).ToString() ?? "",
                        membrane = reader.IsDBNull(21) ? "" : reader.GetValue(21).ToString() ?? ""
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public IEnumerable<FootwearCatalogTable> GetAll() => ExecuteViewQuery($"{BaseSelect};");

        public FootwearCatalogTable? GetbyID(int id) =>
            ExecuteViewQuery($"{BaseSelect} WHERE article = {id};").FirstOrDefault();

        // ================= МЕТОДИ СОРТУВАННЯ (ЛР 4) =================

        public IEnumerable<FootwearCatalogTable> SortByPriceAsc() =>
            ExecuteViewQuery($"{BaseSelect} ORDER BY price ASC;");

        public IEnumerable<FootwearCatalogTable> SortByPriceDesc() =>
            ExecuteViewQuery($"{BaseSelect} ORDER BY price DESC;");

        public IEnumerable<FootwearCatalogTable> SortByWarrantyDescPriceAsc() =>
            ExecuteViewQuery($"{BaseSelect} ORDER BY warranty_months DESC, price ASC;");

        public IEnumerable<FootwearCatalogTable> SortByBrandAndModelAsc() =>
            ExecuteViewQuery($"{BaseSelect} ORDER BY brand_name ASC, name ASC;");

        // ================= МЕТОДИ ПОШУКУ ТА ФІЛЬТРАЦІЇ (ЛР 4) =================

        public IEnumerable<FootwearCatalogTable> FindByNameContains(string text) =>
            ExecuteViewQuery($"{BaseSelect} WHERE name LIKE '%{Esc(text)}%';");

        public IEnumerable<FootwearCatalogTable> FindByNameStartsWith(string prefix) =>
            ExecuteViewQuery($"{BaseSelect} WHERE name LIKE '{Esc(prefix)}%';");

        public IEnumerable<FootwearCatalogTable> FindByNameEndsWith(string suffix) =>
            ExecuteViewQuery($"{BaseSelect} WHERE name LIKE '%{Esc(suffix)}';");

        public IEnumerable<FootwearCatalogTable> FindByExactPrice(int price) =>
            ExecuteViewQuery($"{BaseSelect} WHERE price = {price};");

        public IEnumerable<FootwearCatalogTable> FindByPriceRange(int minPrice, int maxPrice) =>
            ExecuteViewQuery($"{BaseSelect} WHERE price BETWEEN {minPrice} AND {maxPrice};");

        public IEnumerable<FootwearCatalogTable> FindCheaperThan(int maxPrice) =>
            ExecuteViewQuery($"{BaseSelect} WHERE price < {maxPrice};");

        public IEnumerable<FootwearCatalogTable> FindByMinWarranty(int minMonths) =>
            ExecuteViewQuery($"{BaseSelect} WHERE warranty_months >= {minMonths};");

        public IEnumerable<FootwearCatalogTable> FindBySeason(string season) =>
            ExecuteViewQuery($"{BaseSelect} WHERE season = '{Esc(season)}';");

        public IEnumerable<FootwearCatalogTable> FindExcludeSeason(string excludedSeason) =>
            ExecuteViewQuery($"{BaseSelect} WHERE season != '{Esc(excludedSeason)}';");

        public IEnumerable<FootwearCatalogTable> FindBySeasons(params string[] seasons)
        {
            if (seasons == null || seasons.Length == 0) return GetAll();
            string inList = string.Join(", ", seasons.Select(s => $"'{Esc(s)}'"));
            return ExecuteViewQuery($"{BaseSelect} WHERE season IN ({inList});");
        }

        public IEnumerable<FootwearCatalogTable> FindByMembrane(bool hasMembrane)
        {
            string val = hasMembrane ? "Мембрана є" : "Без мембрани";
            return ExecuteViewQuery($"{BaseSelect} WHERE membrane = '{val}';");
        }

        public IEnumerable<FootwearCatalogTable> FindByMaxPriceAndMembrane(int maxPrice, bool hasMembrane)
        {
            string val = hasMembrane ? "Мембрана є" : "Без мембрани";
            return ExecuteViewQuery($"{BaseSelect} WHERE price <= {maxPrice} AND membrane = '{val}';");
        }

        public IEnumerable<FootwearCatalogTable> FindByCountryName(string countryName) =>
            ExecuteViewQuery($"{BaseSelect} WHERE country_name = '{Esc(countryName)}';");

        public IEnumerable<FootwearCatalogTable> SearchAndSort(
            string? nameQuery = null,
            string searchMode = "contains",
            string? brand = null,
            string? category = null,
            string? seasonMode = null,
            string? country = null,
            int? minPrice = null,
            int? maxPrice = null,
            int? exactPrice = null,
            int? minWarranty = null,
            bool onlyWithMembrane = false,
            string sortBy = "default")
        {
            var conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(nameQuery))
            {
                string q = Esc(nameQuery.Trim());
                switch (searchMode)
                {
                    case "starts":
                        conditions.Add($"name LIKE '{q}%'");
                        break;
                    case "ends":
                        conditions.Add($"name LIKE '%{q}'");
                        break;
                    case "article":
                        if (int.TryParse(q, out int art))
                            conditions.Add($"article = {art}");
                        else
                            conditions.Add($"CAST(article AS CHAR) LIKE '%{q}%'");
                        break;
                    default:
                        conditions.Add($"(name LIKE '%{q}%' OR CAST(article AS CHAR) LIKE '%{q}%')");
                        break;
                }
            }

            if (!string.IsNullOrWhiteSpace(brand) && brand != "Всі")
                conditions.Add($"brand_name = '{Esc(brand)}'");

            if (!string.IsNullOrWhiteSpace(category) && category != "Всі")
                conditions.Add($"category_name = '{Esc(category)}'");

            if (!string.IsNullOrWhiteSpace(country) && country != "Всі")
                conditions.Add($"country_name = '{Esc(country)}'");

            if (!string.IsNullOrWhiteSpace(seasonMode) && seasonMode != "Всі")
            {
                if (seasonMode == "Крім літнього")
                    conditions.Add("season != 'Літо'");
                else if (seasonMode == "Зима або Демісезон")
                    conditions.Add("season IN ('Зима', 'Демісезон')");
                else
                    conditions.Add($"season = '{Esc(seasonMode)}'");
            }

            if (exactPrice.HasValue && exactPrice.Value > 0)
            {
                conditions.Add($"price = {exactPrice.Value}");
            }
            else if (minPrice.HasValue && maxPrice.HasValue)
            {
                conditions.Add($"price BETWEEN {minPrice.Value} AND {maxPrice.Value}");
            }
            else if (minPrice.HasValue)
            {
                conditions.Add($"price >= {minPrice.Value}");
            }
            else if (maxPrice.HasValue)
            {
                conditions.Add($"price <= {maxPrice.Value}");
            }

            if (minWarranty.HasValue && minWarranty.Value > 0)
                conditions.Add($"warranty_months >= {minWarranty.Value}");

            if (onlyWithMembrane)
                conditions.Add("membrane = 'Мембрана є'");

            string whereClause = conditions.Count > 0
                ? " WHERE " + string.Join(" AND ", conditions)
                : "";

            string orderClause = sortBy switch
            {
                "price_asc" => " ORDER BY price ASC",
                "price_desc" => " ORDER BY price DESC",
                "warranty_price" => " ORDER BY warranty_months DESC, price ASC",
                "brand_model" => " ORDER BY brand_name ASC, name ASC",
                _ => ""
            };

            return ExecuteViewQuery($"{BaseSelect}{whereClause}{orderClause};");
        }

        // ================= CRUD =================

        public bool Add(FootwearCatalogTable entity)
        {
            string sql = $@"INSERT INTO footwear_catalog 
                (article, name, id_shoe_type, id_audience, id_brand, id_upper_material, 
                 id_lining_material, id_sole_material, color, sizes, season, price, 
                 id_category, id_country, id_sole_type, shaft_height, width_fit, 
                 fastener, has_membrane, id_style, collection, warranty_months) 
                VALUES (
                    {entity.article}, '{Esc(entity.name)}', {NullableFk(entity.id_shoe_type)}, {NullableFk(entity.id_audience)}, 
                    {NullableFk(entity.id_brand)}, {NullableFk(entity.id_upper_material)}, {NullableFk(entity.id_lining_material)}, 
                    {NullableFk(entity.id_sole_material)}, '{Esc(entity.color)}', '{Esc(entity.sizes)}', '{Esc(entity.season)}', 
                    {entity.price}, {NullableFk(entity.id_category)}, {NullableFk(entity.id_country)}, {NullableFk(entity.id_sole_type)}, 
                    '{Esc(entity.shaft_height)}', '{Esc(entity.width_fit)}', '{Esc(entity.fastener)}', {entity.has_membrane}, 
                    {NullableFk(entity.id_style)}, '{Esc(entity.collection)}', {entity.warranty_months}
                );";

            return db.execSql(sql);
        }

        public bool Update(FootwearCatalogTable entity)
        {
            string sql = $@"UPDATE footwear_catalog SET 
                name = '{Esc(entity.name)}',
                id_shoe_type = {NullableFk(entity.id_shoe_type)},
                id_audience = {NullableFk(entity.id_audience)},
                id_brand = {NullableFk(entity.id_brand)},
                id_upper_material = {NullableFk(entity.id_upper_material)},
                id_lining_material = {NullableFk(entity.id_lining_material)},
                id_sole_material = {NullableFk(entity.id_sole_material)},
                color = '{Esc(entity.color)}',
                sizes = '{Esc(entity.sizes)}',
                season = '{Esc(entity.season)}',
                price = {entity.price},
                id_category = {NullableFk(entity.id_category)},
                id_country = {NullableFk(entity.id_country)},
                id_sole_type = {NullableFk(entity.id_sole_type)},
                shaft_height = '{Esc(entity.shaft_height)}',
                width_fit = '{Esc(entity.width_fit)}',
                fastener = '{Esc(entity.fastener)}',
                has_membrane = {entity.has_membrane},
                id_style = {NullableFk(entity.id_style)},
                collection = '{Esc(entity.collection)}',
                warranty_months = {entity.warranty_months}
                WHERE article = {entity.article};";

            return db.execSql(sql);
        }

        public bool Delete(FootwearCatalogTable entity)
        {
            return db.execSql($"DELETE FROM footwear_catalog WHERE article = {entity.article};");
        }
    }
}