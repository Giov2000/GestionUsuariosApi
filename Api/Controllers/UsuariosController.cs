using GestionUsuariosApi.Application.DTOs;
using GestionUsuariosApi.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionUsuariosApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> CrearUsuario([FromBody] UsuarioDto dto)
    {
        try
        {
            var creado = await _usuarioService.CrearUsuarioAsync(dto);
            return CreatedAtAction(nameof(ObtenerUsuario), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerUsuario(int id)
    {
        try
        {
            var usuario = await _usuarioService.ObtenerUsuarioAsync(id);
            return Ok(usuario);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> VerUsuarios()
    {
        var usuarios = await _usuarioService.VerUsuariosAsync();
        return Ok(usuarios);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ModificarUsuario(int id, [FromBody] UsuarioDto dto)
    {
        try
        {
            await _usuarioService.ModificarUsuarioAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPatch("{id:int}/contrasena")]
    public async Task<IActionResult> CambiarContrasena(int id, [FromBody] CambiarContrasenaDto dto)
    {
        try
        {
            await _usuarioService.CambiarContrasenaAsync(id, dto.NuevaContrasena);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        try
        {
            await _usuarioService.EliminarUsuarioAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
