using Dapper;
using EmpleadoApi.Bussiness.Interfaces;
using EmpleadoApi.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmpleadoApi.Bussiness.Implements
{

    public class EmpleadoRepository : IEmpleadoRepository
    {

        private readonly string _connectionString;

        public EmpleadoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<Empleado> GetEmpleados(int pageNumber, 
                                                  int pageSize, 
                                                  int? idEmpleado = null, 
                                                  string? nombre = null, 
                                                  DateTime? fechaInicio = null, 
                                                  DateTime? fechaFin = null, 
                                                  string? sucursal = null)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IdEmpleado = idEmpleado,
                Nombre = nombre,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Sucursal = sucursal
            };

            return connection.Query<Empleado>("sp_GetEmpleados",parameters, commandType: CommandType.StoredProcedure);

        }
    }
}
