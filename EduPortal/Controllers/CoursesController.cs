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
    public class CoursesController : Controller
    {
        private readonly EduPortalContext _context;

        public CoursesController(EduPortalContext context)
        {
            _context = context;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.Course.Include(c => c.CourseAssociated).Include(c => c.Spectialization);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course
                .Include(c => c.CourseAssociated)
                .Include(c => c.Spectialization)
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            ViewData["CourseAssociatedId"] = new SelectList(_context.Course, "CourseId", "CourseId");
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId");
            return View();
        }

        // POST: Courses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseId,Name,ArabicName,Description,ArabicDescription,IsActive,CreatedHour,PassMark,SpectializationId,CourseAssociatedId,Image")] Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourseAssociatedId"] = new SelectList(_context.Course, "CourseId", "CourseId", course.CourseAssociatedId);
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", course.SpectializationId);
            return View(course);
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            ViewData["CourseAssociatedId"] = new SelectList(_context.Course, "CourseId", "CourseId", course.CourseAssociatedId);
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", course.SpectializationId);
            return View(course);
        }

        // POST: Courses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseId,Name,ArabicName,Description,ArabicDescription,IsActive,CreatedHour,PassMark,SpectializationId,CourseAssociatedId,Image")] Course course)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId))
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
            ViewData["CourseAssociatedId"] = new SelectList(_context.Course, "CourseId", "CourseId", course.CourseAssociatedId);
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", course.SpectializationId);
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course
                .Include(c => c.CourseAssociated)
                .Include(c => c.Spectialization)
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Course.FindAsync(id);
            _context.Course.Remove(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Course.Any(e => e.CourseId == id);
        }
    }
}
