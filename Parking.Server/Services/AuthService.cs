using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class AuthService
{
    private readonly DbConnectionFactory db;

    public AuthService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public LoginResult Login(LoginRequest req)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Rol, Activo, Password
            FROM Usuarios
            WHERE Usuario = $u;
        ";
        cmd.Parameters.AddWithValue("$u", req.Usuario);

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return LoginResult.Fail("Credenciales inválidas");

        if (r.GetInt32(1) == 0)
            return LoginResult.Fail("Usuario deshabilitado");

        string rol = r.GetString(0);
        string storedPassword = r.GetString(2);
        r.Close();

        if (!PasswordService.Verify(req.Password, storedPassword))
            return LoginResult.Fail("Credenciales inválidas");

        if (PasswordService.NeedsUpgrade(storedPassword))
            UpgradePassword(con, req.Usuario, req.Password);

        return LoginResult.Success(rol);
    }

    private static void UpgradePassword(Microsoft.Data.Sqlite.SqliteConnection con, string usuario, string password)
    {
        var update = con.CreateCommand();
        update.CommandText = "UPDATE Usuarios SET Password = $p WHERE Usuario = $u;";
        update.Parameters.AddWithValue("$u", usuario);
        update.Parameters.AddWithValue("$p", PasswordService.Hash(password));
        update.ExecuteNonQuery();
    }
}

public sealed record LoginResult(bool Ok, string? Mensaje, string? Rol)
{
    public static LoginResult Success(string rol) => new(true, null, rol);
    public static LoginResult Fail(string mensaje) => new(false, mensaje, null);
}
