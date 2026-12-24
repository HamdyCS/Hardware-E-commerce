using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HardwareEcommerce.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=HardwareEcommerce;Trusted_Connection=True;TrustServerCertificate=True";
        var builder = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString);
        return new AppDbContext(builder.Options);
    }
}
