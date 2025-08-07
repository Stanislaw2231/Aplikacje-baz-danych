using Ex8.Context;
using Ex8.Contracts;
using Ex8.Dtos;
using Ex8.models;
using Microsoft.EntityFrameworkCore;

namespace Ex8.Services;

    public class PrescriptionsService(MyContext context) : IPrescriptionService
    {
        public async Task CreatePrescription(NewPrescriptionDto request)
        {
            if (request.Medicaments.Count > 10) throw new ArgumentException("Too many medicaments");
            if (request.DueDate < request.Date) throw new ArgumentException("Due date must be >= date");

            var patient = await context.Patients
                .FirstOrDefaultAsync(p => p.IdPatient == request.Patient.IdPatient);

            if (patient == null)
            {
                patient = new Patient
                {
                    FirstName = request.Patient.FirstName,
                    LastName = request.Patient.LastName,
                    BirthDate = request.Patient.BirthDate
                };
                await context.Patients.AddAsync(patient);
                await context.SaveChangesAsync();
            }

            var prescription = new Prescription
            {
                Date = request.Date,
                DueDate = request.DueDate,
                IdPatient = patient.IdPatient,
                IdDoctor = request.IdDoctor
            };

            foreach (var m in request.Medicaments)
            {
                var med = await context.Medicaments
                    .FirstOrDefaultAsync(md => md.IdMedicament == m.IdMedicament);
                if (med == null) throw new ArgumentException("Medicament doesn't exist");

                prescription.PrescriptionMedicaments.Add(new PrescriptionMedicament
                {
                    IdMedicament = m.IdMedicament,
                    Dose = m.Dose,
                    Details = m.Details
                });
            }

            await context.Prescriptions.AddAsync(prescription);
            await context.SaveChangesAsync();
            
        }

        public async Task<PatientDetailsDto?> GetPatient(int idPatient)
        {
            return await context.Patients
                .Where(p => p.IdPatient == idPatient)
                .Select(p => new PatientDetailsDto
                {
                    IdPatient = p.IdPatient,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Prescriptions = p.Prescriptions
                        .OrderBy(p => p.DueDate)
                        .Select(p => new PrescriptionDto
                        {
                            IdPrescription = p.IdPrescription,
                            Date = p.Date,
                            DueDate = p.DueDate,
                            Medicaments = p.PrescriptionMedicaments.Select(pm => new MedicamentDto
                            {
                                IdMedicament = pm.IdMedicament,
                                Name = pm.Medicament.Name,
                                Description = pm.Medicament.Description,
                                Dose = pm.Dose
                            }).ToList(),
                            Doctor = new DoctorDto
                            {
                                IdDoctor = p.Doctor.IdDoctor,
                                FirstName = p.Doctor.FirstName,
                                LastName = p.Doctor.LastName
                            }
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
