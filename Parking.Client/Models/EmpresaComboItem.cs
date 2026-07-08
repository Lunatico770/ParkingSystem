namespace Parking.Client.Models;

public class EmpresaComboItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";

    public override string ToString() => Nombre;
}
