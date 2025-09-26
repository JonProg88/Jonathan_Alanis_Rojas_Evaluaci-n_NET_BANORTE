using EmpleadoApi.Models;

namespace EmpleadoApi.Bussiness.Interfaces
{
    public interface IEmpleadoRepository
    {
        IEnumerable<Empleado> GetEmpleados(int pageNumber, 
                                           int pageSize,
                                           int? idEmpleado = null, 
                                           string? nombre = null,
                                           DateTime? fechaInicio = null, 
                                           DateTime? fechaFin = null,
                                           string? sucursal = null);
    }
}
