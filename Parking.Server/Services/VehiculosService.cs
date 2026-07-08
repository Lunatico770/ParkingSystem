using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class VehiculosService
{
    private readonly DbConnectionFactory db;
    private readonly AuditoriaService auditoria;

    public VehiculosService(DbConnectionFactory db, AuditoriaService auditoria)
    {
        this.db = db;
        this.auditoria = auditoria;
    }

    public object Crear(VehiculoCrearDto dto)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Vehiculos (EmpresaId, Placa, Activo, Estado, EsVip)
            VALUES ($empresaId, $placa, 1, 0, $vip);
        ";
        cmd.Parameters.AddWithValue("$empresaId", dto.EmpresaId);
        cmd.Parameters.AddWithValue("$placa", dto.Placa);
        cmd.Parameters.AddWithValue("$vip", dto.EsVip ? 1 : 0);

        try
        {
            cmd.ExecuteNonQuery();
            return new { ok = true, mensaje = "Vehículo creado" };
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return new { ok = false, mensaje = "La placa ya está registrada" };
        }
    }

    public List<VehiculoDto> Listar()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT V.Id, V.Placa, E.Nombre, V.Activo, V.Estado, IFNULL(V.EsVip, 0)
            FROM Vehiculos V
            JOIN Empresas E ON E.Id = V.EmpresaId
            ORDER BY V.Placa;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<VehiculoDto>();

        while (r.Read())
        {
            lista.Add(new VehiculoDto(
                r.GetInt32(0),
                r.GetString(1),
                r.GetString(2),
                r.GetInt32(3) == 1,
                r.GetInt32(4),
                r.GetInt32(5) == 1));
        }

        return lista;
    }

    public void CambiarEstado(int id, bool activo)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Vehiculos SET Activo = $estado WHERE Id = $id";
        cmd.Parameters.AddWithValue("$estado", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void Editar(int id, VehiculoEditarDto dto)
    {
        using var con = db.CreateConnection();
        con.Open();

        var anteriorCmd = con.CreateCommand();
        anteriorCmd.CommandText = "SELECT Placa, IFNULL(EsVip, 0) FROM Vehiculos WHERE Id = $id;";
        anteriorCmd.Parameters.AddWithValue("$id", id);

        string placa = "";
        bool vipAnterior = false;
        using (var anterior = anteriorCmd.ExecuteReader())
        {
            if (anterior.Read())
            {
                placa = anterior.GetString(0);
                vipAnterior = anterior.GetInt32(1) == 1;
            }
        }

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            UPDATE Vehiculos
            SET EmpresaId = $empresa,
                EsVip = $vip
            WHERE Id = $id;
        ";
        cmd.Parameters.AddWithValue("$empresa", dto.EmpresaId);
        cmd.Parameters.AddWithValue("$vip", dto.EsVip ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();

        if (vipAnterior != dto.EsVip)
        {
            auditoria.Registrar(
                "ADMIN",
                "CAMBIAR_VIP_VEHICULO",
                placa,
                "Cambio de VIP",
                $"VehiculoId: {id}. VIP anterior: {(vipAnterior ? "Sí" : "No")}. VIP nuevo: {(dto.EsVip ? "Sí" : "No")}");
        }
    }

    public List<VehiculoDto> Buscar(string? placa, int? empresaId, int? activo)
    {
        using var con = db.CreateConnection();
        con.Open();

        var sql = @"
            SELECT V.Id, V.Placa, E.Nombre, V.Activo, V.Estado, IFNULL(V.EsVip, 0)
            FROM Vehiculos V
            JOIN Empresas E ON E.Id = V.EmpresaId
            WHERE 1 = 1
        ";

        var cmd = con.CreateCommand();

        if (!string.IsNullOrWhiteSpace(placa))
        {
            sql += " AND V.Placa LIKE $placa ";
            cmd.Parameters.AddWithValue("$placa", $"%{placa}%");
        }

        if (empresaId.HasValue)
        {
            sql += " AND V.EmpresaId = $empresaId ";
            cmd.Parameters.AddWithValue("$empresaId", empresaId.Value);
        }

        if (activo.HasValue)
        {
            sql += " AND V.Activo = $activo ";
            cmd.Parameters.AddWithValue("$activo", activo.Value);
        }

        cmd.CommandText = sql + " ORDER BY V.Placa;";

        using var r = cmd.ExecuteReader();
        var lista = new List<VehiculoDto>();

        while (r.Read())
        {
            lista.Add(new VehiculoDto(
                r.GetInt32(0),
                r.GetString(1),
                r.GetString(2),
                r.GetInt32(3) == 1,
                r.GetInt32(4),
                r.GetInt32(5) == 1));
        }

        return lista;
    }

    public List<VehiculoPresenteDto> ListarPresentes()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                V.Placa,
                E.Nombre,
                V.Estado,
                CASE WHEN V.EsVip = 1 THEN 'VIP' ELSE 'Normal' END,
                I.HoraIngreso,
                I.HoraConfirmacion
            FROM Vehiculos V
            JOIN Empresas E ON E.Id = V.EmpresaId
            JOIN Ingresos I ON I.Id = (
                SELECT I2.Id
                FROM Ingresos I2
                WHERE I2.VehiculoId = V.Id
                  AND I2.Cerrado = 0
                ORDER BY I2.Id DESC
                LIMIT 1
            )
            WHERE V.Estado IN (1,2,3)
            ORDER BY I.HoraIngreso DESC;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<VehiculoPresenteDto>();

        while (r.Read())
        {
            lista.Add(new VehiculoPresenteDto(
                r.GetString(0),
                r.GetString(1),
                r.GetInt32(2),
                r.GetString(3),
                DateTime.Parse(r.GetString(4)),
                r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5))));
        }

        return lista;
    }

    public List<VehiculoComboDto> ListarCombo()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Placa
            FROM Vehiculos
            WHERE Activo = 1
            ORDER BY Placa;
        ";

        using var r = cmd.ExecuteReader();
        var lista = new List<VehiculoComboDto>();

        while (r.Read())
        {
            lista.Add(new VehiculoComboDto
            {
                id = r.GetInt32(0),
                placa = r.GetString(1)
            });
        }

        return lista;
    }

    public object LimpiarPresentes(string usuario, string motivo)
    {
        usuario = (usuario ?? "").Trim();
        motivo = (motivo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(usuario))
            return new { ok = false, mensaje = "Usuario requerido.", cantidad = 0 };

        if (string.IsNullOrWhiteSpace(motivo))
            motivo = "Limpieza inicial de puesta en marcha";

        using var con = db.CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var contar = con.CreateCommand();
        contar.Transaction = tx;
        contar.CommandText = @"
            SELECT COUNT(*)
            FROM Ingresos I
            JOIN Vehiculos V ON V.Id = I.VehiculoId
            WHERE I.Cerrado = 0
              AND V.Estado IN (1,2,3);
        ";

        int cantidad = Convert.ToInt32(contar.ExecuteScalar());
        if (cantidad == 0)
        {
            tx.Commit();
            return new { ok = true, mensaje = "No hay entradas presentes para limpiar.", cantidad = 0 };
        }

        string ahora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var cerrar = con.CreateCommand();
        cerrar.Transaction = tx;
        cerrar.CommandText = @"
            UPDATE Ingresos
            SET Cerrado = 1,
                HoraSalida = COALESCE(HoraSalida, $ahora),
                Observacion = TRIM(COALESCE(Observacion, '') || ' | Limpieza presentes: ' || $motivo),
                UsuarioRegistro = COALESCE(UsuarioRegistro, $usuario)
            WHERE Cerrado = 0
              AND VehiculoId IN (
                  SELECT Id
                  FROM Vehiculos
                  WHERE Estado IN (1,2,3)
              );
        ";
        cerrar.Parameters.AddWithValue("$ahora", ahora);
        cerrar.Parameters.AddWithValue("$motivo", motivo);
        cerrar.Parameters.AddWithValue("$usuario", usuario);
        cerrar.ExecuteNonQuery();

        var reset = con.CreateCommand();
        reset.Transaction = tx;
        reset.CommandText = @"
            UPDATE Vehiculos
            SET Estado = 0
            WHERE Estado IN (1,2,3);
        ";
        reset.ExecuteNonQuery();

        var auditar = con.CreateCommand();
        auditar.Transaction = tx;
        auditar.CommandText = @"
            INSERT INTO AuditoriaEventos
                (Fecha, Usuario, Accion, Placa, Motivo, Observacion)
            VALUES
                ($fecha, $usuario, 'LIMPIAR_VEHICULOS_PRESENTES', NULL, $motivo, $observacion);
        ";
        auditar.Parameters.AddWithValue("$fecha", ahora);
        auditar.Parameters.AddWithValue("$usuario", usuario);
        auditar.Parameters.AddWithValue("$motivo", motivo);
        auditar.Parameters.AddWithValue("$observacion", $"Entradas cerradas: {cantidad}");
        auditar.ExecuteNonQuery();

        tx.Commit();

        return new
        {
            ok = true,
            mensaje = $"Limpieza completada. Entradas cerradas: {cantidad}.",
            cantidad
        };
    }
}
