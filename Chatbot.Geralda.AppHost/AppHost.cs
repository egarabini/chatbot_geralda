using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

// Obter a connection string do banco de dados configurada
var databaseKey = builder.Configuration.GetValue<string>("Database:Target");
var connectionString = builder.Configuration.GetConnectionString(databaseKey ?? string.Empty)
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada no AppHost.");

// Configurar ApiService e passar a connection string como variável de ambiente
var apiService = builder.AddProject<Projects.Chatbot_Geralda_ApiService>("apiservice")
    .WithEnvironment("ConnectionStrings__postgres", connectionString)
    .WithHttpHealthCheck("/health");

// Configurar WebFrontend
builder.AddProject<Projects.Chatbot_Geralda_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

// Configurar WebPortal
builder.AddProject<Projects.Chatbot_Geralda_WebPortal>("webportal");

builder.Build().Run();
