var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.PaylocityQBOConnector_Web>("web");

builder.Build().Run();
