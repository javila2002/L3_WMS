using System;
using System.Collections.Generic;

namespace L3_WMS_Models.Dashboards;

public sealed class DashboardFilter
{
    public int? CompaniaId { get; set; }
    public int? ProductoId { get; set; }
    public int? AlmacenId { get; set; }
    public DateTime? FechaCorte { get; set; }
    public int? Anio { get; set; }
    public int? Mes { get; set; }
}

public sealed class DashboardGroup
{
    public string Nombre { get; set; } = string.Empty;
    public int Bultos { get; set; }
    public double ToneladasEstimadas { get; set; }
}

public sealed class InventarioDashboardDto
{
    public DateTime FechaCorte { get; set; }
    public int BultosActuales { get; set; }
    public int ProductosConExistencia { get; set; }
    public int ClientesConExistencia { get; set; }
    public double ToneladasEstimadas { get; set; }
    public int EntradasMes { get; set; }
    public int SalidasMes { get; set; }
    public List<DashboardGroup> PorProducto { get; set; } = new();
    public List<DashboardGroup> PorCliente { get; set; } = new();
}

public sealed class CapacidadAlmacenDto
{
    public int? AlmacenId { get; set; }
    public string Almacen { get; set; } = string.Empty;
    public int CapacidadToneladas { get; set; }
    public double ToneladasEstimadas { get; set; }
    public int Ocupados { get; set; }
    public int Reservados { get; set; }
    public int Disponibles { get; set; }
    public double PorcentajePorPeso { get; set; }
    public double PorcentajePosiciones { get; set; }
}

public sealed class AlmacenajeDashboardDto
{
    public DateTime FechaCorte { get; set; }
    public int BultosAlmacenados { get; set; }
    public int Bultos0a10 { get; set; }
    public int Bultos11a20 { get; set; }
    public int Bultos21a30 { get; set; }
    public int Bultos31a40 { get; set; }
    public int BultosMas40 { get; set; }
    public double DiasPromedioPonderados { get; set; }
    public int DiasMaximos { get; set; }
}

public sealed class MensualDashboardDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int InventarioInicialBultos { get; set; }
    public int EntradasBultos { get; set; }
    public int SalidasBultos { get; set; }
    public int InventarioFinalBultos { get; set; }
}

public sealed class TarjaEstadoDto
{
    public string Estado { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}

public sealed class TarjasDashboardDto
{
    public int Total { get; set; }
    public int Pendientes { get; set; }
    public List<TarjaEstadoDto> PorEstado { get; set; } = new();
}

public sealed class FinancieroDashboardDto
{
    public bool CalculoHabilitado { get; set; } = false;
    public string Mensaje { get; set; } = "Importe no calculado: pendiente de confirmar reglas de tarifa diaria/ciclo, gracia, unidad facturable y prorrateo.";
    public int BultosConExistencia { get; set; }
    public int BultosSuperanGracia { get; set; }
    public int BultosEnGracia { get; set; }
}

public sealed class EjecutivoDashboardDto
{
    public int BultosActuales { get; set; }
    public double ToneladasEstimadas { get; set; }
    public int TarjasPendientes { get; set; }
    public int BultosMas40Dias { get; set; }
    public int EntradasMes { get; set; }
    public int SalidasMes { get; set; }
}
