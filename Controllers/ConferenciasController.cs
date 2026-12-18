using GestionConferencias.Data;
using GestionConferencias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionConferencias.Controllers;
public class ConferenciasController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Conferencias.Include(c => c.Inscripciones).OrderBy(c => c.Fecha).ToListAsync());
    public IActionResult Create() => View(new Conferencia());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Conferencia model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Conferencia registrada correctamente."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Conferencias.FindAsync(id); return item == null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Conferencia model)
    {
        if (id != model.ConferenciaId) return NotFound();
        if (!ModelState.IsValid) return View(model);
        db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = "Conferencia actualizada."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Conferencias.Include(c => c.Inscripciones).FirstOrDefaultAsync(c => c.ConferenciaId == id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Conferencias.FindAsync(id); if (item != null) { db.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Conferencia eliminada."; }
        return RedirectToAction(nameof(Index));
    }
}
