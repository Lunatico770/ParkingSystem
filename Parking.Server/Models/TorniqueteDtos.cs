namespace Parking.Server.Models;

public class EmpresaQrDto
{
    public int EmpresaId { get; set; }
    public string Empresa { get; set; } = "";
    public string CodigoQr { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime? FechaCreacion { get; set; }
}

public class TorniqueteConteoDto
{
    public string Fecha { get; set; } = "";
    public string Empresa { get; set; } = "";
    public int Torniquete1 { get; set; }
    public int Torniquete2 { get; set; }
    public int Total { get; set; }
}

public class RegistrarQrRequest
{
    public string CodigoQr { get; set; } = "";
    public int Torniquete { get; set; }
}
