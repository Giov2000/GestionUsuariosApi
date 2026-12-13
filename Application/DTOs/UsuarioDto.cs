using System.ComponentModel.DataAnnotations;

namespace GestionUsuariosApi.Application.DTOs;

public class UsuarioDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cédula es obligatoria.")]
    public int Cedula { get; set; }

    [Range(1, int.MaxValue)]
    public int TipoCedula { get; set; }

    [Required]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El país de nacimiento es obligatorio.")]
    public string PaisNacimiento { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad de nacimiento es obligatoria.")]
    public string CiudadNacimiento { get; set; } = string.Empty;

    [Required]
    public string Genero { get; set; } = string.Empty;

    [Required]
    public string Departamento { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    public string Ciudad { get; set; } = string.Empty;

    public string Barrio { get; set; } = string.Empty;
    public string Zona { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    public string Direccion { get; set; } = string.Empty;

    public int Telefono { get; set; }
    public int Celular { get; set; }

    [Required, EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    public string Contrasena { get; set; } = string.Empty;

    public bool Estado { get; set; } = true;
}

public class CambiarContrasenaDto
{
    [Required, MinLength(6)]
    public string NuevaContrasena { get; set; } = string.Empty;
}
