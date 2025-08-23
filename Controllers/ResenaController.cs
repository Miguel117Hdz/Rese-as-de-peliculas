using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Resenas.Data;
using Resenas.Models;

namespace Resenas.Controllers
{
    public class ResenaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResenaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
{
    var resenas = _context.Resenas
        .Include(r => r.Pelicula)
        .Where(r => r.Estado == EstadoResena.Aprobada && r.Puntuacion >= 1 && r.Puntuacion <= 5);

    return View(await resenas.ToListAsync());
}


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resena = await _context.Resenas
                .Include(r => r.Pelicula)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resena == null)
            {
                return NotFound();
            }

            return View(resena);
        }

        public IActionResult Create()
        {
            ViewData["PeliculaId"] = new SelectList(_context.Peliculas, "Id", "Titulo");
            ViewData["Estados"] = new SelectList(Enum.GetValues(typeof(EstadoResena)).Cast<EstadoResena>()
                .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PeliculaId,UsuarioId,Texto,Puntuacion,Estado")] Resena resena)
        {
            if (ModelState.IsValid)
            {
                _context.Add(resena);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PeliculaId"] = new SelectList(_context.Peliculas, "Id", "Titulo", resena.PeliculaId);
            ViewData["Estados"] = new SelectList(Enum.GetValues(typeof(EstadoResena)).Cast<EstadoResena>()
                .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text", resena.Estado);
            return View(resena);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resena = await _context.Resenas.FindAsync(id);
            if (resena == null)
            {
                return NotFound();
            }
            ViewData["PeliculaId"] = new SelectList(_context.Peliculas, "Id", "Titulo", resena.PeliculaId);
            ViewData["Estados"] = new SelectList(Enum.GetValues(typeof(EstadoResena)).Cast<EstadoResena>()
                .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text", resena.Estado);
            return View(resena);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PeliculaId,UsuarioId,Texto,Puntuacion,Estado")] Resena resena)
        {
            if (id != resena.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(resena);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResenaExists(resena.Id))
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
            ViewData["PeliculaId"] = new SelectList(_context.Peliculas, "Id", "Titulo", resena.PeliculaId);
            ViewData["Estados"] = new SelectList(Enum.GetValues(typeof(EstadoResena)).Cast<EstadoResena>()
                .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text", resena.Estado);
            return View(resena);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resena = await _context.Resenas
                .Include(r => r.Pelicula)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resena == null)
            {
                return NotFound();
            }

            return View(resena);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resena = await _context.Resenas.FindAsync(id);
            if (resena != null)
            {
                _context.Resenas.Remove(resena);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ResenaExists(int id)
        {
            return _context.Resenas.Any(e => e.Id == id);
        }
    }
}