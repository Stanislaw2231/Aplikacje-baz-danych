using System.Data.SqlClient;

namespace exercise6.Repository;

public interface IProductRepository
{
    Task<bool> ProductExistsAsync(int idProduct);
    Task<decimal> GetProductPriceAsync(int idProduct);
}

public class ProductRepository : IProductRepository
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;
    
    public ProductRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    public async Task<bool> ProductExistsAsync(int idProduct)
    {
        var command = new SqlCommand("SELECT COUNT(*) FROM Product WHERE IdProduct = @IdProduct", _connection, _transaction);
        command.Parameters.AddWithValue("@IdProduct", idProduct);
        return (int) await command.ExecuteScalarAsync() > 0;
    }
    
    //getProductPrice
    public async Task<decimal> GetProductPriceAsync(int idProduct)
    {
        var command = new SqlCommand("SELECT Price FROM Product WHERE IdProduct = @IdProduct", _connection, _transaction);
        command.Parameters.AddWithValue("@IdProduct", idProduct);
        return (decimal) await command.ExecuteScalarAsync();
    }
    
    
    
}