namespace Parking.Client.Models;

public class EmpresaQrDto
{
    public int empresaId { get; set; }
    public string empresa { get; set; } = "";
    public string codigoQr { get; set; } = "";
    public bool activo { get; set; }
    public DateTime? fechaCreacion { get; set; }
}

public class TorniqueteConteoDto
{
    public string fecha { get; set; } = "";
    public string empresa { get; set; } = "";
    public int torniquete1 { get; set; }
    public int torniquete2 { get; set; }
    public int total { get; set; }
}
