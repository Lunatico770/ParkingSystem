namespace Parking.Server.Models;

public class SistemaConfigDto
{
    public int ModoTarifa { get; set; }
    public int ValorMinutoT1 { get; set; }
    public int ValorMinutoT2 { get; set; }
    public int ValorFijo { get; set; }

    public bool MultasActivas { get; set; }

    // ✅ CONTROLADORA
    public string ControllerIP { get; set; } = "192.168.1.25";
    public int ControllerPort { get; set; } = 60000;
    public long ControllerSN { get; set; } = 423141843;
    public string TorniqueteControllerIP { get; set; } = "192.168.1.26";
    public int TorniqueteControllerPort { get; set; } = 60000;
    public long TorniqueteControllerSN { get; set; } = 423141844;

    // ZONA 1
    public bool MultaZona1_Habilitada { get; set; }
    public int MultaZona1_TiempoMax { get; set; }
    public int MultaZona1_Valor { get; set; }

    // ZONA 2
    public bool MultaZona2_Habilitada { get; set; }
    public int MultaZona2_TiempoMax { get; set; }
    public int MultaZona2_Valor { get; set; }

    // ZONA 3
    public bool MultaZona3_Habilitada { get; set; }
    public int MultaZona3_TiempoMax { get; set; }
    public int MultaZona3_Valor { get; set; }
}
