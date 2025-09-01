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
    public class PagosController : Controller
    {
        private readonly DatosDbContext _context;

        public PagosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Pagos
        public async Task<IActionResult> Index()
        {
            var pagos = _context.Pagos
                .Include(p => p.AsignacionModel);
            return View(await pagos.ToListAsync());
        }

        // GET: Pagos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.AsignacionModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pago == null) return NotFound();
            return View(pago);
        }

        // GET: Pagos/Create
        public IActionResult Create()
        {
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion");
            return View();
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FechaPago,Monto,AsignacionModelId,Id,Create_At,Update_At,isDelete")] PagoModel pago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", pago.AsignacionModelId);
            return View(pago);
        }

        // GET: Pagos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();

            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", pago.AsignacionModelId);
            return View(pago);
        }

        // POST: Pagos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FechaPago,Monto,AsignacionModelId,Id,Create_At,Update_At,isDelete")] PagoModel pago)
        {
            if (id != pago.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PagoModelExists(pago.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AsignacionModelId"] = new SelectList(_context.Asignaciones, "Id", "CodigoAsignacion", pago.AsignacionModelId);
            return View(pago);
        }

        // GET: Pagos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.AsignacionModel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pago == null) return NotFound();
            return View(pago);
        }

        // POST: Pagos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago != null) _context.Pagos.Remove(pago);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PagoModelExists(int id)
        {
            return _context.Pagos.Any(e => e.Id == id);
        }
    }
}
