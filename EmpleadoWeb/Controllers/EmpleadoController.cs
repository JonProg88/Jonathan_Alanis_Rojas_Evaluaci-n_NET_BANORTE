using EmpleadoWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class EmpleadoController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EmpleadoController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index(EmpleadoFilterViewModel filtros)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri("http://localhost:5006/"); // URL de tu API

        var query = $"api/empleado?pageNumber={filtros.PageNumber}&pageSize={filtros.PageSize}";

        if (filtros.IdEmpleado.HasValue)
            query += $"&idEmpleado={filtros.IdEmpleado.Value}";
        if (!string.IsNullOrEmpty(filtros.Nombre))
            query += $"&nombre={filtros.Nombre}";
        if (filtros.FechaInicio.HasValue)
            query += $"&fechaInicio={filtros.FechaInicio.Value:yyyy-MM-dd}";
        if (filtros.FechaFin.HasValue)
            query += $"&fechaFin={filtros.FechaFin.Value:yyyy-MM-dd}";
        if (!string.IsNullOrEmpty(filtros.Sucursal))
            query += $"&sucursal={filtros.Sucursal}";

        var response = await client.GetAsync(query);

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            filtros.Empleados = JsonSerializer.Deserialize<IEnumerable<Empleado>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Empleado>();
        }

        return View(filtros);
    }
}
