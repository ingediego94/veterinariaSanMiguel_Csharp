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

    
    
    // LIST CLIENTS:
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
    
    
    
    // DELETE CLIENTS:
    public void DeleteClient()
    {
        List<Client> clientsList_ = _context.clients.ToList();

        if (clientsList_.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("No hay registro de clientes que mostrar.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("-- Eliminar cliente --");
            Console.Write("Escribe el ID del cliente a borrar:  ");
            int idCliErase = GeneralFunc.TryConvertInputToNumber();
            Console.WriteLine("Buscando...");

            var clientToDelete = _context.clients.FirstOrDefault(v => v.Id == idCliErase);

            if (clientToDelete == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nNo se encontró ningún cliente con ese ID.");
                Console.ResetColor();
                return; // Exit of this method id the input does not exist.
            }

            // Show data before to delete.
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12}",
                "ID", "NAME", "LASTNAME", "INSURANCE"
            );

            Console.ResetColor();
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12}",
                clientToDelete.Id,
                clientToDelete.Name,
                clientToDelete.Lastname,
                clientToDelete.Insurance
            );

            // Confirm to delete
            Console.WriteLine("\n¿Estás seguro que deseas eliminar al cliente? (si/no)");
            string confirmDelete = Console.ReadLine().ToLower().Trim();

            if (confirmDelete == "si")
            {
                _context.clients.Remove(clientToDelete);
                _context.SaveChanges();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nCliente eliminado correctamente.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Cancelando...");
            }
        }
    }
    
    
    
    
    
    // EDIT CLIENT:
    public void EditClient()
    {
          List<Client> clientsList_ = _context.clients.ToList();

        if (clientsList_.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("No hay registro de clientes que mostrar.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("-- Editar cliente --");
            Console.Write("Escribe el ID del cliente a editar:  ");
            int inputIdClientEdit = GeneralFunc.TryConvertInputToNumber();
            Console.WriteLine("Buscando...");

            var clientToEdit = _context.clients.FirstOrDefault(v => v.Id == inputIdClientEdit);

            if (clientToEdit == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nNo se encontró un cliente con ese ID.");
                Console.ResetColor();
                return; // Exit of this method id the input does not exist.
            }

            // Show data before to edit.
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                "ID", "NAME", "LASTNAME", "INSURANCE", "PHONE", "EMAIL"
            );

            Console.ResetColor();
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                clientToEdit.Id,
                clientToEdit.Name,
                clientToEdit.Lastname,
                clientToEdit.Insurance,
                clientToEdit.Phone,
                clientToEdit.Email
            );

            // Confirm to edit
            Console.WriteLine("\n¿Estás seguro que deseas editar a este cliente? (si/no)");
            string confirmEdit = Console.ReadLine().ToLower().Trim();

            if (confirmEdit == "si")
            {
                // ------------------------------------------------------
                // Name:
                Console.Write("Nombre:  ");
                clientToEdit.Name = Console.ReadLine().Trim();
                
                // Lastname:
                Console.Write("Apellido:  ");
                clientToEdit.Lastname = Console.ReadLine().Trim();
                
                // Email:
                Console.Write("Email:  ");
                clientToEdit.Email = Console.ReadLine().Trim().ToLower();
                
                // Phone:
                Console.Write("Teléfono:  ");
                string phone = Console.ReadLine().Trim().ToLower();

                if (phone.All(char.IsDigit))
                    clientToEdit.Phone = phone;
                else
                    Console.WriteLine("El teléfono debe contener solo números.");
                
                
                // Specialist:
                Console.Write("¿Tiene seguro? (true/false): ");
                string input = Console.ReadLine().Trim().ToLower();

                if (bool.TryParse(input, out bool insurance))
                    clientToEdit.Insurance = insurance;
                else
                    Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");
                

                //_context.vets.Add(vet_x);
                _context.SaveChanges();
        
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n Cliente editado correctamente.");
                Console.ResetColor();

            }
            else
            {
                Console.WriteLine("Cancelando...");
            }
        }
        
    }
    
    
    
}