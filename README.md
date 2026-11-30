# FinanTech Solutions — REST API

## Descripción

FinanTech Solutions es un sistema de gestión financiera desarrollado para administrar solicitudes de préstamos, clientes, cuotas, pagos y notificaciones en tiempo real.

El backend proporciona una API REST que permite la comunicación con una aplicación frontend desarrollada con React, TypeScript y shadcn/ui.

## Tecnologías utilizadas

- ASP.NET Core Web API — .NET 10
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt
- SignalR
- Swagger / OpenAPI
- LINQ
- Git y GitHub

## Funcionalidades principales

### Administrador

- Dashboard con indicadores financieros.
- Gestión de usuarios.
- Administración de tipos de préstamos.
- Aprobación y rechazo de solicitudes.
- Generación de cronogramas de cuotas.
- Registro y consulta de pagos.
- Consulta de ingresos mensuales.
- Gestión de notificaciones.

### Cliente

- Registro e inicio de sesión.
- Recuperación de contraseña.
- Dashboard financiero personal.
- Solicitud de préstamos.
- Consulta de préstamos y cuotas.
- Historial de pagos.
- Consulta de comprobantes.
- Notificaciones en tiempo real.
- Consulta del perfil personal.

## Arquitectura del proyecto

| Carpeta | Responsabilidad |
|---|---|
| Controllers | Endpoints de la API REST |
| Models | Entidades del sistema |
| DTOs | Transferencia de datos |
| Data | Contexto y configuración de base de datos |
| Services | Lógica de negocio |
| Repositories | Acceso a datos |
| Interfaces | Contratos de servicios |
| Helpers | Funciones auxiliares |
| Hubs | Comunicación en tiempo real |
| Middlewares | Procesamiento de solicitudes |
| Migrations | Migraciones de base de datos |

## Seguridad

- Autenticación mediante tokens JWT.
- Contraseñas protegidas mediante BCrypt.
- Autorización basada en roles.
- Validación de usuarios activos.
- Invalidación de tokens ante cambios de contraseña.
- Limitación de solicitudes de autenticación.
- Protección de configuraciones sensibles mediante User Secrets.

## Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/christianponzon/FinanTech-API.git
cd FinanTech-API
```

### 2. Requisitos

- .NET SDK 10.
- SQL Server Express.
- SQL Server Management Studio (opcional).
- Visual Studio Code o Visual Studio compatible.

### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Configurar la base de datos

La conexión se encuentra en `appsettings.json`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=FinanTechDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Modificar la instancia de SQL Server si fuera necesario.

### 5. Configurar la clave JWT

Ejecutar en PowerShell:

```powershell
dotnet user-secrets init

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()

$key = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" "$key"
```

### 6. Aplicar las migraciones

```bash
dotnet ef database update
```

Se requiere tener instalada una versión compatible de la herramienta `dotnet-ef`.

### 7. Ejecutar la API

```bash
dotnet run --urls http://localhost:5031
```

### 8. Acceder a Swagger

http://localhost:5031/swagger

Swagger está disponible en el entorno de desarrollo.

## Principales endpoints

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /api/Auth/login | Inicio de sesión |
| POST | /api/Auth/registro | Registro de clientes |
| GET | /api/Auth/perfil | Perfil del usuario |
| GET | /api/Usuarios | Gestión de usuarios |
| GET | /api/TiposPrestamo/activos | Tipos de préstamos disponibles |
| POST | /api/Prestamos | Solicitar préstamo |
| GET | /api/Prestamos/mis-prestamos | Préstamos del cliente |
| GET | /api/Cuotas/mis-cuotas | Cuotas del cliente |
| POST | /api/Pagos | Registrar pago |
| GET | /api/Pagos/mis-pagos | Historial de pagos |
| GET | /api/Dashboard/resumen | Dashboard administrativo |
| GET | /api/DashboardCliente/resumen | Dashboard del cliente |
| GET | /api/Notificaciones | Notificaciones personales |

## Notificaciones en tiempo real

El sistema utiliza SignalR para comunicar eventos relacionados con:

- Préstamos aprobados y rechazados.
- Pagos confirmados.
- Cuotas próximas a vencer.
- Cuotas vencidas.
- Préstamos finalizados.

Hub de notificaciones:

```text
/hubs/notificaciones
```

## Alcance académico

Este proyecto fue desarrollado con fines educativos.

- Los pagos son registrados de manera simulada, sin integración con pasarelas bancarias reales.
- Los códigos de recuperación de contraseña se generan en el entorno de desarrollo, sin envío real de correos.
- Los comprobantes son internos y no tienen validez tributaria.
- La configuración está orientada al desarrollo local, no a producción.

## Estado del proyecto

Backend funcional para demostración académica, con integración mediante API REST y SignalR.

---

**FinanTech Solutions | Desarrollo de Software — SENATI | 2026**