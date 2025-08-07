using System.Data;
using System.Data.SqlClient;
using ex4.Models;

namespace ex4.Repository;

public class AnimalRepository : IAnimalRepository
{
    private readonly IConfiguration _configuration;
    
    public AnimalRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IEnumerable<Animal> GetAnimals(string orderBy)
    {
        var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        con.Open();
        using var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = $"SELECT * FROM Animal ORDER BY {orderBy} ASC";
        var dr = cmd.ExecuteReader();
        var animals = new List<Animal>();
        while (dr.Read())
        {
            animals.Add(new Animal
            {
                IdAnimal = (int) dr["Idanimal"],
                Name = dr["Name"].ToString(),
                Description = dr["Description"].ToString(),
                Category = dr["Category"].ToString(),
                Area = dr["Area"].ToString()
            });
        }
        dr.Close();
        con.Close();
        
        return animals;
    }
    public void AddAnimal(Animal animal)
    {
        var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        con.Open();
        using var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "INSERT INTO Animal (Name, Description, Category, Area) VALUES (@Name, @Description, @Category, @Area)";
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Description", animal.Description);
        cmd.Parameters.AddWithValue("Category", animal.Category);
        cmd.Parameters.AddWithValue("Area", animal.Area);
        cmd.ExecuteNonQuery();
        con.Close();
    }
    public void UpdateAnimal(Animal animal)
    {
        var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        con.Open();
        using var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "UPDATE Animal SET Name = @Name, Description = @Description, Category = @Category, Area = @Area WHERE IdAnimal = @IdAnimal";
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Description", animal.Description);
        cmd.Parameters.AddWithValue("Category", animal.Category);
        cmd.Parameters.AddWithValue("Area", animal.Area);
        cmd.Parameters.AddWithValue("IdAnimal", animal.IdAnimal);
        cmd.ExecuteNonQuery();
        con.Close();
    }
    public bool DeleteAnimal(int id)
    {
        var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        con.Open();
        using var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "DELETE FROM Animal WHERE IdAnimal = @IdAnimal";
        cmd.Parameters.AddWithValue("@IdAnimal", id);
        var result = cmd.ExecuteNonQuery();
        con.Close();
        return result > 0;
    }
    
}