using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.ViewModels;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

[Authorize] 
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


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehiculoCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var nuevoVehiculo = new Vehiculo
        {
            Placa = vm.Placa,
            Marca = vm.Marca,
            Modelo = vm.Modelo,
            Ano = vm.Anio,
            Color = vm.Color,
            PrecioCompra = vm.PrecioCompra,
            Precio = vm.Precio,
            Estado = vm.Estado,
            FechaRegistro = DateTime.UtcNow
        };

        await _vehiculoRepository.AddAsync(nuevoVehiculo);
        await _vehiculoRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}