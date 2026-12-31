Contenido de Tarja de Salida ( #Tarjas_delivery.razor ) 

En el contendio de la tarja de salida , se selecciona un #InventarioItem que va salir del almancen por lo tanto nececitamos definir entidades que definan estos items 

-Los Bultos del Almacen que van a salir se definiran en una estructura muy similar a la de entrada 
-Tarja
  Embarques 
    - Lotes 
	   - InventarioItemDelivery
	   
	   
   Definamos el modelo InventarioItemDelivery 
    -Id
	-Nombre
	-InvetarioItemId int
    -Catidad_Salida 
	
- En la imagen cuando toma el diseño y tuliza el #file:'C:\Users\josue\source\repos\L3_WMS\L3_WMS.Shared\Components\AdvWrksListHierarchy.razor'  para seleccionar un Embaruqe 
  Abre un OfCanvas donde tengamos los Embarques y otro Dropdown donde tngamos los Lotes , 
  
  
   
  
	   