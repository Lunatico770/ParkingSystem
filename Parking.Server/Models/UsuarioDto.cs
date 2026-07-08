namespace Parking.Server.Models;

public class UsuarioDto
{
    public int id { get; set; }
    public string usuario { get; set; } = "";
    public string rol { get; set; } = "";
    public bool activo { get; set; }
}
