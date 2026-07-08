namespace Parking.Client.Models;

public class CambiarClaveDto
{
    public string usuario { get; set; } = "";

    public string claveActual { get; set; } = "";   // ✅ agregar

    public string claveNueva { get; set; } = "";
}
