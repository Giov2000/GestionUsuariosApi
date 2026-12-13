namespace GestionUsuariosApi.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Cedula { get; set; }
    public int TipoCedula { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string PaisNacimiento { get; set; } = string.Empty;
    public string CiudadNacimiento { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Barrio { get; set; } = string.Empty;
    public string Zona { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public int Telefono { get; set; }
    public int Celular { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public bool Estado { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaModificacion { get; set; } = DateTime.UtcNow;

    public void ActualizarUsuario(Usuario datos)
    {
        Nombre = datos.Nombre;
        Cedula = datos.Cedula;
        TipoCedula = datos.TipoCedula;
        FechaNacimiento = datos.FechaNacimiento;
        PaisNacimiento = datos.PaisNacimiento;
        CiudadNacimiento = datos.CiudadNacimiento;
        Genero = datos.Genero;
        Departamento = datos.Departamento;
        Ciudad = datos.Ciudad;
        Barrio = datos.Barrio;
        Zona = datos.Zona;
        Direccion = datos.Direccion;
        Telefono = datos.Telefono;
        Celular = datos.Celular;
        Email = datos.Email;
        Estado = datos.Estado;
        FechaModificacion = DateTime.UtcNow;
    }

    public void CambiarContrasena(string nuevaContrasena)
    {
        if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Length < 6)
            throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");

        Contrasena = nuevaContrasena;
        FechaModificacion = DateTime.UtcNow;
    }

    public Usuario ObtenerUsuario() => this;
}
