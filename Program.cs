using Microsoft.Extensions.DependencyInjection;
using veterinaria2.Data;
using veterinaria2.Services;


public class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();


        // CLIENTS:
        var clientService = new ClientService(context);  // ++
        var vetService = new VetService(context);       // ++

        var services = new ServiceCollection();
        // 2. Registrar servicios y DbContext
        services.AddScoped<AppDbContext>();
        services.AddScoped<ClientService>();
        services.AddScoped<VetService>();
        services.AddScoped<AnimalService>();

        // 3. Construir el ServiceProvider
        var serviceProvider = services.BuildServiceProvider();
        
        
        // MENU:
        GeneralFunc.Menu(serviceProvider);
        
            
            
    }
}