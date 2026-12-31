# Especificación funcional: Gestión de tarjetas de salida de mercancía

> **Propósito:** Documento de contexto e instrucciones para GitHub Copilot Chat / Agent.  
> **Origen:** Flujo proporcionado por el usuario.  
> **Nota:** Las propuestas de arquitectura se distinguen de las reglas extraídas del diagrama.

## Instrucción para GitHub Copilot

Actúa como arquitecto de software senior especializado en C#, .NET, Entity Framework Core, SQL Server y aplicaciones empresariales. Analiza primero la solución existente y propón implementar el flujo descrito sin duplicar componentes ni inventar reglas de negocio. Respeta las convenciones, servicios, repositorios y componentes ya existentes.

## 1. Objetivo

Controlar el proceso completo desde la creación de una tarjeta de salida de mercancía hasta su liberación y actualización de inventarios:

1. Crear tarjetas de salida.
2. Asociar documentos.
3. Validar documentación obligatoria.
4. Detener mercancías con documentación incompleta.
5. Registrar observaciones y notificar participantes.
6. Gestionar recepción de documentación faltante e inspección.
7. Revalidar documentos y liberar mercancía.
8. Aplicar salidas de inventario.
9. Mantener historial y trazabilidad.

## 2. Roles y responsabilidades

### Tarjador
- Crea tarjetas de salida y registra información de la mercancía.
- Verifica la mercancía de tarjetas documentales verificadas.
- Libera la tarjeta y notifica al administrador.

### Documentador
- Carga documentos y revisa requisitos.
- Registra documentación faltante y observaciones.
- Marca como `DETENIDO` o `VERIFICADA` según la revisión.
- Revisa nuevamente la documentación posterior a la inspección.

### Administrador
- Recibe la notificación de mercancía detenida.
- Solicita al cliente la documentación faltante.
- Recibe documentación, inspecciona y notifica al documentador.
- Aplica las salidas de inventario de tarjetas liberadas.

### Cliente
- Recibe solicitud de documentación faltante.
- Consigue y entrega al administrador los documentos requeridos.

## 3. Datos de la tarjeta

Proponer entidades y DTOs para registrar al menos:

- Identificador y número de tarjeta.
- Fecha y usuario de creación.
- Cliente y referencia de mercancía.
- Clasificación y tipo de producto.
- Número de embarque, lote y fecha de embarque o salida, cuando corresponda.
- Ítems de inventario asociados a la llave.
- Estado y observaciones.
- Documentos asociados.

**Regla del diagrama:** En caso de clasificación de producto `PET`, registrar número de embarque, lote e inventarios/ítems asociados a la llave. Confirmar con el negocio la obligatoriedad exacta y definición de la llave.

**Estado inicial:** `INICIALIZADA`.

## 4. Flujo de negocio

### Paso 1. Creación
**Responsable:** Tarjador.

1. Registra la tarjeta de salida y los datos de mercancía.
2. Guarda una tarjeta nueva en estado `INICIALIZADA`.
3. La tarjeta queda disponible para el documentador.

### Paso 2. Carga documental
**Responsable:** Documentador.

1. Adjunta los documentos requeridos.
2. Registra tipo, nombre, ubicación, usuario, fecha, estado de validación y observaciones de cada documento.
3. Inicia la revisión y cambia la tarjeta a `VALIDACION`.

### Paso 3. Validación documental
**Responsable:** Documentador.

- **Documentación completa:** cambiar a `VERIFICADA`.
- **Documentación incompleta:** cambiar a `DETENIDO`, registrar los documentos faltantes y el motivo; notificar al administrador.

### Paso 4. Gestión de mercancía detenida
**Responsables:** Administrador y cliente.

1. El administrador recibe el aviso de detención.
2. Solicita al cliente los documentos faltantes.
3. Se notifica al cliente que su mercancía está detenida por falta de documentación.
4. El cliente consigue y entrega los documentos.
5. La tarjeta permanece en `DETENIDO` durante la gestión documental pendiente.

### Paso 5. Inspección
**Responsable:** Administrador.

1. Registra la recepción documental.
2. Inspecciona la mercancía o documentación según el procedimiento operativo.
3. Cambia la tarjeta a `INSPECCIONADA`.
4. Notifica al documentador para nueva verificación.

**Importante:** `INSPECCIONADA` no equivale a autorización de salida.

### Paso 6. Revalidación
**Responsable:** Documentador.

1. Atiende la notificación.
2. Revisa nuevamente la documentación.
3. Si está completa, cambia a `VERIFICADA`.
4. Si aún es insuficiente, devuelve a `DETENIDO`, agrega observaciones y repite el circuito de solicitud de documentos.

### Paso 7. Liberación
**Responsable:** Tarjador.

1. Consulta una tarjeta `VERIFICADA`.
2. Comprueba información de mercancía y ausencia de bloqueos documentales.
3. Cambia la tarjeta a `LIBERADA`.
4. Registra usuario y fecha.
5. Notifica al administrador.

**Regla:** Solo se puede realizar la transición desde `VERIFICADA`.

### Paso 8. Aplicación de inventario
**Responsable:** Administrador.

1. Recibe la notificación de liberación.
2. Verifica que la tarjeta esté `LIBERADA`.
3. Identifica movimientos e inventarios asociados.
4. Aplica la salida de inventario y registra el resultado.
5. Evita aplicar dos veces la misma salida.
6. Ante errores, preserva la consistencia de inventarios mediante una transacción o estrategia adecuada al sistema existente.

