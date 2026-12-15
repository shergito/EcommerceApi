using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

public static class DbSeeder
{
    public static async Task InicializarAsync(
        ApplicationDbContext context)
    {
        if (await context.Categorias.AnyAsync())
        {
            return;
        }

        var categorias = new List<Categoria>
        {
            new Categoria
            {
                Nombre = "Accesorios"
            },
            new Categoria
            {
                Nombre = "Computadoras"
            },
            new Categoria
            {
                Nombre = "Almacenamiento"
            }
        };

        context.Categorias.AddRange(categorias);

        await context.SaveChangesAsync();

        var productos = new List<Producto>
        {
            new Producto
            {
                Nombre = "Mouse inalámbrico",
                Precio = 80m,
                Stock = 20,
                CategoriaId = categorias[0].Id
            },
            new Producto
            {
                Nombre = "Teclado USB",
                Precio = 95m,
                Stock = 12,
                CategoriaId = categorias[0].Id
            },
            new Producto
            {
                Nombre = "Audífonos gamer",
                Precio = 150m,
                Stock = 8,
                CategoriaId = categorias[0].Id
            },
            new Producto
            {
                Nombre = "Laptop Lenovo",
                Precio = 3500m,
                Stock = 4,
                CategoriaId = categorias[1].Id
            },
            new Producto
            {
                Nombre = "Monitor LED 24",
                Precio = 850m,
                Stock = 6,
                CategoriaId = categorias[1].Id
            },
            new Producto
            {
                Nombre = "Memoria USB 64GB",
                Precio = 65m,
                Stock = 15,
                CategoriaId = categorias[2].Id
            },
            new Producto
            {
                Nombre = "Disco SSD 480GB",
                Precio = 280m,
                Stock = 5,
                CategoriaId = categorias[2].Id
            },
            new Producto
            {
                Nombre = "Disco duro 1TB",
                Precio = 320m,
                Stock = 3,
                CategoriaId = categorias[2].Id
            }
        };

        context.Productos.AddRange(productos);

        await context.SaveChangesAsync();
    }
}