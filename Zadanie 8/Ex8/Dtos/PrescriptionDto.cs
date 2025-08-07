namespace Ex8.Dtos;

public class PrescriptionDto
{
    public int IdPrescription { get; set; }
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public List<MedicamentDto> Medicaments { get; set; } = new();
    public DoctorDto Doctor { get; set; } = null!;
}