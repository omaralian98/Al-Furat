using Al_Furat.MigrationService;
using Microsoft.EntityFrameworkCore;
using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Interfaces;
using Al_Furat.ImageServiceClient;
using Al_Furat.ServiceDefaults;
using Microsoft.AspNetCore.Identity;

var host = Host.CreateApplicationBuilder(args);

host.AddServiceDefaults();

host.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var conn = host.Configuration.GetConnectionString(ServicesNames.MainConnectionString);
host.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseNpgsql(conn, b => b.MigrationsAssembly(typeof(Program).Assembly.GetName().Name)));

host.Services.AddHttpClient<IImageService, ImageServiceHttpClient>(client =>
{
    client.BaseAddress = new Uri($"https://{ServicesNames.Image}");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddHttpMessageHandler(() => new ApiKeyHandler(Environment.GetEnvironmentVariable(ServicesNames.ImageServiceApiKey)));
host.Services.AddHostedService<MigrationHostedService>();


await host.Build().RunAsync();
