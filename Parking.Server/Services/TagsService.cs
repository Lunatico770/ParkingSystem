using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class TagsService
{
    private readonly DbConnectionFactory db;
    private readonly AuditoriaService auditoria;

    public TagsService(DbConnectionFactory db, AuditoriaService auditoria)
    {
        this.db = db;
        this.auditoria = auditoria;
    }

    public List<TagDto> Listar()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                T.Id,
                V.Placa,
                T.CodigoWiegand,
                T.Tipo,
                T.Activo
            FROM Tags T
            JOIN Vehiculos V ON V.Id = T.VehiculoId
            WHERE T.Activo = 1
            ORDER BY V.Placa;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<TagDto>();

        while (r.Read())
        {
            lista.Add(new TagDto(
                r.GetInt32(0),
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                r.GetInt32(4) == 1));
        }

        return lista;
    }

    public List<VehiculoTagDto> ExportarVehiculosTags()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                V.Placa,
                E.Nombre as Empresa,
                IFNULL(T.CodigoWiegand, '') as Tag
            FROM Vehiculos V
            LEFT JOIN Empresas E ON E.Id = V.EmpresaId
            LEFT JOIN Tags T ON T.VehiculoId = V.Id;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<VehiculoTagDto>();

        while (r.Read())
        {
            lista.Add(new VehiculoTagDto
            {
                placa = r["Placa"].ToString() ?? "",
                empresa = r["Empresa"].ToString() ?? "",
                tag = r["Tag"].ToString() ?? ""
            });
        }

        return lista;
    }

    public (bool ok, string mensaje) AsignarDirecto(string codigo, int vehiculoId, string lector)
    {
        try
        {
            using var con = db.CreateConnection();
            con.Open();

            var checkCmd = con.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Vehiculos WHERE Id = $id AND Activo = 1";
            checkCmd.Parameters.AddWithValue("$id", vehiculoId);

            if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                return (false, "Vehículo no encontrado o inactivo");

            var datosCmd = con.CreateCommand();
            datosCmd.CommandText = @"
                SELECT V.Placa,
                       IFNULL((SELECT CodigoWiegand FROM Tags WHERE VehiculoId = V.Id AND Activo = 1 ORDER BY Id DESC LIMIT 1), '')
                FROM Vehiculos V
                WHERE V.Id = $id;
            ";
            datosCmd.Parameters.AddWithValue("$id", vehiculoId);

            string placa = "";
            string tagAnterior = "";
            using (var datos = datosCmd.ExecuteReader())
            {
                if (datos.Read())
                {
                    placa = datos.GetString(0);
                    tagAnterior = datos.GetString(1);
                }
            }

            var deactivateCmd = con.CreateCommand();
            deactivateCmd.CommandText = "UPDATE Tags SET Activo = 0 WHERE VehiculoId = $id";
            deactivateCmd.Parameters.AddWithValue("$id", vehiculoId);
            deactivateCmd.ExecuteNonQuery();

            var insertCmd = con.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Tags (VehiculoId, CodigoWiegand, Tipo, Activo, FechaAsignacion)
                VALUES ($vehiculoId, $codigo, $tipo, 1, $fecha)
                ON CONFLICT(CodigoWiegand)
                DO UPDATE SET
                    VehiculoId = excluded.VehiculoId,
                    Tipo = excluded.Tipo,
                    Activo = 1,
                    FechaAsignacion = excluded.FechaAsignacion;
            ";
            insertCmd.Parameters.AddWithValue("$vehiculoId", vehiculoId);
            insertCmd.Parameters.AddWithValue("$codigo", codigo);
            insertCmd.Parameters.AddWithValue("$tipo", lector);
            insertCmd.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            insertCmd.ExecuteNonQuery();

            bool esReasignacion = !string.IsNullOrWhiteSpace(tagAnterior);
            auditoria.Registrar(
                "SISTEMA",
                esReasignacion ? "REASIGNAR_TAG" : "ASIGNAR_TAG_VEHICULO",
                placa,
                esReasignacion ? "Reasignación o reemplazo de tag" : "Asignación de tag a vehículo",
                esReasignacion
                    ? $"VehiculoId: {vehiculoId}. Tag anterior: {tagAnterior}. Tag nuevo: {codigo}. Lector: {lector}"
                    : $"VehiculoId: {vehiculoId}. Tag: {codigo}. Lector: {lector}");

            return (true, "Tag asignado correctamente");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return (false, "El tag ya está asignado a otro vehículo");
        }
        catch (Exception ex)
        {
            return (false, $"Error asignando tag: {ex.Message}");
        }
    }
}
