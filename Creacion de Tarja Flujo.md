Flujo Operativo de la crreacion y procesamiento de Tarja para entrada 

Existe la funcionalidad de creacion de la tarja , atravez de #tarja.razor. ahra crearemos un flujo los los involucrados son Administrador (en todas las fases del gflujo), TARJADOR , DOCUMENTADOR , INVENTARIO_ADMINISTRADOR,
SUPERVISOR_ALMACEN 

PASO1 (INIZIALIZACION): 
-El TARJADOR Crea la Tarja  , y esta queda en estado Inicializada , Se activa el boton ENVIAR (si no existe agregalo al toolbar)
-EL TARJADOR Presiona el boton Enviar del toolbar ; se Abre una ventana OFFCANVAS (crearla) donde aparazcan los datos princpiales ( FOlio de Tarja) , Tipo de Operacio , Calsificacion y Nombr del Producro  , Peso Total , Bultos Totales 
-presiona el boton de Enviar aqui , (agrega tambien un boton ed cancelar) ; al presionar  se envia la una notificacion por correo y firebase a todos los usuarios que tengan el rol de DOCUMENTADOR y la tarja cambia a estado VALIDACION
-agrega un textBox donde agrege observaciones mandatorioas; se agrega a las observaciones de la tarja con un crlf al inicio
 el Tarjador no puede hacer nada mas en la Tarja se cierrar el offcnavas 



-DAtos que se capturan ; 
 dependiendo del tipo de clasifiaccion del prdoucto a ingresar en la Tarja 

	LA Tarja en este momento (INGRESO) se le captura:
	
	CUANDO ES PRODUCTO ES CLASIFICACION PET
	SE CAPTURA 
	No. Tarja = [auto] -> ASOCIADO al TIPO [TE-0001] - [TR-0001] - [TEX-0001] (especifica el folio con este formato depndiendo del movimiento)
	Fecha  = [auto]
	Tipo de operación = [ENTREGA | EXPO | RECEPCION]
	Transportista = 
	Operador  =
	Placas       =
	Hora Inicio     :  -> Hora en que inicia  la maniobra (cuando se crea [INICIALIZADA])
	Hora Termino :  ->  Hora en que termina la maniobra (cuando se envia [cuando se envia ])
	No. de Embarque  
	Producto [...] (PET)
	Lote [...]
	FIBC (de cada saco) [...]
	[Fx1]Cantidad bultos 
	[Fx2]Peso unitario : [Para SUPERSACO puede pone el DEfault]
	Peso total : [Fx1]*[Fx2]
	Sello : 
	Observaciones :
	
	CUANDO ES PRODUCTO ES CLASIFICACION PET
	No. Tarja = [auto] -> ASOCIADO al TIPO [TE-0001] - [TS-0001]
	Fecha  = [auto]
	Tipo de operación = [ENTREGA | EXPO | RECEPCION]
	Transportista = 
	Operador  =
	Placas       =
	Hora Inicio     :  ->  Hora en que inicia  la maniobra
	Hora Termino :  ->  Hora en que termina la maniobra
	No. de Embarque (ENTRADA)  
	Producto [...] 
	Lote [...]
	FIBC (de cada saco) (AQUI EL SISTEMA LO ASIGNA AUTOMATICAMENTE)
	[Fx1]Cantidad bultos :
	[Fx2]Peso unitario : [Para SUPERSACO puede pone el DEfault]
	Peso total : [Fx1]*[Fx2]
	Sello : 
	Observaciones :
	Estado de la mercancía :
	Orden de Compra  : 
	CONTENEDOR :




-OTROS Roles que pueden crear una TARJA: , ADMNINISTRADOR, DOCUMENTADOR, TARJADOR , INVENTARIO_ADMINISTRADOR


PASO 2 (VALIDACION):
-EL DOCUMENTADOR recibe la notificacion , abre la Taja en el sistema hace la revision de la informacion y puede agregar comentarios , o documentos 
-Presiona el boton de VALIDACION que se ecnuentra en el toolbar (crearlo por que no existe) 
-Abre una ventana OFFCANVAS (crearla) donde aparazcan los datos princpiales ( FOlio de Tarja) , Tipo de Operacio , Clasificacion y Producto  , Peso Total , Bultos Totales 
-Presiona el boton de Validar    (agrega tambien un boton de rechazar y otro de  cancelar) ; al presionar  se envia la una notificacion por correo y firebase a todos los usuarios que tengan el rol de INVENTARIO_ADMINISTRADOR y SUPERVISOR_DE_A y la tarja cambia a estado INSPECCION
 el DOCUMENTADOR no puede hacer nada mas en la Tarja se cierrar el offcnavas 
 -cuando se presiona el boton de RECHAZAR , la tarja regresa a estado Inicializacion
 -agrega un textBox donde agrege observaciones mandatorioas; se agrega a las observaciones de la tarja con un crlf al inicio
opcional en caso de VALIDACION o RECHAZO 
-OTROS Roles que pueden Validar una TARJA: , ADMNINISTRADOR, DOCUMENTADOR , INVENTARIO_ADMINISTRADOR

 
PASO 3 (INSPECCION):

EL INVENTARIO_ADMINISTRADOR HAce la INSPECCION DE LA TARJA , la revisa y puede agregar mas documentos 
-Presiona el boton de Inspeccionado que se ecnuentra en el toolbar (crearlo por que no existe) 
-Abre una ventana OFFCANVAS (crearla) donde aparazcan los datos princpiales ( FOlio de Tarja) , Tipo de Operacio , Clasificacion y Producto  , Peso Total , Bultos Totales 
-Presiona el boton de Validar    (agrega tambien un boton de rechazar y otro de  cancelar) ; al presionar Inspeccinado se envia la una notificacion por correo y firebase a todos los usuarios que tengan el rol de SUPERVISOR_ALMACEN 
 y la tarja cambia a estado de APLICADA

-cuando se presiona el boton de RECHAZAR , la tarja regresa a estado de Validacion
 -agrega un textBox donde agrege observaciones mandatorioas; se agrega a las observaciones de la tarja con un crlf al inicio
 -OTROS Roles que pueden Validar una TARJA: , ADMNINISTRADOR, SUPERVISOR_ALMACEN , INVENTARIO_ADMINISTRADOR
 

