using System.Data;
using FinanTech.Api.Data;
using FinanTech.Api.DTOs;
using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Services;

public class RecordatorioCuotaService
{
    private readonly ApplicationDbContext _context;
    private readonly NotificacionService _notificacionService;
    private readonly ILogger<RecordatorioCuotaService> _logger;

    public RecordatorioCuotaService(
        ApplicationDbContext context,
        NotificacionService notificacionService,
        ILogger<RecordatorioCuotaService> logger)
    {
        _context = context;
        _notificacionService = notificacionService;
        _logger = logger;
    }

    // Obtener fecha actual de Perú
    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-5).Date;
    }

    // Convertir fecha UTC a fecha de Perú
    private static DateTime ObtenerFechaVencimiento(Cuota cuota)
    {
        return cuota.FechaVencimiento.AddHours(-5).Date;
    }

    // Calcular saldo pendiente
    private static decimal CalcularSaldo(Cuota cuota)
    {
        return Math.Max(0m, cuota.Monto - cuota.MontoPagado);
    }

    // Procesar recordatorios automáticos
    public async Task<int> ProcesarRecordatoriosAsync(
        CancellationToken cancellationToken = default)
    {
        DateTime hoy = ObtenerFechaActual();

        DateTime limiteUtc = hoy
            .AddDays(4)
            .AddHours(5);

        // Buscar cuotas pendientes, parciales o vencidas
        var cuotasIds = await _context.Cuotas
            .AsNoTracking()
            .Where(c =>
                c.MontoPagado < c.Monto &&
                c.FechaVencimiento < limiteUtc &&
                c.Prestamo.Usuario.Estado &&
                (c.Prestamo.Estado == "Aprobado" ||
                 c.Prestamo.Estado == "En pago"))
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        int totalGenerados = 0;

        foreach (int cuotaId in cuotasIds)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                bool generado = await GenerarRecordatorioAsync(
                    cuotaId,
                    cancellationToken);

                if (generado)
                {
                    totalGenerados++;
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al procesar recordatorio de cuota {CuotaId}",
                    cuotaId);
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }
        }

        _logger.LogInformation(
            "Recordatorios generados: {Total}",
            totalGenerados);

        return totalGenerados;
    }

    // Generar recordatorio individual
    private async Task<bool> GenerarRecordatorioAsync(
        int cuotaId,
        CancellationToken cancellationToken)
    {
        Notificacion notificacion;

        await using (var transaccion =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken))
        {
            var cuota = await _context.Cuotas
                .Include(c => c.Prestamo)
                    .ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(
                    c => c.Id == cuotaId,
                    cancellationToken);

            if (cuota == null)
                return false;

            if (!cuota.Prestamo.Usuario.Estado)
                return false;

            if (cuota.Prestamo.Estado != "Aprobado" &&
                cuota.Prestamo.Estado != "En pago")
                return false;

            decimal saldo = CalcularSaldo(cuota);

            if (saldo <= 0)
                return false;

            DateTime hoy = ObtenerFechaActual();

            DateTime vencimiento =
                ObtenerFechaVencimiento(cuota);

            int diasRestantes = (vencimiento - hoy).Days;

            string tipo;
            string titulo;
            string mensaje;

            // Cuota vencida
            if (diasRestantes < 0)
            {
                tipo = "CuotaVencida";
                titulo = "Cuota vencida";

                mensaje =
                    $"La cuota N.º {cuota.NumeroCuota} " +
                    $"de tu préstamo #{cuota.PrestamoId} " +
                    $"se encuentra vencida. " +
                    $"Tienes un saldo pendiente de S/ {saldo:F2}. " +
                    $"Fecha de vencimiento: {vencimiento:dd/MM/yyyy}. " +
                    "Recuerda regularizar tu pago.";
            }

            // Cuota que vence hoy
            else if (diasRestantes == 0)
            {
                tipo = "CuotaProxima";
                titulo = "Tu cuota vence hoy";

                mensaje =
                    $"La cuota N.º {cuota.NumeroCuota} " +
                    $"de tu préstamo #{cuota.PrestamoId} " +
                    $"vence hoy. " +
                    $"Saldo pendiente: S/ {saldo:F2}.";
            }

            // Cuota próxima a vencer
            else if (diasRestantes <= 3)
            {
                tipo = "CuotaProxima";
                titulo = "Cuota próxima a vencer";

                string tiempo = diasRestantes == 1
                    ? "1 día"
                    : $"{diasRestantes} días";

                mensaje =
                    $"La cuota N.º {cuota.NumeroCuota} " +
                    $"de tu préstamo #{cuota.PrestamoId} " +
                    $"vence dentro de {tiempo}. " +
                    $"Saldo pendiente: S/ {saldo:F2}. " +
                    $"Fecha de vencimiento: {vencimiento:dd/MM/yyyy}.";
            }
            else
            {
                return false;
            }

            // Verificar si ya se generó el recordatorio
            bool existe = await _context.RecordatoriosCuota
                .AnyAsync(
                    r => r.CuotaId == cuota.Id &&
                         r.Tipo == tipo,
                    cancellationToken);

            if (existe)
                return false;

            DateTime fechaActual = DateTime.UtcNow;

            // Registrar historial del recordatorio
            var recordatorio = new RecordatorioCuota
            {
                CuotaId = cuota.Id,
                Tipo = tipo,
                FechaEnvio = fechaActual
            };

            // Crear notificación
            notificacion = new Notificacion
            {
                UsuarioId = cuota.Prestamo.UsuarioId,
                Titulo = titulo,
                Mensaje = mensaje,
                Tipo = tipo,
                Leida = false,
                FechaCreacion = fechaActual
            };

            _context.RecordatoriosCuota.Add(recordatorio);

            _context.Notificaciones.Add(notificacion);

            // Guardar ambos registros
            await _context.SaveChangesAsync(
                cancellationToken);

            await transaccion.CommitAsync(
                cancellationToken);
        }

        // Convertir notificación a DTO
        var notificacionDTO = new NotificacionDTO
        {
            Id = notificacion.Id,
            Titulo = notificacion.Titulo,
            Mensaje = notificacion.Mensaje,
            Tipo = notificacion.Tipo,
            Leida = notificacion.Leida,
            FechaCreacion = notificacion.FechaCreacion
        };

        // Enviar mediante SignalR después de confirmar
        await _notificacionService.EnviarTiempoRealAsync(
            notificacion.UsuarioId,
            notificacionDTO);

        return true;
    }
}