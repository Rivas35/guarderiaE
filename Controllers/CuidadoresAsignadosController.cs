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
    public class CuidadoresAsignadosController : Controller
    {
        private readonly DatosDbContext _context;

        public CuidadoresAsignadosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: CuidadoresAsignados
        public async Task<IActionResult> Index()
        {
            var asignados = _context.CuidadoresAsignados
                .Include(ca => ca.AsignacionModel)
                .Include(ca => ca.CuidadorModel);
            return View(await asignados.ToListAsync());
        }

        // GET: CuidadoresAsignados/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var asignado = await _context.CuidadoresAsignados
                .Include(ca => ca.AsignacionModel)
                .Include(ca => ca.CuidadorModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignado == null) return NotFound();
            return View(asignado);
        }

        // GET: CuidadoresAsignados/Create
        public IActionResult Create()
        {
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion");
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre");
            return View();
        }

        // POST: CuidadoresAsignados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Cantidad,Monto,Dias,Precio,Subtotal,AsignacionModelId,CuidadorModelId,Id,Create_At,Update_At,isDelete")] CuidadorAsignadoModel asignado)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asignado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", asignado.AsignacionModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignado.CuidadorModelId);
            return View(asignado);
        }

        // GET: CuidadoresAsignados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asignado = await _context.CuidadoresAsignados.FindAsync(id);
            if (asignado == null) return NotFound();

            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", asignado.AsignacionModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignado.CuidadorModelId);
            return View(asignado);
        }

        // POST: CuidadoresAsignados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Cantidad,Monto,Dias,Precio,Subtotal,AsignacionModelId,CuidadorModelId,Id,Create_At,Update_At,isDelete")] CuidadorAsignadoModel asignado)
        {
            if (id != asignado.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asignado);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CuidadorAsignadoModelExists(asignado.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", asignado.AsignacionModelId);
            ViewData["CuidadorModelId"] = new SelectList(_context.Cuidadores, "Id", "Nombre", asignado.CuidadorModelId);
            return View(asignado);
        }

        // GET: CuidadoresAsignados/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var asignado = await _context.CuidadoresAsignados
                .Include(ca => ca.AsignacionModel)
                .Include(ca => ca.CuidadorModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (asignado == null) return NotFound();
            return View(asignado);
        }

        // POST: CuidadoresAsignados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asignado = await _context.CuidadoresAsignados.FindAsync(id);
            if (asignado != null) _context.CuidadoresAsignados.Remove(asignado);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CuidadorAsignadoModelExists(int id)
        {
            return _context.CuidadoresAsignados.Any(e => e.Id == id);
        }
    }
}
