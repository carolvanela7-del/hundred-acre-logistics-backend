namespace HundredAcreLogistics.Data;
using HundredAcreLogistics.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class HundredAcreDbContext : DbContext
{
    public HundredAcreDbContext(DbContextOptions<HundredAcreDbContext> options) : base(options) { }

    public DbSet<Shipment>              Shipments       { get; set; }
    public DbSet<User>                  Users           { get; set; }
    public DbSet<ShipmentStatusHistory> StatusHistories { get; set; }
    public DbSet<DriverLocation>        DriverLocations { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>().HasData(
            new User {
                Id           = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name         = "Rabbit",
                Email        = "rabbit@hundredacre.com",
                PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.",
                Role         = UserRole.Admin,
                IsAvailable  = true
            },
            new User {
                Id           = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name         = "Tigger",
                Email        = "tigger@hundredacre.com",
                PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.",
                Role         = UserRole.Driver,
                IsAvailable  = true
            }
        );
    }
}

public class HundredAcreDbContextFactory
    : IDesignTimeDbContextFactory<HundredAcreDbContext>
{
    public HundredAcreDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<HundredAcreDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=HundredAcreDB;Username=postgres;Password=Postgres");
        return new HundredAcreDbContext(optionsBuilder.Options);
    }
}