using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Use builder.Configuration for environment variables, fallback to DotNetEnv for local dev
Env.Load();
var environment = builder.Configuration["ASPNETCORE_ENVIRONMENT"] ?? Env.GetString("ASPNETCORE_ENVIRONMENT");
var apiKey = builder.Configuration["API_KEY"] ?? Env.GetString("API_KEY");
var app = builder.Build();

app.Logger.LogInformation("Running in: {Environment}", environment);
app.Logger.LogInformation("Using API Key: {ApiKey}", apiKey);



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/", () => "Hello from Azure! Try /weatherforecast or /env to see your settings.");

app.MapGet("/env", () => new { 
    Environment = environment, 
    ApiKey = apiKey,
    Message = "Values retrieved from Azure App Settings (synced from .env)"
});

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
