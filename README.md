# FinanTech Solutions — API REST

## Descripción del proyecto

FinanTech Solutions es un sistema de gestión financiera
orientado a la administración de usuarios, préstamos,
cuotas, pagos y notificaciones en tiempo real.

El backend está desarrollado con ASP.NET Core Web API,
utilizando una arquitectura por capas, autenticación JWT
y SQL Server como sistema de base de datos.

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- JWT (JSON Web Token)
- BCrypt
- SignalR
- Swagger / OpenAPI
- Git y GitHub

## Funcionalidades principales

### Autenticación y seguridad

- Registro de clientes.
- Inicio de sesión.
- Autenticación mediante JWT.
- Autorización basada en roles.
- Recuperación de contraseña mediante códigos.
- Hash de contraseñas con BCrypt.
- Invalidación de tokens anteriores.
- Protección contra solicitudes excesivas.
- Manejo global de excepciones.

### Módulo administrador

- Gestión de usuarios.
- Activación y desactivación de cuentas.
- Administración de tipos de préstamos.
- Evaluación de solicitudes de préstamos.
- Aprobación y rechazo de solicitudes.
- Generación automática de cronogramas.
- Registro y consulta de pagos.
- Dashboard con indicadores financieros.

### Módulo cliente

- Consulta del perfil.
- Solicitud de préstamos.
- Consulta del estado de solicitudes.
- Visualización del cronograma de pagos.
- Consulta de cuotas pendientes y vencidas.
- Historial de pagos.
- Consulta de comprobantes internos.
- Dashboard personalizado.

### Notificaciones en tiempo real

- Notificaciones mediante SignalR.
- Aprobación y rechazo de préstamos.
- Confirmación de pagos.
- Recordatorios de cuotas próximas a vencer.
- Alertas de cuotas vencidas.
- Notificaciones de préstamos finalizados.
- Contador de notificaciones no leídas.

## Arquitectura del proyecto

```text
FinanTech.Api/
├── Controllers/
├── Data/
├── DTOs/
├── Helpers/
├── Hubs/
├── Interfaces/
├── Middlewares/
├── Migrations/
├── Models/
├── Repositories/
├── Services/
├── Properties/
├── appsettings.json
├── FinanTech.Api.csproj
├── Program.cs
└── README.md
```

## Base de datos

El sistema utiliza SQL Server y Entity Framework Core
para administrar las siguientes entidades:

- Roles
- Usuarios
- TiposPrestamo
- Prestamos
- Cuotas
- Pagos
- Notificaciones
- RecuperacionesPassword
- RecordatoriosCuota

## Endpoints principales

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | /api/Auth/registro | Registrar cliente |
| POST | /api/Auth/login | Iniciar sesión |
| GET | /api/Auth/perfil | Consultar perfil |
| GET | /api/Usuarios | Listar usuarios |
| GET | /api/TiposPrestamo/activos | Tipos disponibles |
| POST | /api/Prestamos | Solicitar préstamo |
| GET | /api/Prestamos/mis-prestamos | Mis préstamos |
| PATCH | /api/Prestamos/{id}/aprobar | Aprobar préstamo |
| PATCH | /api/Prestamos/{id}/rechazar | Rechazar préstamo |
| GET | /api/Cuotas/mis-cuotas | Consultar cuotas |
| POST | /api/Pagos | Registrar pago |
| GET | /api/Pagos/mis-pagos | Historial de pagos |
| GET | /api/Dashboard/resumen | Dashboard administrador |
| GET | /api/DashboardCliente/resumen | Dashboard cliente |
| GET | /api/Notificaciones | Consultar notificaciones |

## Instalación y ejecución

### Requisitos

- SDK de .NET 10.
- SQL Server Express.
- SQL Server Management Studio.
- Visual Studio Code o Visual Studio.
- Git.

### Restaurar dependencias

```bash
dotnet restore
```

### Configurar la base de datos

Modificar la cadena de conexión en appsettings.json
según la instancia local de SQL Server.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=FinanTechDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Configurar la clave JWT

Utilizar .NET User Secrets para almacenar una clave
JWT segura, sin publicarla en el repositorio.

```powershell
dotnet user-secrets init

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()

$key = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" $key
```

### Configurar el administrador inicial

Configurar una contraseña segura mediante User Secrets.

```powershell
dotnet user-secrets set "Admin:Password" "TU_CONTRASEÑA_SEGURA"
```

El administrador inicial se crea automáticamente
al ejecutar la API en el entorno de desarrollo.

Correo: admin@finantech.com

La contraseña será la configurada mediante User Secrets.


### Aplicar las migraciones

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

Si dotnet-ef no está disponible, instalar una versión
compatible con Entity Framework Core 10.

```bash
dotnet ef database update
```

### Ejecutar la API

```bash
dotnet run
```

### Documentación Swagger

http://localhost:5031/swagger

El puerto puede variar según la configuración local.

## Comunicación en tiempo real

Endpoint SignalR:

```text
/hubs/notificaciones
```

Eventos disponibles:

- NuevaNotificacion
- ActualizarContador

## Integración con el frontend

La API está diseñada para integrarse con una aplicación
frontend desarrollada utilizando:

- React
- TypeScript
- Vite
- Tailwind CSS
- shadcn/ui

## Alcance y limitaciones

Este sistema ha sido desarrollado con fines académicos.

- Los pagos son registrados de manera simulada.
- No existe integración con pasarelas de pago reales.
- La recuperación de contraseña utiliza códigos de
  prueba registrados en la terminal de desarrollo.
- Los comprobantes son documentos internos del sistema.
- Los límites de solicitudes se almacenan en memoria.
- No está preparado para operaciones financieras reales.

## Estado del proyecto

Backend desarrollado para su integración con el frontend.

## Autor

Estudiante de Desarrollo de Software — SENATI.

Proyecto académico 2026.