using MyProject.Application.Interfaces;
using MyProject.Domain.Entities;
using Dapper;
using System.Data;

using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MyProject.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task AddAsync(Product product)
        {
            using var db = Connection;
            string sql = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";
            await db.ExecuteAsync(sql, product);
        }

        public async Task DeleteAsync(int id)
        {
            using var db = Connection;
            string sql = "DELETE FROM Products WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<List<Product>> GetAllAsync()
        {
            using var db = Connection;
            string sql = "SELECT * FROM Products";
            var products = await db.QueryAsync<Product>(sql);
            return products.ToList();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            using var db = Connection;
            string sql = "SELECT * FROM Products WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task UpdateAsync(Product product)
        {
            using var db = Connection;
            string sql = "UPDATE Products SET Name=@Name, Price=@Price WHERE Id=@Id";
            await db.ExecuteAsync(sql, product);
        }
    }
}