## 5. Catálogo de estados

| Código | Significado |
| --- | --- |
| `INICIALIZADA` | Tarjeta creada. |
| `VALIDACION` | Documentos en revisión. |
| `DETENIDO` | Salida bloqueada por documentación o revisión pendiente. |
| `INSPECCIONADA` | Administrador completó la inspección; requiere revalidación. |
| `VERIFICADA` | Documentador verificó los requisitos documentales. |
| `LIBERADA` | Tarjador autorizó la salida. |

## 6. Matriz de transiciones

| Origen | Destino | Responsable | Condición |
| --- | --- | --- | --- |
| `INICIALIZADA` | `VALIDACION` | Documentador | Inicia revisión documental. |
| `VALIDACION` | `DETENIDO` | Documentador | Documentación insuficiente; observación obligatoria. |
| `VALIDACION` | `VERIFICADA` | Documentador | Documentación completa. |
| `DETENIDO` | `INSPECCIONADA` | Administrador | Recibe documentación e inspecciona. |
| `INSPECCIONADA` | `DETENIDO` | Documentador | Persisten faltantes. |
| `INSPECCIONADA` | `VERIFICADA` | Documentador | Documentación completa. |
| `VERIFICADA` | `LIBERADA` | Tarjador | Cumple validaciones de salida. |

No permitir cambios arbitrarios de estado. Validar rol, estado actual, estado destino, requisitos y observaciones antes de actualizar.

## 7. Reglas de negocio

- **RN001:** No liberar una tarjeta sin documentos completos y verificados.
- **RN002:** Toda detención requiere una observación.
- **RN003:** Solo el documentador verifica los documentos.
- **RN004:** Solo el tarjador libera tarjetas.
- **RN005:** Solo el administrador aplica inventarios.
- **RN006:** Auditar cada cambio de estado.
- **RN007:** Impedir la duplicación de una salida de inventario.
- **RN008:** No liberar tarjetas `DETENIDO`.
- **RN009:** Toda tarjeta `INSPECCIONADA` debe ser revisada por el documentador antes de liberar.
- **RN010:** Liberar la tarjeta y aplicar el inventario son operaciones distintas.

## 8. Notificaciones

| Evento propuesto | Destinatario | Información |
| --- | --- | --- |
| `TARJETA_DETENIDA` | Administrador | Tarjeta, documentos faltantes, motivo, observación. |
| `DOCUMENTACION_SOLICITADA` | Cliente | Tarjeta, documentos requeridos y observaciones. |
| `TARJETA_INSPECCIONADA` | Documentador | Tarjeta y solicitud de nueva revisión. |
| `TARJETA_VERIFICADA` | Tarjador | Tarjeta lista para validación de liberación. |
| `TARJETA_LIBERADA` | Administrador | Tarjeta y aviso de aplicación de inventario. |

Persistir notificaciones y registrar estado de entrega o lectura cuando la solución lo permita.

## 9. Historial y auditoría

Cada cambio de estado debe registrar:

- ID del movimiento y tarjeta.
- Estado anterior y nuevo.
- Usuario responsable.
- Fecha y hora.
- Observaciones y acción realizada.

El historial debe ser consultable y no debe eliminarse por operaciones normales del usuario.

## 10. Propuestas técnicas adicionales (no explícitas en la imagen)

### Estado independiente de aplicación de inventario

Mantener la tarjeta `LIBERADA` aunque falle la actualización de inventario. Gestionar esa operación por separado con estados propuestos:

- `PENDIENTE`
- `APLICADO`
- `ERROR`

Aplicar idempotencia y registrar los intentos, evitando duplicaciones.

### Arquitectura

Si la solución existente utiliza ASP.NET Core Web API, Entity Framework Core, SQL Server y Blazor, respetar sus convenciones y separar, según corresponda:

- Entidades y DTOs.
- Servicios y repositorios.
- Validaciones y autorizaciones.
- Controladores/endpoints.
- Componentes de interfaz.
- Notificaciones.
- Auditoría.

Utilizar manejo de excepciones y transacciones en operaciones que afecten datos relacionados.

## 11. Solicitud de implementación a GitHub Copilot

1. **Analiza primero el repositorio actual** e identifica entidades, servicios, patrones y componentes reutilizables.
2. Resume las diferencias entre la solución actual y las reglas del flujo.
3. Propón el modelo de datos y relaciones, sin suponer nombres de tablas existentes.
4. Diseña el catálogo de estados y la matriz de transiciones.
5. Propón servicios de negocio y controles por rol.
6. Define endpoints, DTOs y validaciones.
7. Diseña la auditoría y las notificaciones.
8. Integra el proceso de inventarios con protección contra ejecuciones duplicadas.
9. Propón las pantallas o componentes Blazor necesarios, si aplica.
10. Diseña pruebas unitarias y de integración para transiciones, permisos, revalidación y aplicación de inventario.
11. Explica los cambios antes de modificar archivos existentes.
12. Señala los requisitos pendientes de confirmar y **no inventes reglas de negocio**.

## 12. Temas funcionales por confirmar

- Definición exacta de los documentos obligatorios por tipo de mercancía.
- Definición de llave y campos específicos para clasificación `PET`.
- Criterios de inspección administrativa.
- Si una tarjeta verificada puede regresar voluntariamente a revisión.
- Métodos de notificación que utiliza el proyecto.
- Sistema que mantiene el inventario maestro y cómo se aplican movimientos.
- Manejo de cancelaciones y correcciones posteriores a la liberación, no representadas en el diagrama.
