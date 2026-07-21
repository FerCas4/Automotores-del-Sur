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


    public async Task<IActionResult> Index()
    {
        var vehiculos = await _vehiculoRepository.GetAllAsync();
        return View(vehiculos);
    }


    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehiculo vehiculo)
    {
        if (ModelState.IsValid)
        {
            await _vehiculoRepository.AddAsync(vehiculo);
            await _vehiculoRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vehiculo);
    }
}


