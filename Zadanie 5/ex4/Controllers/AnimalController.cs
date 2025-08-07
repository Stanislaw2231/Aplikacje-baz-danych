using ex4.Models;
using ex4.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ex4.Controllers;

[Route("api/animals")]
[ApiController]
public class AnimalController : ControllerBase
{
    private readonly IAnimalRepository _repository;
    
    public AnimalController(IAnimalRepository repository)
    {
        _repository = repository;
    }
    
    
    [HttpGet]
    public  IActionResult GetAnimals(string orderBy = "Name")
    {
        var animals = _repository.GetAnimals(orderBy);
        return Ok(animals);
    }
    [HttpPost]
    public IActionResult AddAnimal([FromBody] Animal animal)
    {
        _repository.AddAnimal(animal);
        return Ok();
    }
    
    [HttpPut]
    public IActionResult UpdateAnimal([FromBody] Animal animal)
    {
        _repository.UpdateAnimal(animal);
        return Ok();
    }
    [HttpDelete("{id}")]
    public IActionResult DeleteAnimal(int id)
    {
        var deleted = _repository.DeleteAnimal(id);
        if (deleted)
        {
            return Ok();
        }
        return NotFound();
    }
    
    
}