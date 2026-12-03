using System;
using System.Collections.Generic;
using System.Linq;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    public class RuleRep : IRepository<RuleTable>
    {
        private readonly DB db = DB.getInstance();
        private static string Esc(string? val) => (val ?? "").Replace("'", "''");

        public RuleTable? GetbyID(int id) => GetAll().FirstOrDefault(x => x.id == id);

        public IEnumerable<RuleTable> GetAll()
        {
            var list = new List<RuleTable>();
            try
            {
                using var reader = db.execSelect("SELECT id, condition_expr, conclusion, priority FROM kb_rules ORDER BY priority DESC, id ASC;");
                if (reader == null) return list;

                while (reader.Read())
                {
                    list.Add(new RuleTable
                    {
                        id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                        condition_expr = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                        conclusion = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? "",
                        priority = reader.IsDBNull(3) ? 1 : Convert.ToInt32(reader.GetValue(3))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка читання kb_rules: " + ex.Message);
            }
            return list;
        }

        public bool Add(RuleTable entity) =>
            db.execSql($"INSERT INTO kb_rules (condition_expr, conclusion, priority) VALUES ('{Esc(entity.condition_expr.Trim())}', '{Esc(entity.conclusion.Trim())}', {entity.priority});");

        public bool Update(RuleTable entity) =>
            db.execSql($"UPDATE kb_rules SET condition_expr = '{Esc(entity.condition_expr.Trim())}', conclusion = '{Esc(entity.conclusion.Trim())}', priority = {entity.priority} WHERE id = {entity.id};");

        public bool Delete(RuleTable entity) =>
            db.execSql($"DELETE FROM kb_rules WHERE id = {entity.id};");
    }
}