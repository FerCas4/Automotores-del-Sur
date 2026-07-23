using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class VehiculosController : Controller
{
    private readonly IRepository<Vehiculo> _vehiculoRepository;

    public VehiculosController(IRepository<Vehiculo> vehiculoRepository)
    {
        _vehiculoRepository = vehiculoRepository;
    }


    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var listaVehiculos = await _vehiculoRepository.GetAllAsync();
        return View(listaVehiculos);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }


   [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Vehiculo vehiculo)
{
    if (vehiculo.FechaRegistro == default)
    {
        vehiculo.FechaRegistro = DateTime.UtcNow;
    }
    else
    {
        vehiculo.FechaRegistro = DateTime.SpecifyKind(vehiculo.FechaRegistro, DateTimeKind.Utc);
    }

    if (ModelState.IsValid)
    {
        await _vehiculoRepository.AddAsync(vehiculo);
        await _vehiculoRepository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    foreach (var state in ModelState)
    {
        foreach (var error in state.Value.Errors)
        {
            System.Console.WriteLine($"Error en {state.Key}: {error.ErrorMessage}");
        }
    }

    return View(vehiculo);
}
}