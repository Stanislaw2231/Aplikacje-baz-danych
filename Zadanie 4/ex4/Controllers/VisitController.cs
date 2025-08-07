using ex4.Models;
using Microsoft.AspNetCore.Mvc;


namespace ex4.Controllers;

[Route("api/visits")]
[ApiController]

public class VisitController : ControllerBase
{
    private static readonly List<Visit> _visits = new()
    {
        new Visit {Id = 1, AnimalId = 3, DataWizyty = DateTime.Now.AddDays(-8), OpisWizyty = "Wizyta kontrolna", CenaWizyty = 50},
        new Visit {Id = 2, AnimalId = 1, DataWizyty = DateTime.Now.AddDays(-4), OpisWizyty = "Szczepienie", CenaWizyty = 100},
        new Visit {Id = 3, AnimalId = 2, DataWizyty = DateTime.Now.AddDays(-1), OpisWizyty = "Wizyta kontrolna", CenaWizyty = 50}
    };
    
    [HttpGet]
    public IActionResult GetVisitsById(int id)
    {
        var visits = _visits.Where(v => v.AnimalId == id);
        if (!visits.Any())
        {
            return NotFound();
        }
        return Ok(visits);
    }
    
    [HttpPost]
    public IActionResult AddVisit(Visit visit)
    {
        visit.Id = _visits.Max(v => v.Id) + 1;
        _visits.Add(visit);
        return StatusCode(StatusCodes.Status201Created);
    }
}