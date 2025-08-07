using ex4.Models;

namespace ex4.Repository;

public interface IAnimalRepository
{
    IEnumerable<Animal> GetAnimals(string orderBy);
    void AddAnimal(Animal animal);
    void UpdateAnimal(Animal animal);
    bool DeleteAnimal(int id);
}