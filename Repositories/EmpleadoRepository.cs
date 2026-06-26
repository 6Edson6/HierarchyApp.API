using HierarchyApp.API.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HierarchyApp.API.Repositories;

public interface IEmpleadoRepository
{
    Task<IEnumerable<EmpleadoNodo>> GetHierarchyAsync();
    Task<IEnumerable<Empleado>> GetAllAsync();
    Task<Empleado?> GetByIdAsync(int id);
    Task<int> InsertAsync(EmpleadoRequest request);
    Task UpdateAsync(int id, EmpleadoRequest request);
    Task DeleteAsync(int id);
}

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly string _connectionString;

    public EmpleadoRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")!;
    }

    private SqlConnection GetConnection() => new(_connectionString);

    public async Task<IEnumerable<EmpleadoNodo>> GetHierarchyAsync()
    {
        var rows = new List<EmpleadoNodo>();
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_GetHierarchy", conn) { CommandType = CommandType.StoredProcedure };
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            rows.Add(new EmpleadoNodo
            {
                Id     = reader.GetInt32(0),
                Puesto = reader.GetString(1),
                Nombre = reader.GetString(2),
                IdJefe = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                Nivel  = reader.GetInt32(4),
                Ruta   = reader.GetString(5)
            });
        }
        return rows;
    }

    public async Task<IEnumerable<Empleado>> GetAllAsync()
    {
        var list = new List<Empleado>();
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_GetAllEmpleados", conn) { CommandType = CommandType.StoredProcedure };
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Empleado
            {
                Id     = reader.GetInt32(0),
                Puesto = reader.GetString(1),
                Nombre = reader.GetString(2),
                IdJefe = reader.IsDBNull(3) ? null : reader.GetInt32(3)
            });
        }
        return list;
    }

    public async Task<Empleado?> GetByIdAsync(int id)
    {
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_GetEmpleadoById", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Empleado
            {
                Id     = reader.GetInt32(0),
                Puesto = reader.GetString(1),
                Nombre = reader.GetString(2),
                IdJefe = reader.IsDBNull(3) ? null : reader.GetInt32(3)
            };
        }
        return null;
    }

    public async Task<int> InsertAsync(EmpleadoRequest request)
    {
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_InsertEmpleado", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@Puesto", request.Puesto);
        cmd.Parameters.AddWithValue("@Nombre", request.Nombre);
        cmd.Parameters.AddWithValue("@IdJefe", (object?)request.IdJefe ?? DBNull.Value);
        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task UpdateAsync(int id, EmpleadoRequest request)
    {
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_UpdateEmpleado", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@Id",     id);
        cmd.Parameters.AddWithValue("@Puesto", request.Puesto);
        cmd.Parameters.AddWithValue("@Nombre", request.Nombre);
        cmd.Parameters.AddWithValue("@IdJefe", (object?)request.IdJefe ?? DBNull.Value);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var conn = GetConnection();
        using var cmd = new SqlCommand("sp_DeleteEmpleado", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
