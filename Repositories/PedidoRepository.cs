using System.Data;
using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;

namespace EcommerceApi.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Producto?> ObtenerProductoAsync(int id)
    {
        return await _context.Productos.FindAsync(id);
    }

    public async Task GuardarPedidoAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<T> EjecutarTransaccionAsync<T>(
        Func<Task<T>> operacion)
    {
        await using var tx =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var resultado = await operacion();

            await tx.CommitAsync();

            return resultado;
        }
        catch
        {
            await tx.RollbackAsync();
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<PedidoConfirmadoDto?>
        ObtenerPedidoAsync(int id)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PedidoConfirmadoDto(
                p.Id,
                p.Fecha,
                p.ClienteNombre,
                p.Total,
                p.Detalles.Sum(d => d.Cantidad)
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<ResumenEcommerceDto>
        ObtenerResumenAnaliticoAsync()
    {
        var ingresos = await _context.Pedidos
            .AsNoTracking()
            .SumAsync(p => (decimal?)p.Total) ?? 0m;

        var totalPedidos = await _context.Pedidos
            .AsNoTracking()
            .CountAsync();

        var topProductos = await _context.DetallesPedido
            .AsNoTracking()
            .GroupBy(d => new
            {
                d.ProductoId,
                d.Producto.Nombre
            })
            .OrderByDescending(g => g.Sum(d => d.Cantidad))
            .ThenBy(g => g.Key.ProductoId)
            .Take(3)
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(d => d.Cantidad),
                g.Sum(d => d.Subtotal)
            ))
            .ToListAsync();

        var alertasStock = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .Select(p => new StockCriticoDto(
                p.Id,
                p.Nombre,
                p.Stock
            ))
            .ToListAsync();

        return new ResumenEcommerceDto(
            ingresos,
            totalPedidos,
            topProductos,
            alertasStock
        );
    }
}