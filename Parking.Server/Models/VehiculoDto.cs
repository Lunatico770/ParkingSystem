namespace Parking.Server.Models;

public record VehiculoDto(
    int Id,
    string Placa,
    string Empresa,
    bool Activo,
    int Estado,
    bool Vip
);
