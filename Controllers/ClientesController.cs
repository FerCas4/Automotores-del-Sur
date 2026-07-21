using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AutomotoresDelSur.Models;
using AutomotoresDelSur.Interfaces;

namespace AutomotoresDelSur.Controllers;

public class ClientesController : Controller
{
    private readonly IRepository<Cliente> _clienteRepository;

    public ClientesController(IRepository<Cliente> clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _clienteRepository.GetAllAsync();
        return View(clientes);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            await _clienteRepository.AddAsync(cliente);
            await _clienteRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }
}