using System.Data.SqlClient;

namespace exercise6.Repository;

public interface IProductWarehouseRepository
{
    Task<int> AddProductWarehouseAsync(int idWarehouse, int idProduct, int idOrder, int amount, decimal price, DateTime createdAt);
}
public class ProductWarehouseRepository : IProductWarehouseRepository
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;
    
    public ProductWarehouseRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    public async Task<int> AddProductWarehouseAsync(int idWarehouse, int idProduct, int idOrder, int amount, decimal price, DateTime createdAt)
    {
        var command = new SqlCommand(
            @"INSERT INTO Product_Warehouse (IdWarehouse, IdProduct, IdOrder, Amount, Price, CreatedAt)
                    VALUES (@IdWarehouse, @IdProduct, @IdOrder, @Amount, @Price, @CreatedAt);
                    SELECT CAST(scope_identity() AS int)", _connection, _transaction);
        command.Parameters.AddWithValue("@IdWarehouse", idWarehouse);
        command.Parameters.AddWithValue("@IdProduct", idProduct);
        command.Parameters.AddWithValue("@IdOrder", idOrder);
        command.Parameters.AddWithValue("@Amount", amount);
        command.Parameters.AddWithValue("@Price", price);
        command.Parameters.AddWithValue("@CreatedAt", createdAt);
        return (int)await command.ExecuteScalarAsync();
    }
}