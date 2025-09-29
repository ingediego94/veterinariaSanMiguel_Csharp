using System.Globalization;
using veterinaria2.Data;
using veterinaria2.Models;
using veterinaria2.Services;

namespace veterinaria2.Services;

public class VetService
{
    private readonly AppDbContext _context;

    public VetService(AppDbContext context)
    {
        _context = context;
    }

    
    // INSERT A NEW VET:
    public void InsertVet()
    {
        Console.WriteLine("Datos del veterinario a registrar:");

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
        
        
        // Specialist:
        Console.Write("¿Es especialista? (true/false): ");
        string input = Console.ReadLine().Trim().ToLower();

        if (bool.TryParse(input, out bool specialist))
            Console.WriteLine($"Valor convertido: {specialist}");
        else
            Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");

        
        // Creating a new vet with the previous data:
        var vet_x = new Vet()
        {
            Name = name,
            Lastname = lastname,
            Email = email,
            Phone = phone, 
            Specialist = specialist
        };

        _context.vets.Add(vet_x);
        _context.SaveChanges();
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nVeterinario creado correctamente.");
        Console.ResetColor();
    }
    
    
    
    // LIST VETS:
    public void ListVets()
    {
        List<Vet> vetsList_ = _context.vets.ToList();
        
        Console.WriteLine("Listado de veterinarios registrados: ");
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(                                                  // for fixed-width headers
            "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
            "ID", "NAME", "LASTNAME", "SPECIALIST", "PHONE", "EMAIL"
            );

        Console.ResetColor();
        
        foreach (var veter in vetsList_)
        {
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                veter.Id,
                veter.Name,
                veter.Lastname,
                veter.Specialist,
                veter.Phone,
                veter.Email
            );
        }
        
    }
    
    
    // DELETE VETS:
    public void DeleteVet()
    {
        List<Vet> vetsList_ = _context.vets.ToList();

        if (vetsList_.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("No hay registro de veterinarios que mostrar.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("-- Eliminar Veterinario --");
            Console.Write("Escribe el ID del veterinario a borrar:  ");
            int idVetErase = GeneralFunc.TryConvertInputToNumber();
            Console.WriteLine("Buscando...");

            var vetToDelete = _context.vets.FirstOrDefault(v => v.Id == idVetErase);

            if (vetToDelete == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nNo se encontró un veterinario con ese ID.");
                Console.ResetColor();
                return; // Exit of this method id the input does not exist.
            }

            // Show data before to delete.
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12}",
                "ID", "NAME", "LASTNAME", "SPECIALIST"
            );

            Console.ResetColor();
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12}",
                vetToDelete.Id,
                vetToDelete.Name,
                vetToDelete.Lastname,
                vetToDelete.Specialist
            );

            // Confirm to delete
            Console.WriteLine("\n¿Estás seguro que deseas eliminar al veterinario? (si/no)");
            string confirmDelete = Console.ReadLine().ToLower().Trim();

            if (confirmDelete == "si")
            {
                _context.vets.Remove(vetToDelete);
                _context.SaveChanges();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nVeterinario eliminado correctamente.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Cancelando...");
            }
        }
    }
    
    
    
    // EDIT VET:
    public void EditVet()
    {
          List<Vet> vetsList_ = _context.vets.ToList();

        if (vetsList_.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("No hay registro de veterinarios que mostrar.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("-- Editar Veterinario --");
            Console.Write("Escribe el ID del veterinario a editar:  ");
            int inputIdVetEdit = GeneralFunc.TryConvertInputToNumber();
            Console.WriteLine("Buscando...");

            var vetToEdit = _context.vets.FirstOrDefault(v => v.Id == inputIdVetEdit);

            if (vetToEdit == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nNo se encontró un veterinario con ese ID.");
                Console.ResetColor();
                return; // Exit of this method id the input does not exist.
            }

            // Show data before to edit.
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                "ID", "NAME", "LASTNAME", "SPECIALIST", "PHONE", "EMAIL"
            );

            Console.ResetColor();
            Console.WriteLine(
                "{0,-5} {1,-15} {2,-20} {3,-12} {4,-12} {5,-25}",
                vetToEdit.Id,
                vetToEdit.Name,
                vetToEdit.Lastname,
                vetToEdit.Specialist,
                vetToEdit.Phone,
                vetToEdit.Email
            );

            // Confirm to edit
            Console.WriteLine("\n¿Estás seguro que deseas editar a este veterinario? (si/no)");
            string confirmEdit = Console.ReadLine().ToLower().Trim();

            if (confirmEdit == "si")
            {
                // ------------------------------------------------------
                // Name:
                Console.Write("Nombre:  ");
                vetToEdit.Name = Console.ReadLine().Trim();
                
                // Lastname:
                Console.Write("Apellido:  ");
                vetToEdit.Lastname = Console.ReadLine().Trim();
                
                // Email:
                Console.Write("Email:  ");
                vetToEdit.Email = Console.ReadLine().Trim().ToLower();
                
                // Phone:
                Console.Write("Teléfono:  ");
                string phone = Console.ReadLine().Trim().ToLower();

                if (phone.All(char.IsDigit))
                    vetToEdit.Phone = phone;
                else
                    Console.WriteLine("El teléfono debe contener solo números.");
                
                
                // Specialist:
                Console.Write("¿Es especialista? (true/false): ");
                string input = Console.ReadLine().Trim().ToLower();

                if (bool.TryParse(input, out bool specialist))
                    vetToEdit.Specialist = specialist;
                else
                    Console.WriteLine("Entrada inválida. Usa 'true' o 'false'.");
                

                //_context.vets.Add(vet_x);
                _context.SaveChanges();
        
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nVeterinario editado correctamente.");
                Console.ResetColor();

            }
            else
            {
                Console.WriteLine("Cancelando...");
            }
        }
        
    }


}