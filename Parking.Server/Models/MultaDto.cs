namespace Parking.Server.Models;

public record MultaDto(
    DateTime Fecha,
    string Placa,
    string Empresa,
    int Zona,
    int Minutos,
    int Valor
);
