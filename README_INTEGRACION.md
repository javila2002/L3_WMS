# L3_WMS | Dashboards .NET 9 / EF Core / Blazor

## Entrega

Archivos fuente de **seis dashboards**: Ejecutivo, Inventario (+ capacidad), Tarjas, Almacenaje, Mensual y Financiero (el cálculo monetario queda expresamente NO habilitado).

Estructura de directorios para copiar dentro de la solución existente. **No es una solución autónoma**, pues depende de tus proyectos `L3_WMS_Models`, `L3_WMS_API`, `L3_WMS.Shared`, sus entidades, paquetes y configuración.

## Integración

1. Haz backup/branch y copia cada archivo bajo su proyecto homónimo, conservando carpetas y namespaces.
2. En `Estancia.cs` original, cambia `Peso` de `decimal` a `float` y actualiza `Range`, según `AJUSTE_ESTANCIA.txt`. No se incluye migración EF porque carecemos de los metadatos reales del proyecto.
3. En `Program.cs` de `L3_WMS_API` registra el servicio:

   ```csharp
   builder.Services.AddScoped<L3_WMS_API.Services.DashboardService>();
   ```

4. Confirma que tu API tenga controladores mapeados (`AddControllers()` / `MapControllers()`) y autenticación; el controlador está protegido con `[Authorize]`. Debes integrar las **reglas reales de autorización por cliente/almacén**, no aceptar sin verificar cualquier ID enviado por el navegador.
5. En el host Blazor y, de ser aplicable, el host MAUI registra el cliente HTTP (con la `BaseAddress` de tu API y su autenticación real):

   ```csharp
   builder.Services.AddHttpClient<L3_WMS.Shared.Services.DashboardApiClient>(client =>
   {
       client.BaseAddress = new Uri("https://TU-API-REAL/");
   });
   ```

   Si tu aplicación ya registra `HttpClient` con su handler de token, **reutiliza ese mecanismo** en vez de crear un cliente ajeno a la autenticación.
6. Importa la página `DashboardView.razor` y su CSS scoped y añade los vínculos `/dashboards/ejecutivo`, `/dashboards/inventario`, `/dashboards/tarjas`, `/dashboards/almacenaje`, `/dashboards/mensual`, `/dashboards/financiero` al menú.
7. Ejecuta `Sql/Diagnostico_Dashboards.sql`, comprueba consultas en desarrollo y **compila con tus proyectos originales**.

## Endpoints

- GET `/api/dashboards/ejecutivo`
- GET `/api/dashboards/inventario`
- GET `/api/dashboards/capacidad`
- GET `/api/dashboards/tarjas`
- GET `/api/dashboards/almacenaje`
- GET `/api/dashboards/mensual`
- GET `/api/dashboards/financiero`

Query strings opcionales: `CompaniaId`, `ProductoId`, `AlmacenId`, `FechaCorte` (`yyyy-MM-dd`), `Anio`, `Mes`. **Tarjas ignora AlmacenId y FechaCorte**. El dashboard Mensual toma Anio/Mes; otros usan FechaCorte.

## Reglas implementadas

- `InventarioItem` es la entidad principal del inventario.
- `InventoryItemTransaction.Cantidad` = bultos; `Movimiento.Entrada` suma y `Movimiento.Salida` resta. El saldo por corte se deriva del movimiento histórico, no de campos precalculados.
- `Identificador.Peso` = capacidad nominal del embalaje, **no** se usa para toneladas reales.
- `Estancia.Peso` = peso real al ingreso, en C# `float`. **Supuesto POR CONFIRMAR**: expresa kg del **total** `Estancia.Cantidad` bultos. Toneladas estimadas = `Peso * (bultos de saldo / Estancia.Cantidad) / 1000`. Si el campo representa peso por bulto o usa otra unidad, necesitas cambiar esa fórmula antes de reportar toneladas.
- `Estancia.FechaEgreso == DateTime.MinValue` = sin egreso. No se cambia a nullable. Para antigüedad se usa `FechaIngreso` de ítems con saldo positivo, con corte seleccionado; el valor computado `Tiempo` no se usa.
- `Almacen.Capacidad` = toneladas. Solo se cuentan `Espacios` realmente persistidos, no `TotalEspacios` (propiedad `[NotMapped]`).
- Tarjas se agrupan por `Status` actual; la definición de "pendientes" se puede ajustar según flujo del negocio.
- Mensual: saldo inicial anterior al primer día, entradas/salidas del período y saldo final.
- Financiero: solamente conteos con/sin gracia. Importes **NO** calculados para no inventar reglas de tarifas.

## Límites a revisar antes de producción

1. La atribución por cliente, producto y ubicación en cortes históricos parte de la información **actual** de `InventarioItem`. Sin un historial de cambios de ubicaciones/propietario, esta atribución no necesariamente refleja el pasado.
2. El saldo puede ser negativo debido a datos inconsistentes. Inventario/capacidad muestra solo ítems con saldo > 0; Mensual utiliza saldos netos completos. Comparar y reconciliar saldos.
3. Un inventario sin transacciones aparece con **cero** bultos, aunque `Estancia.Cantidad` sea positiva. Verificar si existen saldos iniciales fuera del historial de `InventoryItemTransactions`.
4. El almacén se identifica desde `InventarioItem.Espacio.Almacen`; si una ubicación no se asignó o está compartida, investigar.
5. El cálculo de permanencia ignora `FechaEgreso` porque se basa en saldo; corroborar si una salida parcial registra un egreso en Estancia. `FechaEgreso` se conserva intacta.
6. En volúmenes grandes, el backend obtiene IDs y ejecuta `Contains` para sumar transacciones. Revisar índices (`InventarioItemId, CreadaFecha`) y optimizar al procesar millones de registros.
7. No se ha compilado ni probado con la solución real porque no se proporcionaron `.csproj`, `Program.cs`, ni acceso a SQL Server, JWT/autenticación y datos. Los archivos son **código de integración**, no evidencia de una validación en producción.
8. Filtros mediante IDs para no inventar endpoints de catálogos, podrían sustituirse por combos existentes de tus clientes/productos/almacenes.

## Validaciones manuales sugeridas

- Inventario sin movimientos, entradas iguales a salidas, salidas parciales y saldo negativo.
- Fechas de corte de fin de mes y transacciones cercanas a medianoche.
- Almacén sin espacios, capacidad cero, posición reservada y artículo sin ubicación.
- Compañía/producto distintos y cambio histórico de ubicación.
- Acceso con usuario sin permisos (debe rechazarse).

