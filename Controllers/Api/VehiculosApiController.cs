using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Interfaces;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.ViewModels;

namespace AutomotoresDelSur.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class VehiculosApiController : ControllerBase
{
    private readonly IRepository<Vehiculo> _repository;

    public VehiculosApiController(IRepository<Vehiculo> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehiculoDto>>> GetVehiculos()
    {
        var vehiculos = await _repository.GetAllAsync();

        var dtos = vehiculos.Select(v => new VehiculoDto(
            v.IdVehiculo, 
            v.Placa,
            v.Marca,
            v.Modelo,
            v.Ano,
            v.Color,
            v.Precio,
            v.Estado
        ));

        return Ok(dtos);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] 
    public async Task<IActionResult> DeleteVehiculo(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null)
        {
            return NotFound("El vehículo no existe.");
        }

        await _repository.DeleteAsync(id);

        return Ok(new { mensaje = "Vehículo eliminado con éxito" });
    }
}