using Al_Furat.ApiModel.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Al_Furat.MigrationService;

public class DbContextDesignTimeProvider : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=Al_FuratDb;Username=mrsure;Password=123;Port=5432"); 

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}