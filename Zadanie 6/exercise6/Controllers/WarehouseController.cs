using Microsoft.AspNetCore.Mvc;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using exercise6.Models;
using exercise6.Repository;

namespace exercise6.Controllers;
[ApiController]
[Route("[controller]")]
public class WarehouseController : ControllerBase
{
    IConfiguration _configuration;
    public WarehouseController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> AddProductAsync([FromBody] ProductRequestDTO request)
    {
        if (request.Amount <= 0)
            return BadRequest("Amount must be greater than 0.");

        using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
        {
            await connection.OpenAsync();
            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                var productRepository = new ProductRepository(connection, transaction);
                var warehouseRepository = new WarehouseRepository(connection, transaction);
                var orderRepository = new OrderRepository(connection, transaction);
                var productWarehouseRepository = new ProductWarehouseRepository(connection, transaction);

                if (!await productRepository.ProductExistsAsync(request.IdProduct))
                {
                    transaction.Rollback();
                    return NotFound("Product not found.");
                }
                if (!await warehouseRepository.WarehouseExistsAsync(request.IdWarehouse))
                {
                    transaction.Rollback();
                    return NotFound("Warehouse not found.");
                }

                var orderId = await orderRepository.GetOrderIdAsync(request.IdProduct, request.Amount, request.CreatedAt);
                if (!orderId.HasValue)
                {
                    transaction.Rollback();
                    return NotFound("Order not found.");
                }

                if (await orderRepository.IsOrderFulfilledAsync(orderId.Value))
                {
                    transaction.Rollback();
                    return BadRequest("Order already fulfilled.");
                }

                await orderRepository.UpdateFulfilledAtAsync(orderId.Value, DateTime.Now);

                var price = await productRepository.GetProductPriceAsync(request.IdProduct);

                var totalPrice = price * request.Amount;

                var idProductWarehouse = await productWarehouseRepository.AddProductWarehouseAsync(
                    request.IdWarehouse,
                    request.IdProduct,
                    orderId.Value,
                    request.Amount,
                    totalPrice,
                    DateTime.Now);

                transaction.Commit();

                return Ok(new { IdProductWarehouse = idProductWarehouse });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}