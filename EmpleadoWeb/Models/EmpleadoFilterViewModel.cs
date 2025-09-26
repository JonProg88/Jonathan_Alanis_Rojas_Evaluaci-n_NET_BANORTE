namespace EmpleadoWeb.Models
{
    public class EmpleadoFilterViewModel
    {
        public int? IdEmpleado { get; set; }
        public string? Nombre { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? Sucursal { get; set; }

        // Resultados
        public IEnumerable<Empleado> Empleados { get; set; } = new List<Empleado>();

        // Paginación
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;
    }
}
