using JerarquiaEmpleados.Api.Models;
using JerarquiaEmpleados.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace JerarquiaEmpleados.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoRepository _repository;
        private readonly ILogger<EmpleadosController> _logger;

        public EmpleadosController(IEmpleadoRepository repository, ILogger<EmpleadosController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/empleados/arbol
        [HttpGet("arbol")]
        public async Task<ActionResult<IEnumerable<Empleado>>> ObtenerArbol()
        {
            var empleados = await _repository.ObtenerArbolAsync();
            return Ok(empleados);
            }

        // POST: api/empleados
        [HttpPost]
        public async Task<ActionResult> Insertar([FromBody] EmpleadoRequest empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.Puesto) || string.IsNullOrWhiteSpace(empleado.Nombre))
            {
                return BadRequest("Puesto y Nombre son obligatorios.");
            }

            var nuevoCodigo = await _repository.InsertarAsync(empleado);
            return CreatedAtAction(nameof(ObtenerArbol), new { }, new { Codigo = nuevoCodigo });
        }

        // PUT: api/empleados/5
        [HttpPut("{codigo}")]
        public async Task<ActionResult> Actualizar(int codigo, [FromBody] EmpleadoRequest empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.Puesto) || string.IsNullOrWhiteSpace(empleado.Nombre))
            {
                return BadRequest("Puesto y Nombre son obligatorios.");
            }

            try
            {
                await _repository.ActualizarAsync(codigo, empleado);
                return NoContent();
            }
            catch (SqlException ex)
            {
                // Captura los RAISERROR definidos en el stored procedure (p. ej. "no puede ser su propio jefe")
                _logger.LogWarning(ex, "Error de negocio al actualizar empleado {Codigo}", codigo);
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/empleados/5
        [HttpDelete("{codigo}")]
        public async Task<ActionResult> Eliminar(int codigo)
        {
            try
            {
                await _repository.EliminarAsync(codigo);
                return NoContent();
            }
            catch (SqlException ex)
            {
                // Captura el RAISERROR de "tiene subordinados asignados"
                _logger.LogWarning(ex, "Error de negocio al eliminar empleado {Codigo}", codigo);
                return BadRequest(ex.Message);
            }
        }
    }
}