using System.Diagnostics;
using ApiOptimization.Data;
using ApiOptimization.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")!;

if (connString == "")
{
    throw new Exception("coonection string was not loaded from env");
}

builder.Services.AddControllers();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<RequestRepository>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString(connString)));

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();
app.Run();