using GestionUsuariosApi.Domain.Entities;
using GestionUsuariosApi.Domain.Interfaces;
using GestionUsuariosApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionUsuariosApi.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id) =>
        await _context.Usuarios.FindAsync(id);

    public async Task<IEnumerable<Usuario>> ObtenerTodosAsync() =>
        await _context.Usuarios.AsNoTracking().ToListAsync();

    public async Task<Usuario> CrearAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task ActualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is not null)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
