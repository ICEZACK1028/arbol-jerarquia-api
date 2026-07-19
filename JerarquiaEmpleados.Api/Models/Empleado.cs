namespace JerarquiaEmpleados.Api.Models
{
    public class Empleado
    {
        public int Codigo { get; set; }
        public string Puesto { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int? CodigoJefe { get; set; }
        public int Nivel { get; set; }
        public string? Ruta { get; set; }
    }
}