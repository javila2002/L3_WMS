# L3_WMS

## Firebase

### Problema de LONGPATH al instalar Plugin.Firebase o demás paquetes de Firebase

Seguir estas instrucciones:
https://github.com/AdamEssenmacher/GoogleApisForiOSComponents?tab=readme-ov-file#windows--visual-studio-long-path-issue

Instalar usando dotnet en linea de comando

Usa el link que proporcionan en los detalles del nuget (link de nuget.org)

### Cosas a tomar en cuenta cuando se registra la app en el cloud de Firebase

### google-services.json

Este archivo contiene las propiedades necesarias de Firebase para que la app pueda inicializar y conectarse.
Aunque sus propiedades son públicas, no debe agregarse al git del proyecto.
Antes de iniciar el proyecto, asegurate de colocar google-services.json en

Platforms/Android

Este archivo se puede descargar desde el registro de la app en el cloud de Firebase

#### Nombre del Paquete de Android

El Nombre del Paquete de Android que se pide en el registro de Firebase debe ser el mismo que proporciona ApplicationID en el csproj

<ApplicationId>com.companyname.l3_wms</ApplicationId>

Si esta propiedad llega a cambiar, habrá un error al tratar de inicializar la app y obtener el token.
En caso de que llegue a cambiar, se debe crear un registro nuevo en el cloud, descargar google-services.json, y colocarlo en Platforms/Android
