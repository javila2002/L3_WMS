using System.Globalization;
using System.Net.Http.Json;
using L3_WMS_Models.Dashboards;

namespace L3_WMS.Shared.Services;

public sealed class DashboardApiClient
{
    private readonly HttpClient _http;
    public DashboardApiClient(HttpClient http) => _http = http;

    private static string Query(DashboardFilter f)
    {
        var pairs = new List<string>();
        if (f.CompaniaId.HasValue) pairs.Add($"CompaniaId={f.CompaniaId.Value}");
        if (f.ProductoId.HasValue) pairs.Add($"ProductoId={f.ProductoId.Value}");
        if (f.AlmacenId.HasValue) pairs.Add($"AlmacenId={f.AlmacenId.Value}");
        if (f.FechaCorte.HasValue) pairs.Add($"FechaCorte={Uri.EscapeDataString(f.FechaCorte.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))}");
        if (f.Anio.HasValue) pairs.Add($"Anio={f.Anio.Value}");
        if (f.Mes.HasValue) pairs.Add($"Mes={f.Mes.Value}");
        return pairs.Count == 0 ? "" : "?" + string.Join("&", pairs);
    }

    private async Task<T> Get<T>(string ruta, DashboardFilter f, CancellationToken ct) where T : class
        => await _http.GetFromJsonAsync<T>("api/dashboards/" + ruta + Query(f), ct)
            ?? throw new InvalidOperationException("La API devolvió una respuesta vacía.");

    public Task<InventarioDashboardDto> Inventario(DashboardFilter f, CancellationToken ct = default) => Get<InventarioDashboardDto>("inventario", f, ct);
    public Task<List<CapacidadAlmacenDto>> Capacidad(DashboardFilter f, CancellationToken ct = default) => Get<List<CapacidadAlmacenDto>>("capacidad", f, ct);
    public Task<AlmacenajeDashboardDto> Almacenaje(DashboardFilter f, CancellationToken ct = default) => Get<AlmacenajeDashboardDto>("almacenaje", f, ct);
    public Task<MensualDashboardDto> Mensual(DashboardFilter f, CancellationToken ct = default) => Get<MensualDashboardDto>("mensual", f, ct);
    public Task<TarjasDashboardDto> Tarjas(DashboardFilter f, CancellationToken ct = default) => Get<TarjasDashboardDto>("tarjas", f, ct);
    public Task<FinancieroDashboardDto> Financiero(DashboardFilter f, CancellationToken ct = default) => Get<FinancieroDashboardDto>("financiero", f, ct);
    public Task<EjecutivoDashboardDto> Ejecutivo(DashboardFilter f, CancellationToken ct = default) => Get<EjecutivoDashboardDto>("ejecutivo", f, ct);
}
