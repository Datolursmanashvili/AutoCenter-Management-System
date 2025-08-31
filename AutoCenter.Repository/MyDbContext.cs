using AutoCenter.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCenter.Repository;

public class MyDbContext : DbContext
{
    private const string ConnectionString = @"server=.; database=myDB; integrated security=true;TrustServerCertificate=True;";
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //IConfigurationRoot configuration = new ConfigurationBuilder()
        //    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
        //    .AddJsonFile("appsettings.json")
        //    .Build();
        //optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(ConnectionString);
    }

    public DbSet<Order>? Orders { get; set; }
    public DbSet<Client>? Clients { get; set; }
    public DbSet<CarClass>? CarClasses { get; set; }
    public DbSet<Car>? Cars { get; set; }
    public DbSet<Technician>? Technicians { get; set; }
    public DbSet<Driver>? Drivers { get; set; }
    public DbSet<Administrator>? Administrators { get; set; }

}
