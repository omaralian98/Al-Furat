using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Al_Furat.ImageService.Data;

public class ImageDbContextDesignTimeProvider : IDesignTimeDbContextFactory<ImageDbContext>
{
    public ImageDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ImageDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=Al_FuratImageDb;Username=mrsure;Password=123;Port=5432"); 

        return new ImageDbContext(optionsBuilder.Options);
    }
}