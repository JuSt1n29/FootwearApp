    using System;
using System.Collections.Generic;
using System.Linq;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class FactRep : IRepository<FactTable>
    {
        private readonly DB db = DB.getInstance();
        private static string Esc(string? val) => (val ?? "").Replace("'", "''");

        public FactTable? GetbyID(int id) => GetAll().FirstOrDefault(x => x.id == id);

        public IEnumerable<FactTable> GetAll()
        {
            var list = new List<FactTable>();
            try
            {
                using var reader = db.execSelect("SELECT id, var_name, category, description FROM kb_facts ORDER BY category, id;");
                if (reader == null) return list;

                while (reader.Read())
                {
                    list.Add(new FactTable
                    {
                        id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                        var_name = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                        category = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? "",
                        description = reader.IsDBNull(3) ? "" : reader.GetValue(3).ToString() ?? ""
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка читання kb_facts: " + ex.Message);
            }
            return list;
        }

        public bool Add(FactTable entity) =>
            db.execSql($"INSERT INTO kb_facts (var_name, category, description) VALUES ('{Esc(entity.var_name.Trim())}', '{Esc(entity.category.Trim())}', '{Esc(entity.description.Trim())}');");

        public bool Update(FactTable entity) =>
            db.execSql($"UPDATE kb_facts SET var_name = '{Esc(entity.var_name.Trim())}', category = '{Esc(entity.category.Trim())}', description = '{Esc(entity.description.Trim())}' WHERE id = {entity.id};");

        public bool Delete(FactTable entity) =>
            db.execSql($"DELETE FROM kb_facts WHERE id = {entity.id};");
    }
}