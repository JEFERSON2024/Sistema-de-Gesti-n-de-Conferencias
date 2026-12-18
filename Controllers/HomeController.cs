using GestionConferencias.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionConferencias.Controllers;
public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Conferencias = await db.Conferencias.CountAsync();
        ViewBag.Asistentes = await db.Asistentes.CountAsync();
        ViewBag.Inscripciones = await db.Inscripciones.CountAsync();
        ViewBag.Proximas = await db.Conferencias.Where(c => c.Fecha >= DateTime.Today).OrderBy(c => c.Fecha).Take(5).ToListAsync();
        return View();
    }
    public IActionResult Error() => View();
}
