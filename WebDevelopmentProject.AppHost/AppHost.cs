var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.WebDevelopmentProject>("webdevelopmentproject");

builder.Build().Run();
