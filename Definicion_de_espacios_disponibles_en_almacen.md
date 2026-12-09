COnfiguracion de Almanenaje la Sistema WMS de Logistica 3
Los ALmacenes deben tener una propiedad que defina la cantidad de espacios que tiene doponibles para almacenar 
- Agregaremos una propuedad tipo Int que el usuario pueda ingresar que se llame cantidad de Bahias 
- Agregaremos una propideda tipo Int que el usuario pueda ingrsar que se llame  , cantidad e Rack por bahia 
- Agrearemos una propiedad readnOnly en ambos modos (view y edicion) que nos diga el total de espacion que es el resultado de Bahias por Racks (ei el usuario no ingreso Racks entonces el totoal es = a la cantidad de Bahias)
- Con este total una vez guardado en Base datos crearas registros del modelo Espacio , si los espacion ya existen , en el caso que vengamos de una edicion , solo elimina los que desten disponible 