namespace JerarquiaEmpleados.Api.Models
{
    public class EmpleadoRequest
    {
        public string Puesto { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int? CodigoJefe { get; set; }
    }
}