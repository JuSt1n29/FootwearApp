using System;
using System.Collections.Generic;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class FootwearCatalogRep : IRepository<FootwearCatalogTable>
    {
        private readonly DB db = DB.getInstance();

        public FootwearCatalogTable? GetbyID(int id)
        {
            foreach (var item in GetAll())
                if (item.article == id) return item;
            return null;
        }

        private static string Esc(string? val) => (val ?? "").Replace("'", "''");
        private static string NullableFk(int id) => id > 0 ? id.ToString() : "NULL";

        public IEnumerable<FootwearCatalogTable> GetAll()
        {
            var list = new List<FootwearCatalogTable>();
            try
            {
                using var reader = db.execSelect(
                    "SELECT article, name, color, sizes, season, price, " +
                    "shaft_height, width_fit, fastener, collection, warranty_months, " +
                    "shoe_type_name, audience_name, brand_name, upper_material_name, " +
                    "lining_material_name, sole_material_name, category_name, country_name, " +
                    "sole_name, style_name, membrane " +
                    "FROM footwear_catalog_view;");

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