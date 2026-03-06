# L3_WMS

TODO: Agregar una descripción ligera del proyecto

# Requerimientos

- Visual Studio 2022 Ver **17.14 o 17.13**
- Un servidor de SQL. Se recomienda lo siguiente:
    - SQL Express: Es el servidor de SQL de Microsoft.
    - SQL Server Management Studio: Permite administrar las bases de datos creadas en el servidor de SQL Express.

## Paquetes Instalados en Visual Studio Installer
Instalar estos paquetes antes de abrir el proyecto, ya que estos paquetes no se descargan con Nuget Package Manager:

- Desarrollo de ASP.NET y Web
    - Para ASP.NET Core, HTML/Javascript y Entity Framework
- Desarrollo de Interfaz de Usuario de Aplicaciones Multiplataforma
    - Para .NET MAUI y Android SDK

# Instalación por primera vez
El proyecto utiliza el paradigma de Code-First de Entity Framework (**EF**). Esto quiere decir que la base de datos usada se crea y actualiza por medio de código autogenerado por EF, utilizando las clases definidas en el proyecto para crear el esquema de Base de Datos.

Sigue estos pasos para inicializar la base de datos y poder ejecutar el proyecto.

1. Obten la cadena de conexión de la base de datos.
    
    1. Abre SQL Server Management Studio.

    1. Conecta al servidor de base de datos definido por la instalación de SQL Express.

    1. Crea una base de datos nueva con el nombre: "**L3_WMS**"

    1. En la ventana de Explorador de Objetos inicia una conexión a un motor de base de datos.

    1. En la ventana abierta de Conexión configura las opciones adecuadas para la conexión a tu 
    servidor de SQL Express y la nueva base de datos creada. Recomendaciones: Usar Windows Authentication para el desarrollo.

    1. Una vez configurada correctamente la conexión al servidor de SQL, en la misma ventana de Conexión, haz click sobre la opción "Cadena de Conexión". Copia toda la cadena presentada. Revisar que contenga las propiedades mínimas necesarias:
        
        >Data Source=**nombre de servidor de sql**;  
        Initial Catalog=L3_WMS;  
        Integrated Security=True; //solo en caso de usar Integrated Security, de otra forma es User ID y Password

1. Modifica la cadena de conexión para que pueda ponerse en el archivo de configuración.

    Es recomendable hacer las siguientes modificaciones en un editor de texto como "Notepad":
    
    1. Todos los simbolos de doble comilla ( " ) deben ser precedidos por una diagonal invertida ( \\ ), esto es: \\"

    1. Las diagonales invetidas deben precederse por otra diagonal invertida. Esto es: \\\\

1. Actualiza la cadena de conexión del proyecto L3_WMS_API

    1. Abre el archivo: "L3_WMS_API/appsettings.json"
    1. Sustituye el valor de la variable **DMSVisitorsMngmt** con la cadena de conexión nueva.

1. Compila toda la solución. Es necesario que la compilación termine sin errores.

1. Ejecutar los comandos crear la base de datos.

    1. En Visual Studio, abrir menú: Herramientas -> Administrador de Paquetes de NuGet -> Consola de Administrador de Paquetes.
    
    1. En la ventana de consola, ejecutar los siguientes comandos uno por uno:
        
        > Add-Migration 'InitialBase'  
        Add-Migration 'Update'  
        Update-Database

Con esto, las tablas necesarias son creadas en la base de datos.