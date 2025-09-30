using System;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using veterinaria2.Services;


namespace veterinaria2.Services
{

    public class GeneralFunc
    {
        
        // TO SHOW MAIN MENU:
        public static void Menu(IServiceProvider serviceProvider)
        {

            while (true)
            {
                Console.Write("\x1b[1m");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(new string('=', 37));
                Console.WriteLine("|                MENU               |");
                Console.WriteLine("|       VETERINARIA SAN MIGUEL      |");
                Console.WriteLine(new string('=', 37));
                Console.Write("\x1b[0m");
                Console.ResetColor();
                Console.WriteLine(
                    "1) Gestión de clientes.\n2) Gestión de mascotas / animales. \n3) Gestión de veterinarios. \n4) Gestión de atenciones médicas. \n5) Historial médico. \n0) Salir.");
                Console.Write("\x1b[1m");
                Console.Write("\nEscribe la opción que deseas realizar:  ");
                Console.Write("\x1b[0m");
                
                int optionMainMenu = TryConvertInputToNumber();
                
                // Execute action according to the option:
                if (SelectOptionMainMenu(optionMainMenu, serviceProvider))
                {
                    break; // if return "true", it means that chosen exit.
                }

                Console.WriteLine("\nPresiona ENTER para volver al menú..."); // +++++++++++++++
                Console.ReadLine();
            }
        }

        public static int TryConvertInputToNumber()
        {
            int toNumber;

            while (true)
            {
                string input = Console.ReadLine();
                
                if (int.TryParse(input, out toNumber))
                {
                    return toNumber;
                }
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\nOpción inválida. Ingrese un número.");
                Console.ResetColor();
            }
        }
        
        // TO SELECT THE OPTION ON THE MAIN MENU:
        public static bool SelectOptionMainMenu(int option_x, IServiceProvider serviceProvider)
        {
            int optionSpecificMenu;
            
            switch (option_x)
            {
                case 1:
                    Console.WriteLine("* Gestión de Clientes:");
                    ClientsManagement(serviceProvider);
                    break;
                case 2:
                    Console.WriteLine("* Gestión de Mascotas / Animales:");
                    PetsAnimalsManagement(serviceProvider);
                    break;
                case 3:
                    Console.WriteLine("* Gestión de Veterinarios:");
                    VetsManagement(serviceProvider);
                    break;
                case 4:
                    Console.WriteLine("* Gestión de Atenciones Médicas:");
                    MedicAttentionsManagement();
                    break;
                case 5:
                    Console.WriteLine("* Historial Médico:");
                    MedicHistory();
                    break;
                case 0:
                    Console.WriteLine("* Saliendo del sistema...");
                    return true;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción errada. Intente de nuevo.");
                    Console.ResetColor();
                    break;
            }

            return false;   
        }
        
        
        
        // TO SELECT THE SPECIFIC OPTION ON THE MENU
        
        // 1) Clients Management:
        public static void ClientsManagement(IServiceProvider serviceProvider)      // Add this param
        {
            Console.WriteLine("\t1) Registrar cliente. \n\t2) Listar clientes. \n\t3) Editar cliente. \n\t4) Eliminar cliente.");
            Console.Write("\x1b[1m");
            Console.Write("\nEscribe la opción que deseas realizar:  ");
            Console.Write("\x1b[0m");
            int opSpecMenu = TryConvertInputToNumber();
            
            // Get the service from provider.
            var clientService = serviceProvider.GetRequiredService<ClientService>();        // Don't forget
            
            switch (opSpecMenu)
            {
                case 1:
                    clientService.InsertClient();       // Call to "++" of  Program.cs
                    break;
                case 2:
                    clientService.ListClients();
                    break;
                case 3:
                    clientService.EditClient();
                    break;
                case 4:
                    clientService.DeleteClient();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    break;
            }
        }
        
        
        
