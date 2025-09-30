using Microsoft.EntityFrameworkCore;
using veterinaria2.Models;


namespace veterinaria2.Data;

public class AppDbContext : DbContext
{
    // Data siempre es la que va a interactuar con nuestra BD
    // Debemos instalar la dependencia para que funcione el 'DbContext'
    // comandos en terminal:
    // 1)   dotnet add package microsoft.EntityFrameworkCore
    // 2)   dotnet add package microsoft.EntityFrameworkCore.design
    // 3)   dotnet add package Pomelo.EntityFrameworkCore.MySql
    // Revisamos en nugget y deberian aparecer los 3
    // 4) dotnet tool install --global dotnet-ef
    
    // Creating tables in the BDB',
    public DbSet<Client> clients { get; set; }
    public DbSet<Vet> vets { get; set; }
    public DbSet<Animal> animals { get; set; }
    
    
    
    // Copiar y pegar este comando
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=veterinaria2;user=root;password=Stauffemberg2%",      // MODIFICAR:
                new MySqlServerVersion(new Version(8, 0, 36))
            );
        }
    }
    
    // ANTES DE EJECUTAR EL PROGRAMA DEBEMOS CORRER ESTO EN TERMINAL:
    // Para empezar la migración:
    //      dotnet ef migrations add InitialCreate
        
    // Refrescar la bd:
    //      dotnet ef database update
        
    // Ahora si ya ejecutamos el programa.
    
    // Si tuvieramos que modificar o agregar campos en la BD, tenemos
    // que eliminar la carpeta: "Migrations" y volver a ejecutar:
    //      'dotnet ef migrations add InitialCreate'
    //      'dotnet ef database update'
    
    
    
    //POSIBLE PARA BORRAR
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>()
            .HasMany(c => c.Animals) 
            .WithOne(a => a.Client)
            .HasForeignKey(a => a.Id_client) // FK en Animal
            .IsRequired();
    }
}