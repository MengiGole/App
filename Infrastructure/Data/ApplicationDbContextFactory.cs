using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer("Server=DESKTOP-UFUILT5;Database=CleanArchitectureDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
} 