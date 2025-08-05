using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EduPortal.Models;

namespace EduPortal.Controllers
{
    public class SpectializationsController : Controller
    {
        private readonly EduPortalContext _context;

        public SpectializationsController(EduPortalContext context)
        {
            _context = context;
        }

        // GET: Spectializations
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.Spectialization.Include(s => s.Collage);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: Spectializations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spectialization = await _context.Spectialization
                .Include(s => s.Collage)
                .FirstOrDefaultAsync(m => m.SpectializationId == id);
            if (spectialization == null)
            {
                return NotFound();
            }

            return View(spectialization);
        }

        // GET: Spectializations/Create
        public IActionResult Create()
        {
            ViewData["CollageId"] = new SelectList(_context.Collage, "CollageId", "CollageId");
            return View();
        }

        // POST: Spectializations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SpectializationId,Name,ArabicName,Description,ArabicDescription,CollageId")] Spectialization spectialization)
        {
            if (ModelState.IsValid)
            {
                _context.Add(spectialization);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CollageId"] = new SelectList(_context.Collage, "CollageId", "CollageId", spectialization.CollageId);
            return View(spectialization);
        }

        // GET: Spectializations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spectialization = await _context.Spectialization.FindAsync(id);
            if (spectialization == null)
            {
                return NotFound();
            }
            ViewData["CollageId"] = new SelectList(_context.Collage, "CollageId", "CollageId", spectialization.CollageId);
            return View(spectialization);
        }

        // POST: Spectializations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SpectializationId,Name,ArabicName,Description,ArabicDescription,CollageId")] Spectialization spectialization)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(spectialization);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpectializationExists(spectialization.SpectializationId))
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
            ViewData["CollageId"] = new SelectList(_context.Collage, "CollageId", "CollageId", spectialization.CollageId);
            return View(spectialization);
        }

        // GET: Spectializations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spectialization = await _context.Spectialization
                .Include(s => s.Collage)
                .FirstOrDefaultAsync(m => m.SpectializationId == id);
            if (spectialization == null)
            {
                return NotFound();
            }

            return View(spectialization);
        }

        // POST: Spectializations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var spectialization = await _context.Spectialization.FindAsync(id);
            _context.Spectialization.Remove(spectialization);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SpectializationExists(int id)
        {
            return _context.Spectialization.Any(e => e.SpectializationId == id);
        }
    }
}
