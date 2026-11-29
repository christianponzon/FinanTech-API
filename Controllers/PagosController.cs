using System.Security.Claims;
using FinanTech.Api.DTOs;
using FinanTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador,Cliente")]
public class PagosController : ControllerBase
{
    private readonly PagoService _pagoService;

    public PagosController(PagoService pagoService)
    {
        _pagoService = pagoService;
    }

    // Obtener ID del usuario autenticado
    private int ObtenerUsuarioId()
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(usuarioId, out int id)
            ? id
            : 0;
    }

    // POST: api/Pagos
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarPagoDTO dto)
    {
        if (ObtenerUsuarioId() <= 0)
        {
            return Unauthorized();
        }

        var resultado = await _pagoService.RegistrarAsync(dto);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje == "Cuota no encontrada.")
            {
                return NotFound(new
                {
                    mensaje = resultado.Mensaje
                });
            }

            return BadRequest(new
            {
                mensaje = resultado.Mensaje
            });
        }

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.Datos!.Id },
            new
            {
                mensaje = resultado.Mensaje,
                datos = resultado.Datos
            });
    }

    // GET: api/Pagos
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Listar()
    {
        var pagos = await _pagoService.ListarAsync();

        return Ok(pagos);
    }

    // GET: api/Pagos/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var pago = await _pagoService.ObtenerPorIdAsync(
            id,
            usuarioId,
            esAdministrador);

        if (pago == null)
        {
            return NotFound(new
            {
                mensaje = "Pago no encontrado."
            });
        }

        return Ok(pago);
    }

    // GET: api/Pagos/mis-pagos
    [HttpGet("mis-pagos")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> MisPagos()
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        var pagos = await _pagoService.MisPagosAsync(
            usuarioId);

        return Ok(pagos);
    }

    // GET: api/Pagos/prestamo/1
    [HttpGet("prestamo/{prestamoId:int}")]
    public async Task<IActionResult> PorPrestamo(
        int prestamoId)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var pagos = await _pagoService.PorPrestamoAsync(
            prestamoId,
            usuarioId,
            esAdministrador);

        if (pagos == null)
        {
            return NotFound(new
            {
                mensaje = "Préstamo no encontrado."
            });
        }

        return Ok(pagos);
    }

    // GET: api/Pagos/cuota/1
    [HttpGet("cuota/{cuotaId:int}")]
    public async Task<IActionResult> PorCuota(int cuotaId)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var pagos = await _pagoService.PorCuotaAsync(
            cuotaId,
            usuarioId,
            esAdministrador);

        if (pagos == null)
        {
            return NotFound(new
            {
                mensaje = "Cuota no encontrada."
            });
        }

        return Ok(pagos);
    }

    // GET: api/Pagos/1/comprobante
    [HttpGet("{id:int}/comprobante")]
    public async Task<IActionResult> ObtenerComprobante(
        int id)
    {
        int usuarioId = ObtenerUsuarioId();

        if (usuarioId <= 0)
        {
            return Unauthorized();
        }

        bool esAdministrador =
            User.IsInRole("Administrador");

        var comprobante =
            await _pagoService.ObtenerComprobanteAsync(
                id,
                usuarioId,
                esAdministrador);

        if (comprobante == null)
        {
            return NotFound(new
            {
                mensaje = "Comprobante no encontrado."
            });
        }

        return Ok(comprobante);
    }
}