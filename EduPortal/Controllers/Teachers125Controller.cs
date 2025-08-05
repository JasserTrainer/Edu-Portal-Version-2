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
    public class Teachers125Controller : Controller
    {
        private readonly EduPortalContext _context;

        public Teachers125Controller(EduPortalContext context)
        {
            _context = context;
        }

        // GET: Teachers125
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.Teacher.Include(t => t.Spectialization);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: Teachers125/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teacher
                .Include(t => t.Spectialization)
                .FirstOrDefaultAsync(m => m.TeacherId == id);
            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }

        // GET: Teachers125/Create
        public IActionResult Create()
        {
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId");
            return View();
        }

        // POST: Teachers125/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TeacherId,FullName,JobTitle,BirthDate,JoiningDate,Pio,IsActive,SpectializationId,PhoneNumber,Image")] Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _context.Add(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", teacher.SpectializationId);
            return View(teacher);
        }

        // GET: Teachers125/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teacher.FindAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", teacher.SpectializationId);
            return View(teacher);
        }

        // POST: Teachers125/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TeacherId,FullName,JobTitle,BirthDate,JoiningDate,Pio,IsActive,SpectializationId,PhoneNumber,Image")] Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(teacher);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeacherExists(teacher.TeacherId))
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
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", teacher.SpectializationId);
            return View(teacher);
        }

        // GET: Teachers125/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teacher
                .Include(t => t.Spectialization)
                .FirstOrDefaultAsync(m => m.TeacherId == id);
            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }

        // POST: Teachers125/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teacher.FindAsync(id);
            _context.Teacher.Remove(teacher);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TeacherExists(int id)
        {
            return _context.Teacher.Any(e => e.TeacherId == id);
        }
    }
}
