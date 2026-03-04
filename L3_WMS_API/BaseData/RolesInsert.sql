USE [L3_WMS]
GO

INSERT INTO [dbo].[Roles]
           ([Name]
           ,[SystemRole])
     VALUES
           ('Administrator','True'),
           ('General','True'),
           ('Basic','False')
GO


