INSERT INTO Vehiculos --(Nombre, Placas, InfoContenerizada, InfoCajaSeca, TranportistaId)
--VALUES
SELECT 'Camión mediano', 'DEF456', 0, 1, 8
union
SELECT 'Camión pesado', 'GHI789', 0, 1, 12
union
SELECT 'Tráiler', 'JKL321', 0, 1, 15
union
SELECT 'Semirremolque', 'MNO654', 0, 1, 20
union
SELECT 'Camión cisterna', 'PQR987', 0, 0, 7
union
SELECT 'Camión plataforma', 'STU135', 0, 0, 11
union
SELECT 'Camión refrigerado', 'VWX246', 0, 1, 18
union
SELECT 'Camión tolva', 'YZA357', 0, 0, 3
union
SELECT 'Camión portacontenedores', 'BCD468', 1, 0, 22
union
SELECT 'Camión de volteo', 'EFG579', 0, 0, 9
union
SELECT 'Camión jaula', 'HIJ680', 0, 1, 14


select * from Transportistas