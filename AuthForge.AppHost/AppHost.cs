using AuthForge.AppHost;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddCustomCache("cache");
builder.AddCustomDatabase("identityDb");
builder.Build().Run();
