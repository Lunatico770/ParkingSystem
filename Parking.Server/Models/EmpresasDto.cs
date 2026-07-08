namespace Parking.Server.Models;

public record EmpresaCrearDto(string Nombre);

public record EmpresaEditarDto(string Nombre);

public class EmpresaDto
{
    public int id { get; set; }
    public string nombre { get; set; } = "";
    public bool activo { get; set; }
}


