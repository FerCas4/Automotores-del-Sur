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


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculo = await _vehiculoRepository.GetByIdAsync(id.Value);
        if (vehiculo == null)
        {
            return NotFound();
        }


        var vm = new VehiculoCreateViewModel
        {
            Placa = vehiculo.Placa,
            Marca = vehiculo.Marca,
            Modelo = vehiculo.Modelo,
            Anio = vehiculo.Ano,
            Color = vehiculo.Color,
            PrecioCompra = vehiculo.PrecioCompra,
            Precio = vehiculo.Precio,
            Estado = vehiculo.Estado
        };

        ViewBag.VehiculoId = vehiculo.IdVehiculo;
        return View(vm);
    }

   
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VehiculoCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.VehiculoId = id;
            return View(vm);
        }

        var vehiculo = await _vehiculoRepository.GetByIdAsync(id);
        if (vehiculo == null)
        {
            return NotFound();
        }

        vehiculo.Placa = vm.Placa;
        vehiculo.Marca = vm.Marca;
        vehiculo.Modelo = vm.Modelo;
        vehiculo.Ano = vm.Anio;
        vehiculo.Color = vm.Color;
        vehiculo.PrecioCompra = vm.PrecioCompra;
        vehiculo.Precio = vm.Precio;
        vehiculo.Estado = vm.Estado;

        _vehiculoRepository.Update(vehiculo);
        await _vehiculoRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}