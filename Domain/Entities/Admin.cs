namespace GestionUsuariosApi.Domain.Entities;

public class Admin : Usuario
{
    public string Rol { get; set; } = "Administrador";
}
