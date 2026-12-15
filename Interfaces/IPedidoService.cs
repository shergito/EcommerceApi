using EcommerceApi.DTOs;

namespace EcommerceApi.Interfaces;

public interface IPedidoService
{
    Task<(bool Exito, string Error, int CodigoHttp,
        PedidoConfirmadoDto? Resultado)>
        ProcesarPedidoAsync(CrearPedidoDto dto);
}