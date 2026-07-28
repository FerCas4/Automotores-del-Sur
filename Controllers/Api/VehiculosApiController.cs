using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
}