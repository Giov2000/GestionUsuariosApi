namespace GestionUsuariosApi.Domain.Interfaces;

public interface IPaisCiudadService
{
    Task<IDictionary<string, List<string>>> ObtenerPaisesYCiudadesAsync();
    Task<bool> EsUbicacionValidaAsync(string pais, string ciudad);
}
