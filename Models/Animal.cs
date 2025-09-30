namespace veterinaria2.Models;

public class Animal
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Species { get; set; }
    public string Breed { get; set; }
    public double Weight { get; set; }
    public int Age { get; set; }
    public bool WildAnimal { get; set; }
    
    // FK
    public int Id_client { get; set; }
    public Client Client;               // Stablish relationship between Animal - Client 
    
    public bool Diseaced { get; set; }
    public string Description { get; set; }
    
}