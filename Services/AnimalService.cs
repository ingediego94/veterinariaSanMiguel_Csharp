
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
        Console.Write("Descripcion del estado general o condiciones del paciente:  ");
        string description = Console.ReadLine().Trim();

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
            Description = description
        };

        _context.animals.Add(animal_x);
        _context.SaveChanges();
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nAnimal creado correctamente.");
        Console.ResetColor();

    }
    
    
    
    // LIST ANIMALS:
    public void ListAnimals()
    {
        List<Animal> animalsList_ = _context.animals.ToList();
        
        Console.WriteLine("Listado de animales registrados: ");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(
            "{0,-5} {1,-15} {2,-15} {3,-15} {4,-10} {5,-8} {6,-12} {7,-12} {8,-12}",
            "ID", "NAME", "SPECIES", "BREED", "WEIGHT", "AGE", "WILD ANIMAL", "ID_CLIENT", "DISEASED"
        );
        
        Console.ResetColor();

        foreach (var anim in animalsList_)
        {
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-15} {3,-15} {4,-10} {5,-8} {6,-12} {7,-12} {8,-12}",
                anim.Id,
                anim.Name,
                anim.Species,
                anim.Breed,
                anim.Weight,
                anim.Age,
                anim.WildAnimal,
                anim.Id_client,
                anim.Diseaced
                );

        }
    }
    
    
}



