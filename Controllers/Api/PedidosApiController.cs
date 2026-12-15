using Microsoft.AspNetCore.Mvc;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly IPedidoService _service;
    private readonly IPedidoRepository _repo;

    public PedidosApiController(
        IPedidoService service,
        IPedidoRepository repo)
    {
        _service = service;
        _repo = repo;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearPedidoDto dto)
    {
        var resultado =
            await _service.ProcesarPedidoAsync(dto);

        if (!resultado.Exito)
        {
            return StatusCode(
                resultado.CodigoHttp,
                new { mensaje = resultado.Error }
            );
        }

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.Resultado!.PedidoId },
            resultado.Resultado
        );
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var pedido = await _repo.ObtenerPedidoAsync(id);

        if (pedido == null)
        {
            return NotFound();
        }

        return Ok(pedido);
    }
}