using GestionConferencias.Data;
using GestionConferencias.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionConferencias.Controllers;
public class AsistentesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Asistentes.Include(a => a.Inscripciones).OrderBy(a => a.Apellido).ThenBy(a => a.Nombre).ToListAsync());
    public IActionResult Create() => View(new Asistente());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Asistente model)
    {
        if (await db.Asistentes.AnyAsync(a => a.Email == model.Email)) ModelState.AddModelError(nameof(model.Email), "Este correo ya está registrado.");
        if (!ModelState.IsValid) return View(model);
        db.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Asistente registrado correctamente."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var item = await db.Asistentes.FindAsync(id); return item == null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Asistente model)
    {
        if (id != model.AsistenteId) return NotFound();
        if (await db.Asistentes.AnyAsync(a => a.Email == model.Email && a.AsistenteId != id)) ModelState.AddModelError(nameof(model.Email), "Este correo pertenece a otro asistente.");
        if (!ModelState.IsValid) return View(model);
        db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = "Datos del asistente actualizados."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) { var item = await db.Asistentes.Include(a => a.Inscripciones).FirstOrDefaultAsync(a => a.AsistenteId == id); return item == null ? NotFound() : View(item); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) { var item = await db.Asistentes.FindAsync(id); if (item != null) { db.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Asistente eliminado."; } return RedirectToAction(nameof(Index)); }
}
