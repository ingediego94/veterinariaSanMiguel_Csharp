namespace veterinaria2.Models;

public class Client : Person
{
    // Properties of Client
    public int Id { get; set; }
    public bool Insurance { get; set; }
    
    // Relation 1:N with the other table, (Animal)
    public ICollection<Animal> Animals { get; set; } = new List<Animal>();      
    
    
}