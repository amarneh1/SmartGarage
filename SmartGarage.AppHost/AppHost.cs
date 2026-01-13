var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.SmartGarage_Api>("smartgarage-api");

builder.Build().Run();