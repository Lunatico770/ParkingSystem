using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class EmpresasService
{
    private readonly DbConnectionFactory db;

    public EmpresasService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public void Crear(string nombre)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT OR IGNORE INTO Empresas (Nombre, Activo)
            VALUES ($nombre, 1);
        ";
        cmd.Parameters.AddWithValue("$nombre", nombre);
        cmd.ExecuteNonQuery();
    }

    public List<EmpresaDto> Listar(bool soloActivas)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = soloActivas
            ? "SELECT Id, Nombre, Activo FROM Empresas WHERE Activo = 1 ORDER BY Nombre;"
            : "SELECT Id, Nombre, Activo FROM Empresas ORDER BY Nombre;";

        using var r = cmd.ExecuteReader();
        var lista = new List<EmpresaDto>();

        while (r.Read())
        {
            lista.Add(new EmpresaDto
            {
                id = r.GetInt32(0),
                nombre = r.GetString(1),
                activo = r.GetInt32(2) == 1
            });
        }

        return lista;
    }

    public void CambiarEstado(int id, bool activo)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Empresas SET Activo = $estado WHERE Id = $id";
        cmd.Parameters.AddWithValue("$estado", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void Editar(int id, string nombre)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE Empresas SET Nombre = $n WHERE Id = $id";
        cmd.Parameters.AddWithValue("$n", nombre);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}
