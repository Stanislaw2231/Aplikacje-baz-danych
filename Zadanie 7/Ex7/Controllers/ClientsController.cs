using Ex7.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Ex7.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpDelete("{idClient:int}")]
    public async Task<IActionResult> DeleteClient(int idClient)
    {
        var result = await clientService.DeleteClientAsync(idClient);
        return result switch
        {
            "Client not found." => NotFound(result),
            "Client has assigned trips." => BadRequest(result),
            _ => Ok(result)
        };
    }
}