        // 2) Pets Animal Management:
        public static void PetsAnimalsManagement(IServiceProvider serviceProvider)
        {
            Console.WriteLine("\t1) Registrar mascota / animales. \n\t2) Listar mascotas / animales. \n\t3) Editar mascota / animal. \n\t4) Eliminar mascota / animal.");
            Console.Write("\x1b[1m");
            Console.Write("\nEscribe la opción que deseas realizar:  ");
            Console.Write("\x1b[0m");
            int opSpecMenu = TryConvertInputToNumber();
            
            // Get the service from provider.
            var animalService = serviceProvider.GetRequiredService<AnimalService>();        // Don't forget
            
            switch (opSpecMenu)
            {
                case 1:
                    animalService.InsertAnimal();
                    break;
                case 2:
                    animalService.ListAnimals();
                    break;
                case 3:
                    //ConcertsCrud.EditingConcert();
                    break;
                case 4:
                    //ConcertsCrud.DeletingConcert();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    break;
            }
        }
        
        
        
        // 3) Vets Management:
        public static void VetsManagement(IServiceProvider serviceProvider)     // Add this param
        {
            Console.WriteLine("TicketsManagement()");
            
            Console.WriteLine("\t1) Registrar veterinario. \n\t2) Listar veterinarios. \n\t3) Editar veterinario. \n\t4) Eliminar veterinario.");
            Console.Write("\x1b[1m");
            Console.Write("\nEscribe la opción que deseas realizar:  ");
            Console.Write("\x1b[0m");
            int opSpecMenu = TryConvertInputToNumber();
            
            // Get the service from provider.
            var vetService = serviceProvider.GetRequiredService<VetService>();          // Don't Forget
            
            switch (opSpecMenu)
            {
                case 1:
                    vetService.InsertVet();     // Call to "++" of  Program.cs
                    break;
                case 2:
                    vetService.ListVets();
                    break;
                case 3:
                    vetService.EditVet();
                    break;
                case 4:
                    vetService.DeleteVet();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    break;
            }
        }
        
        
        
        // 4) Medic Attentions Management:
        public static void MedicAttentionsManagement()
        {
            Console.WriteLine("PurchaseHistory()");
            
            Console.WriteLine("\t1) Registrar atención médica. \n\t2) Listar atenciones médicas. \n\t3) Editar atención médica. \n\t4) Eliminar atención médica.");
            Console.Write("\x1b[1m");
            Console.Write("\nEscribe la opción que deseas realizar:  ");
            Console.Write("\x1b[0m");
            int opSpecMenu = TryConvertInputToNumber();
            
            switch (opSpecMenu)
            {
                case 1:
                    //ConcertsCrud.RegisteringConcert();
                    break;
                case 2:
                    //ConcertsCrud.ListingConcerts();
                    break;
                case 3:
                    //ConcertsCrud.EditingConcert();
                    break;
                case 4:
                    //ConcertsCrud.DeletingConcert();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    break;
            }
        }
        
        
        // 5) Medic History:
        public static void MedicHistory()
        {
            Console.WriteLine("AdvancesQueries()");
            
            Console.WriteLine("\t1) Mostrar todas las atenciones médicas realizadas a una mascota determinada..");
            Console.WriteLine("\t2) Consultar todas las mascotas de un cliente.");
            Console.WriteLine("\t3) Consultar el veterinario con más atenciones realizadas.");
            Console.WriteLine("\t4) Consultar la especie de mascota más atendida en la clínica.");
            Console.WriteLine("\t5) Consultar el cliente con más mascotas registradas.");
   
            Console.Write("\x1b[1m");
            Console.Write("\nEscribe la opción que deseas realizar:  ");
            Console.Write("\x1b[0m");
            int opSpecMenu = TryConvertInputToNumber();
            
            switch (opSpecMenu)
            {
                case 1:
                    //ConcertsCrud.RegisteringConcert();
                    break;
                case 2:
                    //ConcertsCrud.ListingConcerts();
                    break;
                case 3:
                    //ConcertsCrud.EditingConcert();
                    break;
                case 4:
                    //ConcertsCrud.DeletingConcert();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    break;
            }
        }

        
    }

}
