using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using guarderia.Data;
using guarderia.Models.Entidades;

namespace guarderia.Controllers
{
    public class PadresController : Controller
    {
        private readonly DatosDbContext _context;

        public PadresController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Padres
        public async Task<IActionResult> Index()
        {
            return View(await _context.Padres.ToListAsync());
        }

        // GET: Padres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var padre = await _context.Padres
                .Include(p => p.Ninos) // Incluye la colección de niños asociados
                .FirstOrDefaultAsync(m => m.Id == id);

            if (padre == null) return NotFound();

            return View(padre);
        }

        // GET: Padres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Padres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Apellido,Telefono,Email,isDelete")] PadreModel padreModel)
        {
            if (ModelState.IsValid)
            {
                padreModel.Create_At = DateTime.Now;
                padreModel.Update_At = DateTime.Now;
                _context.Add(padreModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(padreModel);
        }

        // GET: Padres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var padre = await _context.Padres.FindAsync(id);
            if (padre == null) return NotFound();

            return View(padre);
        }

        // POST: Padres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Apellido,Telefono,Email,isDelete")] PadreModel padreModel)
        {
            if (!PadreModelExists(id)) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Buscar la entidad existente en la base de datos
                    var padreToUpdate = await _context.Padres.FindAsync(id);
                    if (padreToUpdate == null) return NotFound();

                    // Actualizar los campos editables
                    padreToUpdate.Nombre = padreModel.Nombre;
                    padreToUpdate.Apellido = padreModel.Apellido;
                    padreToUpdate.Telefono = padreModel.Telefono;
                    padreToUpdate.Email = padreModel.Email;
                    padreToUpdate.isDelete = padreModel.isDelete;
                    padreToUpdate.Update_At = DateTime.Now;

                    _context.Update(padreToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PadreModelExists(id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(padreModel);
        }

        // GET: Padres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var padre = await _context.Padres
                .FirstOrDefaultAsync(m => m.Id == id);

            if (padre == null) return NotFound();

            return View(padre);
        }

        // POST: Padres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var padre = await _context.Padres.FindAsync(id);
            if (padre != null)
            {
                _context.Padres.Remove(padre);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PadreModelExists(int id)
        {
            return _context.Padres.Any(e => e.Id == id);
        }
    }
}

