using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using TestSCIProductAPI.Models;

namespace TestSCIProductAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string is missing.");
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<Product>("sp_GetProducts", commandType: CommandType.StoredProcedure);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<Product>(
            "sp_GetProductById", 
            new { Id = id }, 
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> AddAsync(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("Name", product.Name);
        parameters.Add("Description", product.Description);
        parameters.Add("Price", product.Price);

        // We use ExecuteScalarAsync because our SP returns the SCOPE_IDENTITY()
        return await connection.ExecuteScalarAsync<int>(
            "sp_InsertProduct", 
            parameters, 
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("Id", product.Id);
        parameters.Add("Name", product.Name);
        parameters.Add("Description", product.Description);
        parameters.Add("Price", product.Price);

        await connection.ExecuteAsync("sp_UpdateProduct", parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync("sp_DeleteProduct", new { Id = id }, commandType: CommandType.StoredProcedure);
    }
}