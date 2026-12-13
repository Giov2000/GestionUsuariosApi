using GestionUsuariosApi.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionUsuariosApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogosController : ControllerBase
{
    private readonly IPaisCiudadService _paisCiudadService;

    public CatalogosController(IPaisCiudadService paisCiudadService)
    {
        _paisCiudadService = paisCiudadService;
    }

    [HttpGet("paises-ciudades")]
    public async Task<IActionResult> ObtenerPaisesYCiudades()
    {
        var datos = await _paisCiudadService.ObtenerPaisesYCiudadesAsync();
        return Ok(datos);
    }
}
