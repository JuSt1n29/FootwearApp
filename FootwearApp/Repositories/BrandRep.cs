using System;
using System.Collections.Generic;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class BrandRep : IRepository<BrandTable>
    {
        private readonly DB db = DB.getInstance();

        private static string Esc(string? val) => (val ?? "").Replace("'", "''");
        private static string NullableFk(int id) => id > 0 ? id.ToString() : "NULL";

        public BrandTable? GetbyID(int id)
        {
            foreach (var b in GetAll())
                if (b.id == id) return b;
            return null;
        }

        public IEnumerable<BrandTable> GetAll()
        {
            var list = new List<BrandTable>();
            try
            {
                using var reader = db.execSelect("SELECT id, brand_name, country_name FROM brand_view;");
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        list.Add(new BrandTable
                        {
                            id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                            nazva = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                            country_name = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? ""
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