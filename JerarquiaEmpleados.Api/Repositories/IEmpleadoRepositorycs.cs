using JerarquiaEmpleados.Api.Models;

namespace JerarquiaEmpleados.Api.Repositories
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> ObtenerArbolAsync();
        Task<int> InsertarAsync(EmpleadoRequest empleado);
        Task ActualizarAsync(int codigo, EmpleadoRequest empleado);
        Task EliminarAsync(int codigo);
    }
}