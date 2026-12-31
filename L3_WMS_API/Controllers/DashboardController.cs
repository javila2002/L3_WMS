using L3_WMS_API.Services;
using L3_WMS_Models.Dashboards;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace L3_WMS_API.Controllers;

[ApiController]
// TODO: agregar [Authorize] cuando la API configure autenticación (hoy Program.cs no la registra).
[Route("api/dashboards")]
// IMPORTANTE: aplicar aquí las políticas Authorize y el aislamiento por cliente/usuario que tenga tu API.
public sealed class DashboardController : ControllerBase
{
    private readonly DashboardService _service;
    public DashboardController(DashboardService service) => _service = service;

    [HttpGet("inventario")]
    public async Task<ActionResult<InventarioDashboardDto>> Inventario([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Inventario(filter, ct));

    [HttpGet("capacidad")]
    public async Task<ActionResult<List<CapacidadAlmacenDto>>> Capacidad([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Capacidad(filter, ct));

    [HttpGet("almacenaje")]
    public async Task<ActionResult<AlmacenajeDashboardDto>> Almacenaje([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Almacenaje(filter, ct));

    [HttpGet("mensual")]
    public async Task<ActionResult<MensualDashboardDto>> Mensual([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Mensual(filter, ct));

    [HttpGet("tarjas")]
    public async Task<ActionResult<TarjasDashboardDto>> Tarjas([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Tarjas(filter, ct));

    [HttpGet("financiero")]
    public async Task<ActionResult<FinancieroDashboardDto>> Financiero([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Financiero(filter, ct));

    [HttpGet("ejecutivo")]
    public async Task<ActionResult<EjecutivoDashboardDto>> Ejecutivo([FromQuery] DashboardFilter filter, CancellationToken ct)
        => Ok(await _service.Ejecutivo(filter, ct));
}
