using System.Data.SqlClient;

namespace exercise6.Repository;

public interface IWarehouseRepository
{
    Task<bool> WarehouseExistsAsync(int idWarehouse);
}
public class WarehouseRepository : IWarehouseRepository
{
    public readonly SqlConnection _connection;
    public readonly SqlTransaction _transaction;
    
    public WarehouseRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }
    
    public async Task<bool> WarehouseExistsAsync(int idWarehouse)
    {
        var command = new SqlCommand("SELECT COUNT(*) FROM Warehouse WHERE IdWarehouse = @IdWarehouse", _connection, _transaction);
        command.Parameters.AddWithValue("@IdWarehouse", idWarehouse);
        return (int) await command.ExecuteScalarAsync() > 0;
    }
}