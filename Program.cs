using ApiRestProducts.Data;
using ApiRestProducts.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar DbContext en memoria
builder.Services.AddDbContext<ProductContext>(options =>
    options.UseInMemoryDatabase("ProductosDB"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Inicializar datos de prueba
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductContext>();

    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Nombre = "Producto 1", Precio = 10.99m, Disponible = true },
            new Product { Nombre = "Producto 2", Precio = 20.50m, Disponible = false },
            new Product { Nombre = "Producto 3", Precio = 15.75m, Disponible = true }
        );
        context.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
