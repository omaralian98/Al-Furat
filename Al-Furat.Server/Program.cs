using Al_Furat.Server.Data;
using Al_Furat.Server.Filters;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // builder.WebHost.ConfigureKestrel(options =>
        // {
        //     options.ListenAnyIP(5000); 
        //     options.ListenAnyIP(5001, o => o.UseHttps());
        // });
        
        builder.AddServiceDefaults();

        // Add services to the container.
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ReplaceBaseUrlFilter>();
        });

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Add CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        // Add Entity Framework with PostgreSQL
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddHttpContextAccessor();

        // Register Services
        builder.Services.AddScoped<ITeamMemberService, TeamMemberService>();
        builder.Services.AddScoped<IWorkProjectService, WorkProjectService>();
        builder.Services.AddScoped<IBlogPostService, BlogPostService>();
        builder.Services.AddScoped<IGalleryService, GalleryService>();
        builder.Services.AddScoped<IImageService, ImageService>();
        builder.Services.AddScoped<ICompanyProfileService, CompanyProfileService>();
        builder.Services.AddScoped<IMessageService, MessageService>();

        var app = builder.Build();

        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                               ForwardedHeaders.XForwardedProto |
                               ForwardedHeaders.XForwardedHost
        });
        
        // Initialize Database
        using (var scope = app.Services.CreateScope())
        {
            DbInitializer.Initialize(scope).Wait();
        }

        app.MapDefaultEndpoints();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        // Use CORS
        app.UseCors("AllowAll");

        app.UseAuthorization();

        app.MapControllers();

        app.MapFallbackToFile("/index.html");

        app.Run();
    }
}
