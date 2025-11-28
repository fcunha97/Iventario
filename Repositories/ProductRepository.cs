using InventoryApi.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InventoryApi.Repositories
{
    public class ProductRepository
    {
        private readonly string _conn;
        public ProductRepository(IConfiguration configuration)
        {
            _conn = configuration.GetConnectionString("SqlServer");
        }

        public IEnumerable<Product> GetAll()
        {
            var list = new List<Product>();
            using var conn = new SqlConnection(_conn);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Description, Quantity, Price FROM Products", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Product
                {
                    Id = (int)rdr["Id"],
                    Name = (string)rdr["Name"],
                    Description = rdr["Description"] == DBNull.Value ? null : (string)rdr["Description"],
                    Quantity = (int)rdr["Quantity"],
                    Price = (decimal)rdr["Price"]
                });
            }
            return list;
        }

        public Product? GetById(int id)
        {
            using var conn = new SqlConnection(_conn);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Description, Quantity, Price FROM Products WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return new Product
                {
                    Id = (int)rdr["Id"],
                    Name = (string)rdr["Name"],
                    Description = rdr["Description"] == DBNull.Value ? null : (string)rdr["Description"],
                    Quantity = (int)rdr["Quantity"],
                    Price = (decimal)rdr["Price"]
                };
            }
            return null;
        }

        public int Create(Product p)
        {
            using var conn = new SqlConnection(_conn);
            conn.Open();
            using var cmd = new SqlCommand(@"INSERT INTO Products (Name, Description, Quantity, Price)
                                            OUTPUT INSERTED.Id
                                            VALUES (@name, @desc, @qty, @price)", conn);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@qty", p.Quantity);
            cmd.Parameters.AddWithValue("@price", p.Price);
            var id = (int)cmd.ExecuteScalar();
            return id;
        }

        public bool Update(int id, Product p)
        {
            using var conn = new SqlConnection(_conn);
            conn.Open();
            using var cmd = new SqlCommand(@"UPDATE Products SET Name=@name, Description=@desc, Quantity=@qty, Price=@price WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@qty", p.Quantity);
            cmd.Parameters.AddWithValue("@price", p.Price);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = new SqlConnection(_conn);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Products WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
