using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Resenas.Data;
using Resenas.Models;

namespace Resenas.Controllers
{
    public class ReporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reportes = _context.Reportes
                .Include(r => r.Resena)
                .ThenInclude(res => res.Pelicula);
            return View(await reportes.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes
                .Include(r => r.Resena)
                .ThenInclude(res => res.Pelicula)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reporte == null)
            {
                return NotFound();
            }

            return View(reporte);
        }

        public IActionResult Create()
        {
            var resenas = _context.Resenas
                .Include(r => r.Pelicula)
                .Select(r => new { 
                    r.Id, 
                    Display = $"{r.Pelicula.Titulo} - {r.UsuarioId} ({r.Puntuacion}⭐)" 
                })
                .ToList();
            
            ViewData["ResenaId"] = new SelectList(resenas, "Id", "Display");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ResenaId,Motivo,FechaReporte")] Reporte reporte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reporte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            var resenas = _context.Resenas
                .Include(r => r.Pelicula)
                .Select(r => new { 
                    r.Id, 
                    Display = $"{r.Pelicula.Titulo} - {r.UsuarioId} ({r.Puntuacion}⭐)" 
                })
                .ToList();
            
            ViewData["ResenaId"] = new SelectList(resenas, "Id", "Display", reporte.ResenaId);
            return View(reporte);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes.FindAsync(id);
            if (reporte == null)
            {
                return NotFound();
            }
            
            var resenas = _context.Resenas
                .Include(r => r.Pelicula)
                .Select(r => new { 
                    r.Id, 
                    Display = $"{r.Pelicula.Titulo} - {r.UsuarioId} ({r.Puntuacion}⭐)" 
                })
                .ToList();
            
            ViewData["ResenaId"] = new SelectList(resenas, "Id", "Display", reporte.ResenaId);
            return View(reporte);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ResenaId,Motivo,FechaReporte")] Reporte reporte)
        {
            if (id != reporte.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reporte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReporteExists(reporte.Id))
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
            
            var resenas = _context.Resenas
                .Include(r => r.Pelicula)
                .Select(r => new { 
                    r.Id, 
                    Display = $"{r.Pelicula.Titulo} - {r.UsuarioId} ({r.Puntuacion}⭐)" 
                })
                .ToList();
            
            ViewData["ResenaId"] = new SelectList(resenas, "Id", "Display", reporte.ResenaId);
            return View(reporte);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reporte = await _context.Reportes
                .Include(r => r.Resena)
                .ThenInclude(res => res.Pelicula)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reporte == null)
            {
                return NotFound();
            }

            return View(reporte);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reporte = await _context.Reportes.FindAsync(id);
            if (reporte != null)
            {
                _context.Reportes.Remove(reporte);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReporteExists(int id)
        {
            return _context.Reportes.Any(e => e.Id == id);
        }
    }
}