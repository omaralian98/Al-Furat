var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddProject<Projects.Al_Furat_Server>("Back-End");

builder.AddNpmApp("Front-End", "../al-furat.client")
    .WithReference(server)
    .WithHttpsEndpoint(port: 3000, env: "PORT2oMARE", isProxied: false);

builder.Build().Run();
