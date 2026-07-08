namespace Parking.Server.Models;

public record PagoRegistrarDto(
    string Placa,
    int AlcoholApto,
    string Operario,
    string? AlcoholCodigo
);
