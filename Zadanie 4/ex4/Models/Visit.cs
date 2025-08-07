namespace ex4.Models;

public class Visit
{
    public int Id { get; set; }
    public int AnimalId { get; set; }
    public DateTime DataWizyty { get; set; }
    public string OpisWizyty { get; set; }
    public decimal CenaWizyty { get; set; }
}
