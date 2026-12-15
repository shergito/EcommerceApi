using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Npgsql;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repo;

    public PedidoService(IPedidoRepository repo)
    {
        _repo = repo;
    }

    public async Task<(bool Exito, string Error,
        int CodigoHttp, PedidoConfirmadoDto? Resultado)>
        ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        try
        {
            var resultado =
                await _repo.EjecutarTransaccionAsync(async () =>
            {
                var pedido = new Pedido
                {
                    ClienteNombre = dto.ClienteNombre,
                    ClienteEmail = dto.ClienteEmail,
                    Fecha = DateTime.UtcNow,
                    Total = 0
                };

                int totalArticulos = 0;

                // Agrupar productos repetidos
                var items = dto.Items
                    .GroupBy(i => i.ProductoId)
                    .Select(g => new
                    {
                        ProductoId = g.Key,
                        Cantidad = g.Sum(i => i.Cantidad)
                    });

                foreach (var item in items)
                {
                    var producto =
                        await _repo.ObtenerProductoAsync(
                            item.ProductoId);

                    if (producto == null)
                    {
                        throw new PedidoException(
                            404,
                            $"Producto {item.ProductoId} no encontrado.");
                    }

                    if (producto.Stock < item.Cantidad)
                    {
                        throw new PedidoException(
                            409,
                            $"Stock insuficiente para {producto.Nombre}. " +
                            $"Disponible: {producto.Stock}.");
                    }

                    // Zero Trust: precio obtenido del servidor
                    decimal subtotal =
                        producto.Precio * item.Cantidad;

                    var detalle = new DetallePedido
                    {
                        ProductoId = producto.Id,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.Precio,
                        Subtotal = subtotal
                    };

                    producto.Stock -= item.Cantidad;

                    pedido.Detalles.Add(detalle);

                    pedido.Total += subtotal;

                    totalArticulos += item.Cantidad;
                }

                await _repo.GuardarPedidoAsync(pedido);

                return new PedidoConfirmadoDto(
                    pedido.Id,
                    pedido.Fecha,
                    pedido.ClienteNombre,
                    pedido.Total,
                    totalArticulos
                );
            });

            return (true, "", 201, resultado);
        }
        catch (PedidoException ex)
        {
            return (false, ex.Message, ex.CodigoHttp, null);
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            return (false,
                "Compra simultánea detectada. Intente nuevamente.",
                409, null);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                && pg.SqlState == "40001")
        {
            return (false,
                "El inventario cambió. Intente nuevamente.",
                409, null);
        }
    }

    private class PedidoException : Exception
    {
        public int CodigoHttp { get; }

        public PedidoException(int codigoHttp, string mensaje)
            : base(mensaje)
        {
            CodigoHttp = codigoHttp;
        }
    }
}