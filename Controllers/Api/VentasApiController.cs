using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Data;
using AutomotoresDelSur.Models;

namespace AutomotoresDelSur.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class VentasApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VentasApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("procesar-reserva")]
    public async Task<IActionResult> ProcesarReserva([FromBody] ReservaRequest request)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(request.VehiculoId);
        if (vehiculo == null) return NotFound("El vehículo seleccionado no existe.");

        if (vehiculo.Estado.ToLower() != "disponible")
        {
            return BadRequest("El vehículo ya no está disponible para reserva.");
        }

        vehiculo.Estado = "Reservado";


        var reserva = new Reserva
        {
            IdVehiculo = request.VehiculoId,
            TipoReserva = "apartado",
            FechaReserva = DateTime.Now,
            Estado = "activa"
        };

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        return Ok(new { 
            Mensaje = "Reserva registrada correctamente en el sistema de la concesionaria", 
            ReservaId = reserva.IdReserva 
        });
    }
}

public record ReservaRequest(int VehiculoId, decimal Monto, string MetodoPago, string DocumentoCliente);