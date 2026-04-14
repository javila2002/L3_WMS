
DECLARE @i INT = 1;

WHILE @i <= 500
BEGIN
    DECLARE @ProductoId INT = (SELECT TOP 1 Id FROM Productos ORDER BY NEWID());
    DECLARE @ClasificacionId INT = (SELECT TOP 1 Id FROM Clasificaciones WHERE ProductoId = @ProductoId ORDER BY NEWID());
    DECLARE @CompaniaId INT = (SELECT TOP 1 Id FROM Compania ORDER BY NEWID());
    DECLARE @EmbalajeId INT = (SELECT TOP 1 Id FROM Embalajes ORDER BY NEWID());
    DECLARE @EstadoId INT = (SELECT TOP 1 Id FROM ItemEstados ORDER BY NEWID());
    DECLARE @AlmacenId INT = (SELECT TOP 1 Id FROM Almacenes ORDER BY NEWID());
    DECLARE @BahiaId INT = (SELECT TOP 1 Id FROM Bahias WHERE AlmacenId = @AlmacenId ORDER BY NEWID());
    DECLARE @RackId INT = (SELECT TOP 1 Id FROM Racks WHERE BahiaId = @BahiaId ORDER BY NEWID());

    DECLARE @NombreInventario NVARCHAR(150) = CONCAT('InventarioItem_', @i);
    DECLARE @FechaIngreso DATETIME = DATEADD(day, -(ABS(CHECKSUM(NEWID())) % 30), GETDATE());
    DECLARE @FechaEgreso DATETIME = DATEADD(day, (ABS(CHECKSUM(NEWID())) % 30), @FechaIngreso);

    INSERT INTO InventarioItems (ClasificacionId, CompaniaId, Nombre, ProductoId)
    VALUES (@ClasificacionId, @CompaniaId, @NombreInventario, @ProductoId);

    DECLARE @InventoryId INT = SCOPE_IDENTITY();

    INSERT INTO Estancia (Cantidad, Comentario, EstadoId, FechaEgreso, FechaIngreso, InventoryId, Nombre, Peso)
    VALUES (
        (ABS(CHECKSUM(NEWID())) % 100) + 1,
        CONCAT('Comentario de prueba ', @i),
        @EstadoId,
        @FechaEgreso,
        @FechaIngreso,
        @InventoryId,
        CONCAT('Estancia_', @i),
        CAST((ABS(CHECKSUM(NEWID())) % 10000) / 10.0 AS DECIMAL(10,2))
    );

    INSERT INTO Identificador (Codigo, EmbalajeId, InventoryId, Nombre, Embarque, Lote)
    VALUES (
        CONCAT('COD-', @i),
        @EmbalajeId,
        @InventoryId,
        CONCAT('Identificador_', @i),
        CONCAT('EMB-', @i),
        CONCAT('LOTE-', @i)
    );

    INSERT INTO Localizacion (InventoryId, Nombre, AlmacenId, BahiaId, RackId)
    VALUES (
        @InventoryId,
        CONCAT('Localizacion_', @i),
        @AlmacenId,
        @BahiaId,
        @RackId
    );

    SET @i += 1;
END