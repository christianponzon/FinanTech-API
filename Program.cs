using System.Text;
using FinanTech.Api.Data;
using FinanTech.Api.Services;
using FinanTech.Api.Hubs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Controladores
builder.Services.AddControllers();

// SignalR
builder.Services.AddSignalR();

// Configuración CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FinanTech API REST",
        Version = "v1",
        Description = "API REST del sistema financiero FinanTech Solutions"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese su token JWT."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer", document)] = new List<string>()
        });
});

// Conexión con SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")
    )
);

// Servicios
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RecuperacionPasswordService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<TipoPrestamoService>();
builder.Services.AddScoped<PrestamoService>();
builder.Services.AddScoped<CuotaService>();
builder.Services.AddScoped<PagoService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<DashboardClienteService>();
builder.Services.AddScoped<NotificacionService>();
builder.Services.AddScoped<RecordatorioCuotaService>();

builder.Services.AddHostedService<RecordatorioBackgroundService>();

// Configuración JWT
var jwt = builder.Configuration.GetSection("Jwt");

var jwtKey = jwt["Key"]
    ?? throw new InvalidOperationException(
        "No se ha configurado la clave JWT.");

// Autenticación
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwt["Issuer"],
                ValidAudience = jwt["Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };

        // Autenticación JWT para SignalR
        options.Events = new JwtBearerEvents
{
    // Autenticación para SignalR
    OnMessageReceived = context =>
    {
        var accessToken = context.Request
            .Query["access_token"];

        var path = context.HttpContext
            .Request.Path;

        if (!string.IsNullOrEmpty(accessToken)
            && path.StartsWithSegments(
                "/hubs/notificaciones"))
        {
            context.Token = accessToken;
        }

        return Task.CompletedTask;
    },

    // Validar usuario y versión del token
    OnTokenValidated = async context =>
    {
        var usuarioId = context.Principal?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var versionToken = context.Principal?
            .FindFirst("token_version")?.Value;

        var rolToken = context.Principal?
            .FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(usuarioId, out int id) ||
            !int.TryParse(versionToken, out int version))
        {
            context.Fail("Token inválido.");
            return;
        }

        var db = context.HttpContext.RequestServices
            .GetRequiredService<ApplicationDbContext>();

        var usuario = await db.Usuarios
            .AsNoTracking()
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(
                u => u.Id == id,
                context.HttpContext.RequestAborted);

        if (usuario == null || !usuario.Estado)
        {
            context.Fail("Usuario no autorizado.");
            return;
        }

        if (usuario.VersionToken != version)
        {
            context.Fail("La sesión ya no es válida.");
            return;
        }

        if (usuario.Rol.Nombre != rolToken)
        {
            context.Fail("Los permisos han cambiado.");
            return;
        }
    }
};
    });

// Autorización
builder.Services.AddAuthorization();

// Manejo global de errores
builder.Services.AddProblemDetails();

// Protección contra solicitudes excesivas
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(
            context =>
            {
                var ip = context.Connection
                    .RemoteIpAddress?.ToString()
                    ?? "desconocida";

                var ruta = context.Request.Path.Value?
                    .TrimEnd('/')
                    .ToLowerInvariant() ?? "";

                var configuracion = ruta switch
                {
                    "/api/auth/login" =>
                        (Limite: 5, Minutos: 1),

                    "/api/auth/recuperar-password" =>
                        (Limite: 3, Minutos: 5),

                    "/api/auth/verificar-codigo" =>
                        (Limite: 5, Minutos: 1),

                    "/api/auth/restablecer-password" =>
                        (Limite: 5, Minutos: 1),

                    _ => (Limite: 0, Minutos: 0)
                };

                if (configuracion.Limite == 0 ||
                    !HttpMethods.IsPost(
                        context.Request.Method))
                {
                    return RateLimitPartition
                        .GetNoLimiter("sin-limite");
                }

                return RateLimitPartition
                    .GetFixedWindowLimiter(
                        $"{ip}:{ruta}",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit =
                                configuracion.Limite,

                            Window = TimeSpan.FromMinutes(
                                configuracion.Minutos),

                            QueueLimit = 0,

                            AutoReplenishment = true
                        });
            });

    options.OnRejected = async (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(
            MetadataName.RetryAfter,
            out var retryAfter))
        {
            context.HttpContext.Response.Headers["Retry-After"] =
                Math.Ceiling(retryAfter.TotalSeconds)
                    .ToString(
                        System.Globalization.CultureInfo
                            .InvariantCulture);
        }

        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                mensaje = "Demasiadas solicitudes. Inténtalo nuevamente más tarde.",
                estado = 429
            },
            cancellationToken);
    };
});

var app = builder.Build();
// Manejo global de excepciones
app.UseExceptionHandler();

// Datos iniciales
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DataSeeder.SeedAsync(
        context,
        app.Configuration);
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("FrontendPolicy");

// Limitar solicitudes antes de la autenticación
app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

// Endpoints REST
app.MapControllers();

// Endpoint SignalR
app.MapHub<NotificacionHub>(
    "/hubs/notificaciones",
    options =>
    {
        options.CloseOnAuthenticationExpiration = true;
    });

app.Run();