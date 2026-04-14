DECLARE @i INT = 1;

WHILE @i <= 150
BEGIN
    DECLARE @tipo NVARCHAR(50);

    IF @i <= 50 SET @tipo = 'Quimico';
    ELSE IF @i <= 100 SET @tipo = 'Agroindustrial';
    ELSE SET @tipo = 'Acero';

    INSERT INTO Productos (Nombre, NombreCorto)
    VALUES (CONCAT('Producto_', @tipo, '_', @i), CONCAT(@tipo, '_', @i));

    DECLARE @ProductoId INT = SCOPE_IDENTITY();

    INSERT INTO Clasificaciones (Nombre, ProductoId) VALUES (CONCAT('Clasificacion_1_', @ProductoId), @ProductoId);
    INSERT INTO Clasificaciones (Nombre, ProductoId) VALUES (CONCAT('Clasificacion_2_', @ProductoId), @ProductoId);
    INSERT INTO Clasificaciones (Nombre, ProductoId) VALUES (CONCAT('Clasificacion_3_', @ProductoId), @ProductoId);
    INSERT INTO Clasificaciones (Nombre, ProductoId) VALUES (CONCAT('Clasificacion_4_', @ProductoId), @ProductoId);

    SET @i += 1;
END