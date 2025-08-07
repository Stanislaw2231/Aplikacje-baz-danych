using System.Data.SqlClient;

namespace exercise6.Repository;
public interface IOrderRepository
{
    Task<int?> GetOrderIdAsync(int idProduct, int amount, DateTime createdAt);
    Task<bool> IsOrderFulfilledAsync(int idOrder);
    Task UpdateFulfilledAtAsync(int idOrder, DateTime fulfilledAt);
}


public class OrderRepository : IOrderRepository
{
    public readonly SqlConnection _connection;
    public readonly SqlTransaction _transaction;
    
    public OrderRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }
    
    public async Task<int?> GetOrderIdAsync(int idProduct, int amount, DateTime createdAt)
    {
        var command = new SqlCommand("SELECT IdOrder FROM [Order] WHERE IdProduct = @IdProduct AND Amount = @Amount AND CreatedAt < @CreatedAt", _connection, _transaction);
        command.Parameters.AddWithValue("@IdProduct", idProduct);
        command.Parameters.AddWithValue("@Amount", amount);
        command.Parameters.AddWithValue("@CreatedAt", createdAt);
        var result = await command.ExecuteScalarAsync();
        return result != null ? (int?)result : null;
    }
    
    public async Task<bool> IsOrderFulfilledAsync(int idOrder)
    {
        var command = new SqlCommand("SELECT COUNT(1) FROM Product_Warehouse WHERE IdOrder = @IdOrder", _connection, _transaction);
        command.Parameters.AddWithValue("@IdOrder", idOrder);
        return (int)await command.ExecuteScalarAsync() > 0;
    }
    public async Task UpdateFulfilledAtAsync(int idOrder, DateTime fulfilledAt)
    {
        var command = new SqlCommand("UPDATE [Order] SET FulfilledAt = @FulfilledAt WHERE IdOrder = @IdOrder", _connection, _transaction);
        command.Parameters.AddWithValue("@FulfilledAt", fulfilledAt);
        command.Parameters.AddWithValue("@IdOrder", idOrder);
        await command.ExecuteNonQueryAsync();
    }
}