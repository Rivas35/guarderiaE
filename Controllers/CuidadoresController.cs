using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using guarderia.Data;
using guarderia.Models.Entidades;

namespace guarderia.Controllers
{
    public class CuidadoresController : Controller
    {
        private readonly DatosDbContext _context;

        public CuidadoresController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Cuidadores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Cuidadores.ToListAsync());
        }

        // GET: Cuidadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cuidadorModel = await _context.Cuidadores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cuidadorModel == null)
            {
                return NotFound();
            }

            return View(cuidadorModel);
        }

        // GET: Cuidadores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cuidadores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Especialidad,Telefono,Email,Id,Create_At,Update_At,isDelete")] CuidadorModel cuidadorModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cuidadorModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cuidadorModel);
        }

        // GET: Cuidadores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cuidadorModel = await _context.Cuidadores.FindAsync(id);
            if (cuidadorModel == null)
            {
                return NotFound();
            }
            return View(cuidadorModel);
        }

        // POST: Cuidadores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Especialidad,Telefono,Email,Id,Create_At,Update_At,isDelete")] CuidadorModel cuidadorModel)
        {
            if (id != cuidadorModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cuidadorModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CuidadorModelExists(cuidadorModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cuidadorModel);
        }

        // GET: Cuidadores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cuidadorModel = await _context.Cuidadores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cuidadorModel == null)
            {
                return NotFound();
            }

            return View(cuidadorModel);
        }

        // POST: Cuidadores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cuidadorModel = await _context.Cuidadores.FindAsync(id);
            if (cuidadorModel != null)
            {
                _context.Cuidadores.Remove(cuidadorModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CuidadorModelExists(int id)
        {
            return _context.Cuidadores.Any(e => e.Id == id);
        }
    }
}
