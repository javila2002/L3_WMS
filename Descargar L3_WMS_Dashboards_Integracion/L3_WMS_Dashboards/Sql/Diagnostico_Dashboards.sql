-- SQL Server: ejecutar en base de datos de desarrollo ANTES de integrar.
-- No modifica datos ni esquema.
-- Los nombres de tablas pueden variar por convenciones/migraciones EF Core.
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('Estancias','InventarioItems','InventoryItemTransactions','Espacios','Almacenes')
  AND COLUMN_NAME IN ('Peso','FechaEgreso','FechaIngreso','Cantidad','InventarioItemId','InventoryId','AlmacenId')
ORDER BY TABLE_NAME,COLUMN_NAME;

-- IMPORTANTE: comprobar que Estancia.FechaEgreso sea datetime2 si guarda '0001-01-01'.
-- IMPORTANTE: comprobar el esquema del saldo (cada entrada/salida debe ser de bultos).
-- REVISAR: Validez de fecha y cantidades negativas. No hay operaciones de escritura.
