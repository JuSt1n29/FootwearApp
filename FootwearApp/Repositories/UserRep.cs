using System;
using System.Collections.Generic;
using FootwearApp.Tables;

namespace FootwearApp.Repositories
{
    internal class UserRep : IRepository<UserTable>
    {
        private readonly DB db = DB.getInstance();

        private static string Esc(string? val) => (val ?? "").Replace("'", "''");

        public UserTable? GetbyID(int id)
        {
            foreach (var u in GetAll())
                if (u.id == id) return u;
            return null;
        }

        public UserTable? Authenticate(string login, string password)
        {
            try
            {
                string sql = $"SELECT id, login, password, role FROM users WHERE login = '{Esc(login.Trim())}' LIMIT 1;";
                using var reader = db.execSelect(sql);
                if (reader != null && reader.Read())
                {
                    var user = new UserTable
                    {
                        id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                        login = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                        password = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? "",
                        role = reader.IsDBNull(3) ? "user" : reader.GetValue(3).ToString() ?? "user"
                    };

                    try
                    {
                        if (BCrypt.Net.BCrypt.Verify(password, user.password))
                            return user;
                    }
                    catch
                    {
                        // Резервная проверка для старых незашифрованных паролей до их обновления в админке
                        if (user.password == password)
                            return user;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }

        public IEnumerable<UserTable> GetAll()
        {
            var list = new List<UserTable>();
            try
            {
                using var reader = db.execSelect("SELECT id, login, password, role FROM users;");
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        list.Add(new UserTable
                        {
                            id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)),
                            login = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString() ?? "",
                            password = reader.IsDBNull(2) ? "" : reader.GetValue(2).ToString() ?? "",
                            role = reader.IsDBNull(3) ? "user" : reader.GetValue(3).ToString() ?? "user"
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

        public bool Add(UserTable entity)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(entity.password, 12);
            return db.execSql($"INSERT INTO users (login, password, role) VALUES ('{Esc(entity.login.Trim())}', '{Esc(hash)}', '{Esc(entity.role)}');");
        }

        public bool Update(UserTable entity)
        {
            if (!string.IsNullOrWhiteSpace(entity.password))
            {
                string hash = entity.password.StartsWith("$2")
                    ? entity.password
                    : BCrypt.Net.BCrypt.HashPassword(entity.password, 12);

                return db.execSql($"UPDATE users SET login = '{Esc(entity.login.Trim())}', password = '{Esc(hash)}', role = '{Esc(entity.role)}' WHERE id = {entity.id};");
            }

            return db.execSql($"UPDATE users SET login = '{Esc(entity.login.Trim())}', role = '{Esc(entity.role)}' WHERE id = {entity.id};");
        }

        public bool Delete(UserTable entity)
        {
            return db.execSql($"DELETE FROM users WHERE id = {entity.id};");
        }
    }
}