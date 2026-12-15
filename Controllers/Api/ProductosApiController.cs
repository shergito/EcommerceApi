using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/productos")]
public class ProductosApiController : ControllerBase
{
    private readonly IProductoRepository _repo;

    public ProductosApiController(IProductoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino)
    {
        var resultado = await _repo.BuscarCatalogoAsync(
            categoriaId,
            precioMax,
            soloDisponibles,
            termino
        );

        return Ok(resultado);
    }
}