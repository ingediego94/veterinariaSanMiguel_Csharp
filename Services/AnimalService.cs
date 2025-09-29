
using veterinaria2.Data;
using veterinaria2.Models;


namespace veterinaria2.Services;

public class AnimalService
{
    private readonly AppDbContext _context;

    public AnimalService(AppDbContext context)
    {
        _context = context;
    }
    
    
    // INSERT A NEW ANIMAL
    public void InsertAnimal()
    {
        Console.WriteLine("--  Registrar Animal  --");
        
        //Name:
        Console.Write("Nombre:  ");
        string name = Console.ReadLine().Trim().ToLower();
        
        //Species:
        Console.Write("Especie:  ");
        string species = Console.ReadLine().Trim().ToLower();

        //Breed:
        Console.Write("Raza:  ");
        string breed = Console.ReadLine().Trim().ToLower();

        //Weight:
        Console.Write("Peso:  ");
        double weight = Convert.ToDouble(Console.ReadLine().Trim());

        //Age:
        Console.Write("Edad:  ");
        int age = GeneralFunc.TryConvertInputToNumber();
        
        
        // IdClient:
        Console.Write("Ingresa el ID del dueño:  ");
        int inputIdClient = GeneralFunc.TryConvertInputToNumber();
        
        
        // WildAnimal:
        Console.Write("¿Es un animal salvaje? (true/false)");
        string inputWild = Console.ReadLine().Trim().ToLower();

        if (bool.TryParse(inputWild, out bool wildAnimal))
            Console.WriteLine($"Valor convertido: {wildAnimal}");
        else
            Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");
        
        
        //Diseased:
        Console.Write("¿El animal está enfermo? (true/false)");
        string inputDiseased = Console.ReadLine().Trim().ToLower();

        if (bool.TryParse(inputDiseased, out bool diseased))
            Console.WriteLine($"Valor convertido: {diseased}");
        else
            Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");

        // Description:
        //TODO:

        // Creating a new Animal with the previous data:
        var animal_x = new Animal
        {
            Name = name,
            Species = species,
            Breed = breed,
            Weight = weight,
            Age = age,
            WildAnimal = wildAnimal,
            Id_client = inputIdClient,
            Diseaced = diseased,
            Description = desc
            //TODO:
            
        };

    }
    
    
    
}



