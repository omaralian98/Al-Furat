using Al_Furat.ApiModel.Data;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.MigrationService;

public class MigrationHostedService(IServiceProvider sp) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
        // optionally seed data here
        // then stop the host (migration service is done)
        await DbInitializer.InitializeAsync(scope);
        Environment.Exit(0);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
