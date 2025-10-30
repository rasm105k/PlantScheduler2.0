using PlantScheduler.Api.Models;
using PlantScheduler.Api.Repositories;
using PlantScheduler.Api.Services;
using PlantScheduler.BackEnd.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped(sp =>
{
    var plantDbConnectionString = builder.Configuration["PlantConnectionString"]!;
    return new PlantRepository(plantDbConnectionString);
});

builder.Services.AddScoped<ChatService>(sp =>
{
    var openAiApiKey = builder.Configuration["OpenAiApiKey"]!;
    return new ChatService(openAiApiKey);
});

builder.Services.AddScoped<FreeChatService>();

builder.Logging.ClearProviders();
builder.Logging.AddDebug();

builder.Logging.AddFilter("Microsoft", LogLevel.Warning); // hide framework info
builder.Logging.AddFilter("System", LogLevel.Warning);    // hide system info
builder.Logging.AddFilter("Default", LogLevel.Information); // your own logs

builder.Services.AddCors();

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.MapOpenApi();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyHeader()
          .AllowAnyMethod());

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});

app.Run();
