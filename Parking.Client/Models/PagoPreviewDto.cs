namespace Parking.Client.Models;

public class PagoPreviewDto
{
    public string Empresa { get; set; } = "";
    public string Nit { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Telefono { get; set; } = "";

    public string Placa { get; set; } = "";
    public string EmpresaVehiculo { get; set; } = "";
    public string Conductor { get; set; } = "";
    public string TipoVehiculo { get; set; } = "";

    public DateTime HoraIngreso { get; set; }
    public DateTime? HoraConfirmacion { get; set; }
    public int Tiempo1Min { get; set; }
    public int Tiempo2Min { get; set; }

    public string ModoTarifa { get; set; } = "";
    public int Valor { get; set; }
}
