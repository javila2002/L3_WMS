using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Dashboards;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Services;

/// <summary>
/// Lecturas únicamente. Los pesos estimados suponen Estancia.Peso = peso total
/// de Estancia.Cantidad bultos, en kilogramos; ante salidas parciales se prorratea.
/// No se utilizan Identificador.Peso ni Tarja.PesoTotal como peso real.
/// </summary>
public sealed class DashboardService
{
    private readonly L3_WMSDBContext _db;
    public DashboardService(L3_WMSDBContext db) => _db = db;

    private sealed class Linea
    {
        public int Id { get; init; }
        public int? ProductoId { get; init; }
        public string Producto { get; init; } = "Sin producto";
        public int? CompaniaId { get; init; }
        public string Compania { get; init; } = "Sin cliente";
        public int? AlmacenId { get; init; }
        public int BultosIngreso { get; init; }
        public double PesoIngresoKg { get; init; }
        public DateTime? FechaIngreso { get; init; }
        public int GraciaDias { get; init; }
        public int Saldo { get; set; }
        public double Toneladas => BultosIngreso > 0 && Saldo > 0
            ? PesoIngresoKg * Saldo / BultosIngreso / 1000.0 : 0;
    }

    private static DateTime Corte(DashboardFilter f) => (f.FechaCorte ?? DateTime.Today).Date;
    private static DateTime LimiteExclusivo(DateTime dia) => dia.Date.AddDays(1);
    private static int MesSeleccionado(DashboardFilter f) => f.Mes ?? Corte(f).Month;
    private static int AnioSeleccionado(DashboardFilter f) => f.Anio ?? Corte(f).Year;

    private IQueryable<InventarioItem> ItemsFiltrados(DashboardFilter f)
    {
        var q = _db.InventarioItems.AsNoTracking().AsQueryable();
        if (f.CompaniaId.HasValue) q = q.Where(x => x.CompaniaId == f.CompaniaId.Value);
        if (f.ProductoId.HasValue) q = q.Where(x => x.ProductoId == f.ProductoId.Value);
        if (f.AlmacenId.HasValue)
            q = q.Where(x => x.Espacio != null && x.Espacio.Almacen != null && x.Espacio.Almacen.Id == f.AlmacenId.Value);
        return q;
    }

    private async Task<List<Linea>> ObtenerLineas(DashboardFilter f, DateTime corte, CancellationToken ct)
    {
        // Proyección con navegación mapeada en el DbContext, sin incluir entidades completas.
        var baseItems = await ItemsFiltrados(f).Select(x => new
        {
            Id = x.Id,
            x.ProductoId,
            Producto = x.Producto != null ? x.Producto.Nombre : "Sin producto",
            x.CompaniaId,
            Compania = x.Compania != null ? x.Compania.Nombre : "Sin cliente",
            AlmacenId = x.Espacio != null && x.Espacio.Almacen != null ? x.Espacio.Almacen.Id : null,
            BultosIngreso = x.Estancia != null ? x.Estancia.Cantidad : 0,
            PesoIngreso = x.Estancia != null ? x.Estancia.Peso : 0f,
            FechaIngreso = x.Estancia != null ? (DateTime?)x.Estancia.FechaIngreso : null,
            GraciaDias = x.Producto != null ? x.Producto.Gracia : 0
        }).ToListAsync(ct);

        var identificadores = baseItems.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToArray();
        if (identificadores.Length == 0) return new();
        var limite = LimiteExclusivo(corte);
        // Movimientos agregados por InventoryItemId y fecha, incluyendo saldo negativo si existen anomalías.
        var movimientos = await _db.InventoryItemTransactions.AsNoTracking()
            .Where(t => t.InventarioItemId.HasValue &&
                        identificadores.Contains(t.InventarioItemId.Value) &&
                        t.CreadaFecha < limite)
            .GroupBy(t => t.InventarioItemId!.Value)
            .Select(g => new
            {
                Id = g.Key,
                Saldo = g.Sum(t => t.Movimiento == Movimiento.Entrada ? t.Cantidad : -t.Cantidad)
            }).ToDictionaryAsync(x => x.Id, x => x.Saldo, ct);

        return baseItems.Where(x => x.Id.HasValue).Select(x => new Linea
        {
            Id = x.Id!.Value,
            ProductoId = x.ProductoId,
            Producto = x.Producto,
            CompaniaId = x.CompaniaId,
            Compania = x.Compania,
            AlmacenId = x.AlmacenId,
            BultosIngreso = x.BultosIngreso,
            PesoIngresoKg = x.PesoIngreso,
            FechaIngreso = x.FechaIngreso,
            GraciaDias = x.GraciaDias,
            Saldo = movimientos.GetValueOrDefault(x.Id.Value)
        }).ToList();
    }

