using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class UsuariosController : Controller
{
    private readonly IRepository<Usuario> _usuarioRepository;

    public UsuariosController(IRepository<Usuario> usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarioRepository.GetAllAsync();
        return View(usuarios);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Usuario usuario)
    {
        if (ModelState.IsValid)
        {
            await _usuarioRepository.AddAsync(usuario);
            await _usuarioRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(usuario);
    }
}