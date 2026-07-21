using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class RolesController : Controller
{
    private readonly IRepository<Rol> _rolRepository;

    public RolesController(IRepository<Rol> rolRepository)
    {
        _rolRepository = rolRepository;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _rolRepository.GetAllAsync();
        return View(roles);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Rol rol)
    {
        if (ModelState.IsValid)
        {
            await _rolRepository.AddAsync(rol);
            await _rolRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(rol);
    }
}