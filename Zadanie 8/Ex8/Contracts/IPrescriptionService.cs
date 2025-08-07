using Ex8.Dtos;

namespace Ex8.Contracts;

public interface IPrescriptionService
{
    Task CreatePrescription(NewPrescriptionDto request);
    Task<PatientDetailsDto?> GetPatient(int idPatient);
}