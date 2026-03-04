USE [L3_WMS]
GO

INSERT INTO [dbo].[Privileges]
           ([ModuleName]
           ,[PrivilegeName]
           ,[Description])
     VALUES
           ('Inventario','Acceder','Permite acceder a la información del Inventario'),
           ('Inventario','Crear','Permite agregar artículos de Inventario'),
           ('Inventario','Actualizar','Permite actualizar a la información del Inventario'),
           ('Inventario','Borrar','Permite borrar a la información del Inventario'),
           ('Inventario','FuncionX','Permite ejecutar la funcionalidad X en el Inventario'),
           ('Producto','Acceder','Permite acceder a la información del Producto'),
           ('Producto','Crear','Permite agregar artículos de Producto'),
           ('Producto','Actualizar','Permite actualizar a la información del Producto'),
           ('Producto','Borrar','Permite borrar a la información del Producto'),
           ('Producto','FuncionX','Permite ejecutar la funcionalidad X en el Producto')

GO


