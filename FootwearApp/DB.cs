using MySqlConnector;
using System;
using System.Data;

namespace FootwearApp
{
    public class DB
    {
        private readonly string connectionString = "Server=localhost;Database=footwear_catalog;Uid=root;Pwd=root;";
        private static DB? instance = null;

        private DB() { }

        public static DB getInstance()
        {
            instance ??= new DB();
            return instance;
        }

        public bool execSql(string cmdtext)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                using var cmd = new MySqlCommand(cmdtext, conn);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                return false;
            }
        }

        public MySqlDataReader? execSelect(string cmdtext)
        {
            MySqlConnection? conn = null;
            try
            {
                conn = new MySqlConnection(connectionString);
                conn.Open();
                var cmd = new MySqlCommand(cmdtext, conn);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Select Error: " + ex.Message);
                conn?.Dispose();
                return null;
            }
        }

        public object? execScalar(string cmdtext)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                using var cmd = new MySqlCommand(cmdtext, conn);
                return cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Scalar Error: " + ex.Message);
                return null;
            }
        }
    }
}