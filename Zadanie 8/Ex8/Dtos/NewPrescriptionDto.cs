namespace Ex8.Dtos;

public class NewPrescriptionDto
{
    public PatientDto Patient { get; set; } = null!;
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public int IdDoctor { get; set; }
    public List<MedicamentRequestDto> Medicaments { get; set; } = new();
}