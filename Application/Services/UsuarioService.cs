using GestionUsuariosApi.Application.DTOs;
using GestionUsuariosApi.Domain.Entities;
using GestionUsuariosApi.Domain.Interfaces;

namespace GestionUsuariosApi.Application.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPaisCiudadService _paisCiudadService;

    public UsuarioService(IUsuarioRepository usuarioRepository, IPaisCiudadService paisCiudadService)
    {
        _usuarioRepository = usuarioRepository;
        _paisCiudadService = paisCiudadService;
    }

    public async Task<Usuario> CrearUsuarioAsync(UsuarioDto datos)
    {
        var ubicacionValida = await _paisCiudadService.EsUbicacionValidaAsync(datos.PaisNacimiento, datos.Ciudad);
        if (!ubicacionValida)
            throw new ArgumentException("El país o la ciudad indicada no existe en el catálogo.");

        var nuevoUsuario = new Usuario
        {
            Nombre = datos.Nombre,
            Cedula = datos.Cedula,
            TipoCedula = datos.TipoCedula,
            FechaNacimiento = datos.FechaNacimiento,
            PaisNacimiento = datos.PaisNacimiento,
            CiudadNacimiento = datos.CiudadNacimiento,
            Genero = datos.Genero,
            Departamento = datos.Departamento,
            Ciudad = datos.Ciudad,
            Barrio = datos.Barrio,
            Zona = datos.Zona,
            Direccion = datos.Direccion,
            Telefono = datos.Telefono,
            Celular = datos.Celular,
            Email = datos.Email,
            Contrasena = datos.Contrasena,
            Estado = datos.Estado,
            FechaCreacion = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow
        };

        return await _usuarioRepository.CrearAsync(nuevoUsuario);
    }

    public async Task ModificarUsuarioAsync(int id, UsuarioDto datos)
    {
        var usuarioExistente = await _usuarioRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        var datosActualizados = new Usuario
        {
            Nombre = datos.Nombre,
            Cedula = datos.Cedula,
            TipoCedula = datos.TipoCedula,
            FechaNacimiento = datos.FechaNacimiento,
            PaisNacimiento = datos.PaisNacimiento,
            CiudadNacimiento = datos.CiudadNacimiento,
            Genero = datos.Genero,
            Departamento = datos.Departamento,
            Ciudad = datos.Ciudad,
            Barrio = datos.Barrio,
            Zona = datos.Zona,
            Direccion = datos.Direccion,
            Telefono = datos.Telefono,
            Celular = datos.Celular,
            Email = datos.Email,
            Estado = datos.Estado
        };

        usuarioExistente.ActualizarUsuario(datosActualizados);
        await _usuarioRepository.ActualizarAsync(usuarioExistente);
    }

    public async Task CambiarContrasenaAsync(int id, string nuevaContrasena)
    {
        var usuarioExistente = await _usuarioRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        usuarioExistente.CambiarContrasena(nuevaContrasena);
        await _usuarioRepository.ActualizarAsync(usuarioExistente);
    }

    public async Task<Usuario> ObtenerUsuarioAsync(int id)
    {
        return await _usuarioRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");
    }

    public async Task<IEnumerable<Usuario>> VerUsuariosAsync()
    {
        return await _usuarioRepository.ObtenerTodosAsync();
    }

    public async Task EliminarUsuarioAsync(int id)
    {
        var existente = await _usuarioRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        await _usuarioRepository.EliminarAsync(existente.Id);
    }
}
