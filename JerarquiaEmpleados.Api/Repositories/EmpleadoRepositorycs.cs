using Dapper;
using JerarquiaEmpleados.Api.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JerarquiaEmpleados.Api.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly string _connectionString;

        public EmpleadoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontro la cadena de conexión");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Empleado>> ObtenerArbolAsync()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<Empleado>(
                "sp_ObtenerArbolEmpleados",
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertarAsync(EmpleadoRequest empleado)
        {
            using var connection = CreateConnection();
            var parametros = new
            {
                Puesto = empleado.Puesto,
                Nombre = empleado.Nombre,
                CodigoJefe = empleado.CodigoJefe
            };

            var nuevoCodigo = await connection.QuerySingleAsync<int>(
                "sp_InsertarEmpleado",
                parametros,
                commandType: CommandType.StoredProcedure);

            return nuevoCodigo;
        }

        public async Task ActualizarAsync(int codigo, EmpleadoRequest empleado)
        {
            using var connection = CreateConnection();
            var parametros = new
            {
                Codigo = codigo,
                Puesto = empleado.Puesto,
                Nombre = empleado.Nombre,
                CodigoJefe = empleado.CodigoJefe
            };

            await connection.ExecuteAsync(
                "sp_ActualizarEmpleado",
                parametros,
                commandType: CommandType.StoredProcedure);
        }

        public async Task EliminarAsync(int codigo)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_EliminarEmpleado",
                new { Codigo = codigo },
                commandType: CommandType.StoredProcedure);
        }
    }
}