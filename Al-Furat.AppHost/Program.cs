var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddProject<Projects.Al_Furat_Server>("api");


var frontend = builder.AddNpmApp("client", "../al-furat.client")
    .WithReference(server)
    .WithHttpEndpoint(env: "PORT2", port: 4200)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck()
    .WithOtlpExporter();

builder.Build().Run();