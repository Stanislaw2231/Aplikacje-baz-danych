using Ex7.Context;
using Ex7.Contracts;
using Ex7.Dtos;
using Ex7.Models;
using Microsoft.EntityFrameworkCore;

namespace Ex7.Services;

public class TripService(TripContext context) : ITripService
{
    public async Task<IEnumerable<TripDto>> GetTripsAsync()
    {
        return await context.Trips.OrderByDescending(t => t.DateFrom).Select(td => new TripDto
        {
            Name = td.Name,
            Description = td.Description,
            DateFrom = td.DateFrom,
            DateTo = td.DateTo,
            MaxPeople = td.MaxPeople,
            Countries = td.IdCountries
                .Select(cd => new CountryDto { Name = cd.Name }),
            Clients = td.ClientTrips
                .Select(c => new ClientDto
                {
                    FirstName = c.IdClientNavigation.FirstName,
                    LastName = c.IdClientNavigation.LastName
                })
        }).ToListAsync();
    }

    public async Task<string> AssignClientToTripAsync(int idTrip, NewClientDto dto)
    {
        var trip = await context.Trips.FindAsync(idTrip);
        if (trip == null) return "Trip not found.";

        var client = await context.Clients.FirstOrDefaultAsync(c => c.Pesel == dto.Pesel);
        if (client == null)
        {
            client = new Client
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Telephone = dto.Telephone,
                Pesel = dto.Pesel
            };
            await context.Clients.AddAsync(client);
            await context.SaveChangesAsync();
        }

        bool alreadyAssigned = await context.ClientTrips.AnyAsync(
            ct => ct.IdClient == client.IdClient && ct.IdTrip == trip.IdTrip
        );
        if (alreadyAssigned) return "Client already assigned to this trip.";

        var clientTrip = new ClientTrip
        {
            IdClient = client.IdClient,
            IdTrip = trip.IdTrip,
            RegisteredAt = DateTime.Now,
            PaymentDate = dto.PaymentDate
        };
        await context.ClientTrips.AddAsync(clientTrip);
        await context.SaveChangesAsync();
        return "Client assigned to trip.";
    }
}