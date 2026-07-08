namespace Parking.Server.Models;

public record VehiculoCrearDto(
    int EmpresaId,
    string Placa,
    bool EsVip
);