    private async Task<(int Entradas, int Salidas)> MovimientosPeriodo(DashboardFilter f, DateTime desde, DateTime hasta, CancellationToken ct)
    {
        var ids = ItemsFiltrados(f).Where(i => i.Id.HasValue).Select(i => i.Id!.Value);
        var movs = await _db.InventoryItemTransactions.AsNoTracking()
            .Where(t => t.InventarioItemId.HasValue && ids.Contains(t.InventarioItemId.Value)
                        && t.CreadaFecha >= desde && t.CreadaFecha < hasta)
            .GroupBy(t => t.Movimiento)
            .Select(g => new { Tipo = g.Key, Total = g.Sum(x => x.Cantidad) }).ToListAsync(ct);
        return (movs.Where(x => x.Tipo == Movimiento.Entrada).Sum(x => x.Total),
                movs.Where(x => x.Tipo == Movimiento.Salida).Sum(x => x.Total));
    }

    public async Task<InventarioDashboardDto> Inventario(DashboardFilter f, CancellationToken ct = default)
    {
        var corte = Corte(f);
        var lineas = (await ObtenerLineas(f, corte, ct)).Where(x => x.Saldo > 0).ToList();
        var desde = new DateTime(corte.Year, corte.Month, 1);
        var movimientos = await MovimientosPeriodo(f, desde, LimiteExclusivo(corte), ct);
        return new InventarioDashboardDto
        {
            FechaCorte = corte,
            BultosActuales = lineas.Sum(x => x.Saldo),
            ToneladasEstimadas = lineas.Sum(x => x.Toneladas),
            ProductosConExistencia = lineas.Select(x => x.ProductoId).Distinct().Count(),
            ClientesConExistencia = lineas.Select(x => x.CompaniaId).Distinct().Count(),
            EntradasMes = movimientos.Entradas,
            SalidasMes = movimientos.Salidas,
            PorProducto = lineas.GroupBy(x => x.Producto).Select(g => new DashboardGroup
            { Nombre = g.Key, Bultos = g.Sum(x => x.Saldo), ToneladasEstimadas = g.Sum(x => x.Toneladas) })
                .OrderByDescending(x => x.Bultos).Take(20).ToList(),
            PorCliente = lineas.GroupBy(x => x.Compania).Select(g => new DashboardGroup
            { Nombre = g.Key, Bultos = g.Sum(x => x.Saldo), ToneladasEstimadas = g.Sum(x => x.Toneladas) })
                .OrderByDescending(x => x.Bultos).Take(20).ToList()
        };
    }

    public async Task<List<CapacidadAlmacenDto>> Capacidad(DashboardFilter f, CancellationToken ct = default)
    {
        var lineas = (await ObtenerLineas(f, Corte(f), ct)).Where(x => x.Saldo > 0).ToList();
        var almacenes = await _db.Almacenes.AsNoTracking()
            .Where(x => !f.AlmacenId.HasValue || x.Id == f.AlmacenId.Value)
            .Select(x => new { x.Id, x.Nombre, x.Capacidad }).ToListAsync(ct);
        var espacios = await _db.Espacios.AsNoTracking()
            .Select(x => new { AlmacenId = x.Almacen != null ? x.Almacen.Id : null, x.Estado })
            .ToListAsync(ct);
        return almacenes.Select(a =>
        {
            var e = espacios.Where(x => x.AlmacenId == a.Id).ToList();
            var peso = lineas.Where(x => x.AlmacenId == a.Id).Sum(x => x.Toneladas);
            return new CapacidadAlmacenDto
            {
                AlmacenId = a.Id, Almacen = a.Nombre, CapacidadToneladas = a.Capacidad,
                ToneladasEstimadas = peso,
                Ocupados = e.Count(x => x.Estado == EspacioEstado.Ocupado),
                Reservados = e.Count(x => x.Estado == EspacioEstado.Reservado),
                Disponibles = e.Count(x => x.Estado == EspacioEstado.Disponible),
                PorcentajePorPeso = a.Capacidad > 0 ? peso / a.Capacidad * 100 : 0,
                PorcentajePosiciones = e.Count > 0 ? e.Count(x => x.Estado == EspacioEstado.Ocupado) * 100.0 / e.Count : 0
            };
        }).ToList();
    }

