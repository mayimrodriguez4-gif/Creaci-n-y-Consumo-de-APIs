using MiPrimerAPI.Data;
using MiPrimerAPI.Repositories;
using MiPrimerAPI.Services;
using Microsoft.EntityFrameworkCore;


/*
 Presentacion:
             
             Ultimo Parcial de Programacion II.
            
             Nombre y Matricula de los integrantes del grupo:
            
             Hidekel Ogando Lorenzo.   2024-1426
             Mayim Rodriguez Quezada.   2024-1686

             Profesora:  Eduandy Isabel Cruz abreu

             Fecha:   12/12/2025
 */

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// DbContext (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories & Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

// HttpClient for external API
builder.Services.AddHttpClient<ExternalApiService>();

// Swagger (opcional pero útil)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
