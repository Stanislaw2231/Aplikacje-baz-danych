using Ex7.Dtos;

namespace Ex7.Contracts;

public interface ITripService
{
    Task<IEnumerable<TripDto>> GetTripsAsync();
    Task<string> AssignClientToTripAsync(int idTrip, NewClientDto dto);
}