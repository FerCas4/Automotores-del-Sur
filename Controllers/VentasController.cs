using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class VentasController : Controller
{
    private readonly IRepository<Venta> _ventaRepository;

    public VentasController(IRepository<Venta> ventaRepository)
    {
        _ventaRepository = ventaRepository;
    }

    public async Task<IActionResult> Index()
    {
        var ventas = await _ventaRepository.GetAllAsync();
        return View(ventas);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Venta venta)
    {
        if (ModelState.IsValid)
        {
            await _ventaRepository.AddAsync(venta);
            await _ventaRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(venta);
    }
}