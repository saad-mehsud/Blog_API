using Blog_API.Controllers;
using Blog_API.Data;
using Blog_API.Exceptions;
using Blog_API.Services;
using Blog_API.Utils;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddHealthChecks()
    .AddCheck<HealthCheck>("healthcheck")
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

//Error Handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//Service Registration
builder.Services.AddTransient<IUserService,UserService>();


builder.Services.AddDbContext<DbConfig>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")!); 
    
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseExceptionHandler("/error");
app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions()
{
    ResponseWriter = HealthCheck.WriteResponse
});
app.Run();
