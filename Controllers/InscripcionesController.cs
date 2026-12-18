using GestionConferencias.Data;
using GestionConferencias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionConferencias.Controllers;
public class InscripcionesController(AppDbContext db) : Controller
{
    private async Task CargarListas() { ViewBag.Conferencias = new SelectList(await db.Conferencias.OrderBy(c => c.Nombre).ToListAsync(), "ConferenciaId", "Nombre"); ViewBag.Asistentes = new SelectList(await db.Asistentes.OrderBy(a => a.Apellido).ToListAsync(), "AsistenteId", "Email"); }
    public async Task<IActionResult> Index() => View(await db.Inscripciones.Include(i => i.Conferencia).Include(i => i.Asistente).OrderByDescending(i => i.FechaRegistro).ToListAsync());
    public async Task<IActionResult> Create() { await CargarListas(); return View(new Inscripcion()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Inscripcion model)
    {
        if (await db.Inscripciones.AnyAsync(i => i.ConferenciaId == model.ConferenciaId && i.AsistenteId == model.AsistenteId)) ModelState.AddModelError("", "El asistente ya está inscrito en esta conferencia.");
        if (!await db.Conferencias.AnyAsync(c => c.ConferenciaId == model.ConferenciaId)) ModelState.AddModelError(nameof(model.ConferenciaId), "Seleccione una conferencia válida.");
        if (!await db.Asistentes.AnyAsync(a => a.AsistenteId == model.AsistenteId)) ModelState.AddModelError(nameof(model.AsistenteId), "Seleccione un asistente válido.");
        if (!ModelState.IsValid) { await CargarListas(); return View(model); }
        model.FechaRegistro = DateTime.Now; db.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Inscripción realizada correctamente."; return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { var item = await db.Inscripciones.FindAsync(id); if (item != null) { db.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Inscripción cancelada."; } return RedirectToAction(nameof(Index)); }
}
