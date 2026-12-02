using System;
using System.Collections.Generic;
using System.Linq;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class BrandRep : IRepository<BrandTable>
    {
        private readonly DB db = DB.getInstance();

        private const string BaseSelect = "SELECT id, brand_name, country_name FROM brand_view";

        private static string Esc(string? val) => (val ?? "").Replace("'", "''");
        private static string NullableFk(int id) => id > 0 ? id.ToString() : "NULL";

        private List<BrandTable> ExecuteBrandQuery(string sql)
        {
            var list = new List<BrandTable>();
            try
            {
                using var reader = db.execSelect(sql);
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        list.Add(new BrandTable
                        {
                            id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                            nazva = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                            country_name = reader.FieldCount > 2 && !reader.IsDBNull(2)
                                ? reader.GetValue(2).ToString() ?? ""
                                : ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public BrandTable? GetbyID(int id) =>
            ExecuteBrandQuery($"{BaseSelect} WHERE id = {id};").FirstOrDefault();

        public IEnumerable<BrandTable> GetAll() =>
            ExecuteBrandQuery($"{BaseSelect};");

        // ================= МЕТОДИ СОРТУВАННЯ ТА ПОШУКУ (ЛР 4) =================

        // Бренди по алфавіту (ASC) або проти алфавіту (DESC)
        public IEnumerable<BrandTable> GetAllSortedByName(bool ascending = true)
        {
            string dir = ascending ? "ASC" : "DESC";
            return ExecuteBrandQuery($"{BaseSelect} ORDER BY brand_name {dir};");
        }

        // Бренди з певних країн за списком ID (WHERE id_country IN (...))
        public IEnumerable<BrandTable> FindByCountryIds(params int[] countryIds)
        {
            if (countryIds == null || countryIds.Length == 0) return GetAll();
            string ids = string.Join(", ", countryIds);
            return ExecuteBrandQuery($"SELECT id, name FROM brand WHERE id_country IN ({ids});");
        }

        // Комбінований пошук за назвою/країною та сортування для BrandWindow
        public IEnumerable<BrandTable> SearchAndSort(
            string? nameQuery = null,
            string? countryName = null,
            string sortBy = "default")
        {
            var conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(nameQuery))
                conditions.Add($"brand_name LIKE '%{Esc(nameQuery.Trim())}%'");

            if (!string.IsNullOrWhiteSpace(countryName) && countryName != "Всі")
                conditions.Add($"country_name = '{Esc(countryName)}'");

            string whereClause = conditions.Count > 0
                ? " WHERE " + string.Join(" AND ", conditions)
                : "";

            string orderClause = sortBy switch
            {
                "name_asc" => " ORDER BY brand_name ASC",
                "name_desc" => " ORDER BY brand_name DESC",
                _ => ""
            };

            return ExecuteBrandQuery($"{BaseSelect}{whereClause}{orderClause};");
        }

        // ================= CRUD =================

        public bool Add(BrandTable entity)
        {
            return db.execSql($"INSERT INTO brand (id, name, id_country) VALUES ({entity.id}, '{Esc(entity.nazva)}', {NullableFk(entity.id_country)});");
        }

        public bool Update(BrandTable entity)
        {
            return db.execSql($"UPDATE brand SET name = '{Esc(entity.nazva)}', id_country = {NullableFk(entity.id_country)} WHERE id = {entity.id};");
        }

        public bool Delete(BrandTable entity)
        {
            return db.execSql($"DELETE FROM brand WHERE id = {entity.id};");
        }
    }
}