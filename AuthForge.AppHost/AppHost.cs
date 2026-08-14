using AuthForge.AppHost;
using StackExchange.Redis;

var builder = DistributedApplication.CreateBuilder(args);
var cache = builder.AddCustomCache("cache");
var database = builder.AddCustomDatabase("identityDb");
var identityApi = builder.AddProject<Projects.AuthForge_IdentityApi>("identity-api")
                         .WithReference(database)
                         .WithReference(cache);


builder.AddJavaScriptApp("react-ui", "../AuthForge.ReactUI")
       .WithReference(identityApi) // Pass backend endpoint via service discovery
       .WithHttpEndpoint(port: 3000, env: "PORT")
       .PublishAsDockerFile();

builder.Build().Run();
