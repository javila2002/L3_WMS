# Archivo: MigrationUpdate.ps1

# Generar nombre dinámico con fecha y hora (formato yyyyMMdd_HHmmss)
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$migrationName = "Migration_$timestamp"

# Crear la migración con nombre dinámico
Add-Migration $migrationName -Project L3_WMS_API -StartupProject L3_WMS_API

# Actualizar la base de datos
Update-Database -Project L3_WMS_API -StartupProject L3_WMS_API
