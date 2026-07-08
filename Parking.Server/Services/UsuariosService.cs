using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class UsuariosService
{
    private readonly DbConnectionFactory db;
    private readonly AuditoriaService auditoria;

    public UsuariosService(DbConnectionFactory db, AuditoriaService auditoria)
    {
        this.db = db;
        this.auditoria = auditoria;
    }

    public List<UsuarioDto> Listar()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id, Usuario, Rol, Activo FROM Usuarios";

        using var r = cmd.ExecuteReader();
        var lista = new List<UsuarioDto>();

        while (r.Read())
        {
            lista.Add(new UsuarioDto
            {
                id = r.GetInt32(0),
                usuario = r.GetString(1),
                rol = r.GetString(2),
                activo = r.GetInt32(3) == 1
            });
        }

        return lista;
    }

    public string? Crear(UsuarioCrearDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.usuario) ||
            string.IsNullOrWhiteSpace(dto.password) ||
            string.IsNullOrWhiteSpace(dto.rol))
        {
            return "Datos incompletos";
        }

        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Usuarios (Usuario, Password, Rol, Activo)
            VALUES ($u, $p, $r, 1);
        ";
        cmd.Parameters.AddWithValue("$u", dto.usuario);
        cmd.Parameters.AddWithValue("$p", PasswordService.Hash(dto.password));
        cmd.Parameters.AddWithValue("$r", dto.rol);

        try
        {
            cmd.ExecuteNonQuery();
            return null;
        }
        catch (SqliteException ex)
        {
            return "Error creando usuario: " + ex.Message;
        }
    }

    public void CambiarEstado(int id, bool activo)
    {
        using var con = db.CreateConnection();
        con.Open();

        string usuario = ObtenerUsuarioPorId(con, id);

        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Usuarios SET Activo = $e WHERE Id = $id";
        cmd.Parameters.AddWithValue("$e", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();

        auditoria.Registrar(
            "ADMIN",
            activo ? "ACTIVAR_USUARIO" : "DESACTIVAR_USUARIO",
            null,
            "Activación/desactivación de usuario",
            $"UsuarioId: {id}. Usuario: {usuario}. Estado: {(activo ? "Activo" : "Inactivo")}");
    }

    public void CambiarRol(int id, string rol)
    {
        using var con = db.CreateConnection();
        con.Open();

        string usuario = ObtenerUsuarioPorId(con, id);
        string rolAnterior = ObtenerRolPorId(con, id);

        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Usuarios SET Rol = $r WHERE Id = $id";
        cmd.Parameters.AddWithValue("$r", rol);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();

        auditoria.Registrar(
            "ADMIN",
            "CAMBIAR_ROL_USUARIO",
            null,
            "Cambio de rol",
            $"UsuarioId: {id}. Usuario: {usuario}. Rol anterior: {rolAnterior}. Rol nuevo: {rol}");
    }

    public string? CambiarClave(CambiarClaveRequest req)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Password
            FROM Usuarios
            WHERE Usuario = $u
              AND Activo = 1;
        ";
        cmd.Parameters.AddWithValue("$u", req.Usuario);

        var storedPassword = cmd.ExecuteScalar()?.ToString();
        if (storedPassword == null || !PasswordService.Verify(req.ClaveActual, storedPassword))
            return "Clave actual incorrecta";

        var upd = con.CreateCommand();
        upd.CommandText = @"
            UPDATE Usuarios
            SET Password = $nueva
            WHERE Usuario = $u;
        ";
        upd.Parameters.AddWithValue("$u", req.Usuario);
        upd.Parameters.AddWithValue("$nueva", PasswordService.Hash(req.ClaveNueva));
        upd.ExecuteNonQuery();

        auditoria.Registrar(
            req.Usuario,
            "CAMBIAR_CLAVE",
            null,
            "Cambio de contraseña",
            $"Usuario: {req.Usuario}");

        return null;
    }

    private static string ObtenerUsuarioPorId(SqliteConnection con, int id)
    {
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Usuario FROM Usuarios WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar()?.ToString() ?? "";
    }

    private static string ObtenerRolPorId(SqliteConnection con, int id)
    {
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Rol FROM Usuarios WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar()?.ToString() ?? "";
    }
}
