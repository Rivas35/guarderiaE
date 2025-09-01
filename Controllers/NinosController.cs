using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using guarderia.Data;
using guarderia.Models.Entidades;
using System.Collections.Generic;

namespace guarderia.Controllers
{
    public class NinosController : Controller
    {
        private readonly DatosDbContext _context;

        public NinosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Ninos
        public async Task<IActionResult> Index()
        {
            var ninos = _context.Ninos.Include(n => n.PadreModel)
                                      .Where(n => !n.isDelete);
            return View(await ninos.ToListAsync());
        }

        // GET: Ninos/Create
        public IActionResult Create()
        {
            PopulatePadresDropDownList();
            return View();
        }

        // POST: Ninos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NinoModel ninoModel)
        {
            if (!ModelState.IsValid)
            {
                PopulatePadresDropDownList();
                return View(ninoModel);
            }

            ninoModel.Create_At = DateTime.Now;
            ninoModel.Update_At = DateTime.Now;

            _context.Ninos.Add(ninoModel);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Ninos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nino = await _context.Ninos.FindAsync(id);
            if (nino == null || nino.isDelete) return NotFound();

            PopulatePadresDropDownList(nino.PadreModelId);
            return View(nino);
        }

        // POST: Ninos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NinoModel ninoModel)
        {
            if (id != ninoModel.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                PopulatePadresDropDownList(ninoModel.PadreModelId);
                return View(ninoModel);
            }

            try
            {
                ninoModel.Update_At = DateTime.Now;
                _context.Update(ninoModel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NinoModelExists(ninoModel.Id)) return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Ninos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var nino = await _context.Ninos
                                     .Include(n => n.PadreModel)
                                     .FirstOrDefaultAsync(n => n.Id == id && !n.isDelete);
            if (nino == null) return NotFound();

            return View(nino);
        }

        // POST: Ninos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nino = await _context.Ninos.FindAsync(id);
            if (nino != null)
            {
                // Borrado lógico
                nino.isDelete = true;
                nino.Update_At = DateTime.Now;
                _context.Update(nino);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool NinoModelExists(int id)
        {
            return _context.Ninos.Any(e => e.Id == id && !e.isDelete);
        }

        private void PopulatePadresDropDownList(object selectedPadre = null)
        {
            var padres = _context.Padres?
                .Where(p => !p.isDelete)
                .ToList() ?? new List<PadreModel>();

            ViewBag.Padres = new SelectList(padres, "Id", "NombreCompleto", selectedPadre);
        }
    }
}







