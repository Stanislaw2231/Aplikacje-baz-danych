using Ex7.Context;
using Ex7.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Ex7.Services;

public class ClientService(TripContext context) : IClientService
{
    public async Task<string> DeleteClientAsync(int idClient)
    {
        var client = await context.Clients
            .Include(c => c.ClientTrips)
            .FirstOrDefaultAsync(c => c.IdClient == idClient);

        if (client == null) return "Client not found.";
        if (client.ClientTrips.Count != 0) return "Client has assigned trips.";

        context.Clients.Remove(client);
        await context.SaveChangesAsync();
        return "Client removed.";
    }
}