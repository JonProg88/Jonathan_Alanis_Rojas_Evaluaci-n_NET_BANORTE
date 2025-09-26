using EmpleadoApi.Bussiness.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmpleadoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : Controller
    {
        private readonly IEmpleadoRepository _empleadoRepo;

        public EmpleadoController(IEmpleadoRepository empleadoRepo)
        {
            _empleadoRepo = empleadoRepo;
        }

        [HttpGet]
        public IActionResult GetEmpleados(int pageNumber = 1, 
                                          int pageSize = 5,
                                          int? idEmpleado = null, 
                                          string? nombre = null,
                                          DateTime? fechaInicio = null, 
                                          DateTime? fechaFin = null,
                                          string? sucursal = null)
                                                                {
                                                                    var empleados = _empleadoRepo.GetEmpleados(pageNumber, 
                                                                                                               pageSize, 
                                                                                                               idEmpleado, 
                                                                                                               nombre, 
                                                                                                               fechaInicio, 
                                                                                                               fechaFin, 
                                                                                                               sucursal);
                                                                    return Ok(empleados);
                                                                }

    }
}
