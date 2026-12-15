using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ApplicationDbContext _context;

    public ProductoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductoCatalogoDto>>
        BuscarCatalogoAsync(
            int? categoriaId,
            decimal? precioMax,
            bool? soloDisponibles,
            string? termino)
    {
        var query = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .AsQueryable();

        if (categoriaId.HasValue)
        {
            query = query.Where(
                p => p.CategoriaId == categoriaId.Value);
        }

        if (precioMax.HasValue)
        {
            query = query.Where(
                p => p.Precio <= precioMax.Value);
        }

        if (soloDisponibles == true)
        {
            query = query.Where(p => p.Stock > 0);
        }

        if (!string.IsNullOrWhiteSpace(termino))
        {
            query = query.Where(p =>
                EF.Functions.ILike(
                    p.Nombre, $"%{termino}%"));
        }

        return await query
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoCatalogoDto(
                p.Id,
                p.Nombre,
                p.Precio,
                p.Stock,
                p.Categoria.Nombre
            ))
            .ToListAsync();
    }
}