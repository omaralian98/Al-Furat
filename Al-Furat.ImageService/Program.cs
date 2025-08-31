using System.Reflection;
using Al_Furat.Contracts.Interfaces;
using Al_Furat.ImageService.Data;
using Al_Furat.ImageService.Filters;
using Al_Furat.ImageService.Interfaces;
using Al_Furat.ImageService.Services;
using Al_Furat.ServiceDefaults;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString(ServicesNames.ImageConnectionString);
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException($"Connection string '{ServicesNames.ImageConnectionString}' was not found. Make sure AppHost has wired this connection string (AddConnectionString or AddDatabase).");
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddLogging();


builder.Services.AddControllers(options =>
{
    options.Filters.Add<ReplaceBaseUrlFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ImageDbContext>(options =>
    options.UseNpgsql(connectionString,
        npgsqlOptions => npgsqlOptions.MigrationsAssembly(Assembly.GetExecutingAssembly().GetName().Name)));

builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IImageStorage, LocalFileStorage>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var apiKey = Environment.GetEnvironmentVariable(ServicesNames.ImageServiceApiKey);

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey) || extractedApiKey != apiKey)
    {
        context.Response.StatusCode = 401; 
        await context.Response.WriteAsync("Unauthorized");
        return;
    }

    await next();
});

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ImageDbContext>();
await db.Database.MigrateAsync();

app.Run();