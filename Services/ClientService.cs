using System.Runtime.Intrinsics.Arm;
using veterinaria2.Data;
using veterinaria2.Models;

namespace veterinaria2.Services;

public class ClientService
{
    private readonly AppDbContext _context;

    public ClientService(AppDbContext context)
    {
        _context = context;
    }
    
    
    // INSERT A NEW CLIENT:
    public void InsertClient()
    {
        Console.WriteLine("Datos del cliente a registrar:");

        // Name:
        Console.Write("Nombre:  ");
        string name = Console.ReadLine().Trim();
        
        
        // Lastname:
        Console.Write("Apellido:  ");
        string lastname = Console.ReadLine().Trim();
        
        
        // Email:
        Console.Write("Email:  ");
        string email = Console.ReadLine().Trim().ToLower();
        
        
        // Phone:
        Console.Write("Teléfono:  ");
        string phone = Console.ReadLine().Trim().ToLower();
        
        if (phone.All(char.IsDigit))
            Console.WriteLine($"Teléfono válido: {phone}");
        else
            Console.WriteLine("El teléfono debe contener solo números.");
        
        
        // Insurance:
        Console.Write("¿Tiene seguro? (true/false): ");
        string input = Console.ReadLine().Trim().ToLower();

        if (bool.TryParse(input, out bool insurance))
            Console.WriteLine($"Valor convertido: {insurance}");
        else
            Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");

        
        // Creating a new client with the previous data:
        var client_x = new Client()
        {
            Name = name,
            Lastname = lastname,
            Email = email,
            Phone = phone, 
            Insurance = insurance
        };

        _context.clients.Add(client_x);
        _context.SaveChanges();
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nCliente creado correctamente.");
        Console.ResetColor();
    }

    
    
    // LISTING CLIENTS:
    public void ListClients()
    {
        List<Client> clientsList_ = _context.clients.ToList();

        Console.WriteLine("Listado de clientes registrados:");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(
            "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
            "ID", "NAME", "LASTNAME", "INSURANCE", "PHONE", "EMAIL"
            );
        Console.ResetColor();

        foreach (var cli in clientsList_)
        {
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                cli.Id,
                cli.Name,
                cli.Lastname,
                cli.Insurance,
                cli.Phone,
                cli.Email
            );
        }
    }
    
    
    
}