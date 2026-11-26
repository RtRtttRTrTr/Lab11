using System.Collections.Generic;
using Npgsql;
using NpgsqlTypes;

namespace Lab11
{
    public class ProductRepository
    {
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            using (var cmd = new NpgsqlCommand("SELECT Id, Name, Price FROM Products ORDER BY Id", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Product { Id = r.GetInt32(0), Name = r.GetString(1), Price = r.GetDecimal(2) });
                    }
                }
            }
            return list;
        }

        public int Delete(int id)
        {
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            using (var cmd = new NpgsqlCommand("DELETE FROM Products WHERE Id = @Id", conn))
            {
                cmd.Parameters.Add("@Id", NpgsqlDbType.Integer).Value = id;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public void Add(string name, decimal price)
        {
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            using (var cmd = new NpgsqlCommand("INSERT INTO Products (Name, Price) VALUES (@Name, @Price)", conn))
            {
                cmd.Parameters.Add("@Name", NpgsqlDbType.Varchar).Value = name;
                cmd.Parameters.Add("@Price", NpgsqlDbType.Numeric).Value = price;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int id, string name, decimal price)
        {
            using (var conn = new NpgsqlConnection(Database.ConnectionString))
            using (var cmd = new NpgsqlCommand("UPDATE Products SET Name = @Name, Price = @Price WHERE Id = @Id", conn))
            {
                cmd.Parameters.Add("@Id", NpgsqlDbType.Integer).Value = id;
                cmd.Parameters.Add("@Name", NpgsqlDbType.Varchar).Value = name;
                cmd.Parameters.Add("@Price", NpgsqlDbType.Numeric).Value = price;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}