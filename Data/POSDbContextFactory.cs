using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using POSSystem.Data;

namespace POSSystem;

public class POSDbContextFactory : IDesignTimeDbContextFactory<POSDbContext>
{
    public POSDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<POSDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=POSSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new POSDbContext(optionsBuilder.Options);
    }
}
