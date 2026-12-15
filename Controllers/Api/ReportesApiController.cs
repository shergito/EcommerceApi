using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly IPedidoRepository _repo;

    public ReportesApiController(IPedidoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("resumen-ecommerce")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resultado =
            await _repo.ObtenerResumenAnaliticoAsync();

        return Ok(resultado);
    }
}