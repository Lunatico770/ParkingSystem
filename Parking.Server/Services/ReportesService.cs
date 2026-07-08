using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class ReportesService
{
    private readonly DbConnectionFactory db;
    private readonly CajaService caja;

    public ReportesService(DbConnectionFactory db, CajaService caja)
    {
        this.db = db;
        this.caja = caja;
    }

    public List<object> ListarPagos(string desde, string hasta)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                P.HoraPago,
                V.Placa,
                E.Nombre,
                P.Operario,
                P.Tiempo1Min,
                P.Tiempo2Min,
                P.Valor,
                IFNULL(P.AlcoholCodigo, ''),
                IFNULL(P.AlcoholOrigen, 'MANUAL'),
                CASE
                    WHEN SC.ModoTarifa = 0 THEN 'Fija'
                    WHEN SC.ModoTarifa = 1 THEN 'Tiempo'
                    WHEN SC.ModoTarifa = 2 THEN 'Variable'
                END AS Tipo
            FROM Pagos P
            JOIN Vehiculos V ON V.Id = P.VehiculoId
            JOIN Empresas E ON E.Id = V.EmpresaId
            JOIN SistemaConfig SC ON SC.Id = 1
            WHERE date(P.HoraPago) BETWEEN $d AND $h
            ORDER BY P.HoraPago;
        ";
        cmd.Parameters.AddWithValue("$d", desde);
        cmd.Parameters.AddWithValue("$h", hasta);

        using var r = cmd.ExecuteReader();
        var lista = new List<object>();

        while (r.Read())
        {
            lista.Add(new
            {
                fecha = DateTime.Parse(r.GetString(0)),
                placa = r.GetString(1),
                empresa = r.GetString(2),
                operario = r.GetString(3),
                tiempo1 = r.GetInt32(4),
                tiempo2 = r.GetInt32(5),
                valor = r.GetInt32(6),
                alcoholCodigo = r.GetString(7),
                alcoholOrigen = r.GetString(8),
                tipoTarifa = r.GetString(9)
            });
        }

        return lista;
    }

    public List<object> ListarMultas(string desde, string hasta)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                M.HoraRegistro,
                V.Placa,
                E.Nombre,
                M.Zona,
                M.MinutosExcedidos,
                M.Valor
            FROM Multas M
            JOIN Vehiculos V ON V.Id = M.VehiculoId
            JOIN Empresas E ON E.Id = V.EmpresaId
            WHERE date(M.HoraRegistro) BETWEEN $d AND $h
            ORDER BY M.HoraRegistro;
        ";
        cmd.Parameters.AddWithValue("$d", desde);
        cmd.Parameters.AddWithValue("$h", hasta);

        using var r = cmd.ExecuteReader();
        var lista = new List<object>();

        while (r.Read())
        {
            lista.Add(new
            {
                fecha = r.GetString(0),
                placa = r.GetString(1),
                empresa = r.GetString(2),
                zona = r.GetInt32(3),
                minutos = r.GetInt32(4),
                valor = r.GetInt32(5)
            });
        }

        return lista;
    }

    public List<CajaDto> ListarCajas(string desde, string hasta)
        => caja.ListarCajas(desde, hasta);

    public List<CajaDto> ListarCajas()
        => caja.ListarCajas();
}
