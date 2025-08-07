namespace Ex8.Dtos;

public class MedicamentRequestDto
{
    public int IdMedicament { get; set; }
    public int? Dose { get; set; }
    public string Details { get; set; } = null!;
}