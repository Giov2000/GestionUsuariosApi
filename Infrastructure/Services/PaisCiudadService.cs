using GestionUsuariosApi.Domain.Interfaces;

namespace GestionUsuariosApi.Infrastructure.Services;

public class PaisCiudadService : IPaisCiudadService
{
    private static readonly Dictionary<string, List<string>> Catalogo = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Colombia"] = ["Medellín", "Bello", "Bogotá", "Cali", "Barranquilla"],
        ["México"] = ["Ciudad de México", "Guadalajara", "Monterrey"],
        ["Argentina"] = ["Buenos Aires", "Córdoba", "Rosario"]
    };

    public Task<IDictionary<string, List<string>>> ObtenerPaisesYCiudadesAsync()
    {
        IDictionary<string, List<string>> resultado = Catalogo.ToDictionary(k => k.Key, v => v.Value);
        return Task.FromResult(resultado);
    }

    public Task<bool> EsUbicacionValidaAsync(string pais, string ciudad)
    {
        if (!Catalogo.TryGetValue(pais.Trim(), out var ciudades))
            return Task.FromResult(false);

        var valida = ciudades.Any(c => string.Equals(c, ciudad.Trim(), StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(valida);
    }
}
