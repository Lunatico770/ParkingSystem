namespace Parking.Server.Models;

public record PagoPreviewRequestDto(
    string Placa,
    int ConductorId
);
