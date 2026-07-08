namespace Parking.Client.Models;

public class TagAsignarDto
{
    public int VehiculoId { get; set; }

    public string CodigoWiegand { get; set; } = "";

    public string Tipo { get; set; } = "";
}
