namespace Parking.Client.Models;

public class EmpresaDto
{
    public int id { get; set; }
    public string nombre { get; set; } = "";
    public bool activo { get; set; }
}

public class EmpresaCrearDto
{
    public string nombre { get; set; } = "";
}

public class EmpresaEditarDto
{
    public string nombre { get; set; } = "";
}
