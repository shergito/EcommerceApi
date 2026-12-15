using EcommerceApi.DTOs;
using EcommerceApi.Models;

namespace EcommerceApi.Interfaces;

public interface IPedidoRepository
{
    Task<Producto?> ObtenerProductoAsync(int id);

    Task GuardarPedidoAsync(Pedido pedido);

    Task<T> EjecutarTransaccionAsync<T>(
        Func<Task<T>> operacion);

    Task<PedidoConfirmadoDto?> ObtenerPedidoAsync(int id);

    Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync();
}