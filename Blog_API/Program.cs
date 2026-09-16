using Blog_API.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<DbConfig>(options =>
{
    try
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")!);
        Console.WriteLine("Database connection established successfully.");
    }
    catch (Exception e)
    {
        Console.Error.WriteLine($"Error: {e.Message}");
    }
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
