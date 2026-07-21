using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class ReservasController : Controller
{
    private readonly IRepository<Reserva> _reservaRepository;

    public ReservasController(IRepository<Reserva> reservaRepository)
    {
        _reservaRepository = reservaRepository;
    }

    public async Task<IActionResult> Index()
    {
        var reservas = await _reservaRepository.GetAllAsync();
        return View(reservas);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Reserva reserva)
    {
        if (ModelState.IsValid)
        {
            await _reservaRepository.AddAsync(reserva);
            await _reservaRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(reserva);
    }
}