using Al_Furat.ServiceDefaults;

var builder = DistributedApplication.CreateBuilder(args);


var mainConn = builder.AddConnectionString(ServicesNames.MainConnectionString);
var imageConn = builder.AddConnectionString(ServicesNames.ImageConnectionString);
var apiKey = builder.Configuration[$"Api:{ServicesNames.ImageServiceApiKey}"];

var imageService = builder.AddProject<Projects.Al_Furat_ImageService>(ServicesNames.Image)
    .WithReference(imageConn)
    .WithEnvironment(ServicesNames.ImageServiceApiKey, apiKey);


var migrations = builder.AddProject<Projects.Al_Furat_MigrationService>(ServicesNames.Migration)
        .WithReference(mainConn)
        .WithReference(imageService)
        .WithEnvironment(ServicesNames.ImageServiceApiKey, apiKey)
        .WaitFor(imageService);

var server = builder.AddProject<Projects.Al_Furat_Server>(ServicesNames.Server)
    .WithReference(mainConn)
    .WithReference(imageService)
    .WithEnvironment(ServicesNames.ImageServiceApiKey, apiKey)
    .WaitForCompletion(migrations); 

var frontend = builder.AddNpmApp(ServicesNames.Client, "../al-furat.client")
    .WithReference(server)
    .WithHttpEndpoint(env: "PORT2", port: 4200)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck()
    .WithOtlpExporter();

builder.Build().Run();
