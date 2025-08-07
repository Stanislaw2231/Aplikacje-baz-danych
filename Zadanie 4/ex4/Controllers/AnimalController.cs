using ex4.Models;
using Microsoft.AspNetCore.Mvc;

namespace ex4.Controllers;

[Route("api/animals")]
[ApiController]
public class AnimalController : ControllerBase
{
    private static readonly List<Animal> _animals = new()
    {
        new Animal {Id = 1, Imie = "Azor", Kategoria = "Pies", Masa = 12.5, KolorSiersci = "czarny"},
        new Animal {Id = 2, Imie = "Filemon", Kategoria = "Kot", Masa = 5.5, KolorSiersci = "szary"},
        new Animal {Id = 3, Imie = "Kajtek", Kategoria = "Pies", Masa = 8.5, KolorSiersci = "brązowy"}
    };
    
    
    [HttpGet]
    
    public IActionResult GetAnimals()
    {
        return Ok(_animals);
    }
    
    [HttpGet("{id}")]
    public IActionResult GetAnimal(int id)
    {
        var animal = _animals.FirstOrDefault(a => a.Id == id);
        if (animal == null)
        {
            return NotFound();
        }
        return Ok(animal);
    }
    
    [HttpPost]
    public IActionResult AddAnimal(Animal animal)
    {
        animal.Id = _animals.Max(a => a.Id) + 1;
        _animals.Add(animal);
        return StatusCode(StatusCodes.Status201Created);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateAnimal(int id, Animal animal)
    {
        var changedAnimal = _animals.FirstOrDefault(a => a.Id == id);
        if (changedAnimal == null)
        {
            return NotFound();
        }
        changedAnimal.Imie = animal.Imie;
        changedAnimal.Kategoria = animal.Kategoria;
        changedAnimal.Masa = animal.Masa;
        changedAnimal.KolorSiersci = animal.KolorSiersci;
        return Ok(changedAnimal);
    }
    [HttpDelete("{id}")]
    public IActionResult DeleteAnimal(int id)
    {
        var animal = _animals.FirstOrDefault(a => a.Id == id);
        if (animal == null)
        {
            return NotFound();
        }
        _animals.Remove(animal);
        return Ok(_animals);
    }
}