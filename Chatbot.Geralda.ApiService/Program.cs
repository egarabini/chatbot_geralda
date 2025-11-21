using Chatbot.Geralda.ApiService.Data;
using Chatbot.Geralda.ApiService.Features;
using Chatbot.Geralda.ApiService.Features.Jornadas;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Registrar NpgsqlDataSource - A connection string virá do Aspire via "postgres"
builder.AddNpgsqlDataSource("postgres");

// Registrar serviços da aplicação
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IEstabelecimentoCnesService, EstabelecimentoCnesService>();
builder.Services.AddScoped<IJornadaService, JornadaService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Adiciona a UI do Scalar para visualizar a documentação da API
    app.MapScalarApiReference(options =>
    {
        options.Title = "API MCP Intellicare - Chatbot Geralda";
        options.Theme = ScalarTheme.Purple;
    });
}

app.MapDefaultEndpoints();

// Mapear endpoints da API
app.MapEstabelecimentoCnesEndpoints();
app.MapJornadasEndpoints();

app.Run();

