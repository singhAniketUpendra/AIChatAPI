
using Google.GenAI;
using Microsoft.Extensions.AI;
using AIChatAPI.Services;
using AIChatAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Configure Swagger / OpenAPI for .NET 8
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Read Gemini configuration
var geminiApiKey = builder.Configuration["Gemini:ApiKey"];
var geminiModel = builder.Configuration["Gemini:Model"];

if (string.IsNullOrWhiteSpace(geminiApiKey))
{
    throw new InvalidOperationException(
        "Gemini API key is missing.");
}

if (string.IsNullOrWhiteSpace(geminiModel))
{
    throw new InvalidOperationException(
        "Gemini model is missing.");
}

// Register Gemini through Microsoft's IChatClient
builder.Services.AddSingleton<IChatClient>(_ =>
{
    var client = new Client(apiKey: geminiApiKey);

    return client.AsIChatClient(geminiModel);
});
builder.Services.AddScoped<IAIService, AIService>();


var app = builder.Build();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
