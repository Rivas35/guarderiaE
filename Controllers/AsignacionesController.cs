using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using guarderia.Data;
using guarderia.Models.Entidades;

namespace guarderia.Controllers
{
    public class AsignacionesController : Controller
    {
        private readonly DatosDbContext _context;

        public AsignacionesController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Asignaciones
        public async Task<IActionResult> Index()
        {
            var asignaciones = _context.Asignaciones
                .Include(a => a.NinoModel)
                .Include(a => a.CuidadorModel);
            return View(await asignaciones.ToListAsync());
        }

        // GET: Asignaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var asignacion = await _context.Asignaciones
                .Include(a => a.NinoModel)
                .Include(a => a.CuidadorModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignacion == null) return NotFound();
            return View(asignacion);
        }

        // GET: Asignaciones/Create
        public IActionResult Create()
        {
            ViewData["NinoModelId"] = new SelectList(_context.Ninos, "Id", "Nombre");
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre");
            return View();
        }

        // POST: Asignaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FechaAsignacion,CodigoAsignacion,NinoModelId,CuidadorModelId,Id,Create_At,Update_At,isDelete")] AsignacionModel asignacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asignacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NinoModelId"] = new SelectList(_context.Ninos, "Id", "Nombre", asignacion.NinoModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignacion.CuidadorModelId);
            return View(asignacion);
        }

        // GET: Asignaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asignacion = await _context.Asignaciones.FindAsync(id);
            if (asignacion == null) return NotFound();

            ViewData["NinoModelId"] = new SelectList(_context.Ninos, "Id", "Nombre", asignacion.NinoModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignacion.CuidadorModelId);
            return View(asignacion);
        }

        // POST: Asignaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FechaAsignacion,CodigoAsignacion,NinoModelId,CuidadorModelId,Id,Create_At,Update_At,isDelete")] AsignacionModel asignacion)
        {
            if (id != asignacion.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asignacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AsignacionModelExists(asignacion.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["NinoModelId"] = new SelectList(_context.Ninos, "Id", "Nombre", asignacion.NinoModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignacion.CuidadorModelId);
            return View(asignacion);
        }

        // GET: Asignaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var asignacion = await _context.Asignaciones
                .Include(a => a.NinoModel)
                .Include(a => a.CuidadorModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignacion == null) return NotFound();
            return View(asignacion);
        }

        // POST: Asignaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asignacion = await _context.Asignaciones.FindAsync(id);
            if (asignacion != null) _context.Asignaciones.Remove(asignacion);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AsignacionModelExists(int id)
        {
            return _context.Asignaciones.Any(e => e.Id == id);
        }
    }
}
