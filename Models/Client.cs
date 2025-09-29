namespace veterinaria2.Models;

public class Client : Person
{
    // Properties of Client
    public int Id { get; set; }
    public bool Insurance { get; set; }
    public ICollection<Animal> Animals { get; set; } = new List<Animal>();      // Relation much to much with the other table, (Animal)
    
    
}