    public async Task<AlmacenajeDashboardDto> Almacenaje(DashboardFilter f, CancellationToken ct = default)
    {
        var corte = Corte(f);
        var items = (await ObtenerLineas(f, corte, ct))
            .Where(x => x.Saldo > 0 && x.FechaIngreso.HasValue && x.FechaIngreso.Value.Date <= corte)
            .Select(x => new { x.Saldo, Dias = Math.Max(0, (corte - x.FechaIngreso!.Value.Date).Days) }).ToList();
        var total = items.Sum(x => x.Saldo);
        return new AlmacenajeDashboardDto
        {
            FechaCorte = corte, BultosAlmacenados = total,
            Bultos0a10 = items.Where(x => x.Dias <= 10).Sum(x => x.Saldo),
            Bultos11a20 = items.Where(x => x.Dias >= 11 && x.Dias <= 20).Sum(x => x.Saldo),
            Bultos21a30 = items.Where(x => x.Dias >= 21 && x.Dias <= 30).Sum(x => x.Saldo),
            Bultos31a40 = items.Where(x => x.Dias >= 31 && x.Dias <= 40).Sum(x => x.Saldo),
            BultosMas40 = items.Where(x => x.Dias > 40).Sum(x => x.Saldo),
            DiasMaximos = items.Count > 0 ? items.Max(x => x.Dias) : 0,
            DiasPromedioPonderados = total > 0 ? items.Sum(x => (double)x.Dias * x.Saldo) / total : 0
        };
    }

    public async Task<MensualDashboardDto> Mensual(DashboardFilter f, CancellationToken ct = default)
    {
        var anio = AnioSeleccionado(f);
        var mes = MesSeleccionado(f);
        if (anio < 1900 || anio > 9998 || mes < 1 || mes > 12)
            throw new ArgumentOutOfRangeException(nameof(f), "Año o mes fuera de rango.");
        var inicio = new DateTime(anio, mes, 1);
        var fin = inicio.AddMonths(1);
        var anterior = inicio.AddDays(-1);
        var inicial = (await ObtenerLineas(f, anterior, ct)).Sum(x => x.Saldo);
        var movs = await MovimientosPeriodo(f, inicio, fin, ct);
        return new MensualDashboardDto
        {
            Anio = anio, Mes = mes, InventarioInicialBultos = inicial,
            EntradasBultos = movs.Entradas, SalidasBultos = movs.Salidas,
            InventarioFinalBultos = inicial + movs.Entradas - movs.Salidas
        };
    }

    public async Task<TarjasDashboardDto> Tarjas(DashboardFilter f, CancellationToken ct = default)
    {
        var q = _db.Tarjas.AsNoTracking().AsQueryable();
        if (f.CompaniaId.HasValue) q = q.Where(x => x.CompaniaId == f.CompaniaId.Value);
        if (f.ProductoId.HasValue) q = q.Where(x => x.ProductoId == f.ProductoId.Value);
        // FechaCorte no se usa en Tarjas: Status es estado actual, no estado histórico.
        // No filtrar por AlmacenId: Tarja no tiene una relación de almacén confirmada.
        var estados = await q.GroupBy(x => x.Status)
            .Select(g => new { g.Key, Cantidad = g.Count() }).ToListAsync(ct);
        return new TarjasDashboardDto
        {
            Total = estados.Sum(x => x.Cantidad),
            Pendientes = estados.Where(x => x.Key == TarjaEstados.Inicializando ||
                                               x.Key == TarjaEstados.Capturada ||
                                               x.Key == TarjaEstados.Validacion ||
                                               x.Key == TarjaEstados.Inspeccion ||
                                               x.Key == TarjaEstados.Detenido ||
                                               x.Key == TarjaEstados.Revaluada)
                              .Sum(x => x.Cantidad),
            PorEstado = estados.OrderBy(x => x.Key).Select(x => new TarjaEstadoDto
            { Estado = x.Key.ToString(), Cantidad = x.Cantidad }).ToList()
        };
    }

    public async Task<FinancieroDashboardDto> Financiero(DashboardFilter f, CancellationToken ct = default)
    {
        var corte = Corte(f);
        var lineas = (await ObtenerLineas(f, corte, ct))
            .Where(x => x.Saldo > 0 && x.FechaIngreso.HasValue).ToList();
        return new FinancieroDashboardDto
        {
            BultosConExistencia = lineas.Sum(x => x.Saldo),
            BultosSuperanGracia = lineas.Where(x => (corte - x.FechaIngreso!.Value.Date).Days > x.GraciaDias).Sum(x => x.Saldo),
            BultosEnGracia = lineas.Where(x => (corte - x.FechaIngreso!.Value.Date).Days <= x.GraciaDias).Sum(x => x.Saldo)
        };
    }

    public async Task<EjecutivoDashboardDto> Ejecutivo(DashboardFilter f, CancellationToken ct = default)
    {
        var inv = await Inventario(f, ct);
        var tarjas = await Tarjas(f, ct);
        var almacenaje = await Almacenaje(f, ct);
        return new EjecutivoDashboardDto
        {
            BultosActuales = inv.BultosActuales, ToneladasEstimadas = inv.ToneladasEstimadas,
            TarjasPendientes = tarjas.Pendientes, BultosMas40Dias = almacenaje.BultosMas40,
            EntradasMes = inv.EntradasMes, SalidasMes = inv.SalidasMes
        };
    }
}
