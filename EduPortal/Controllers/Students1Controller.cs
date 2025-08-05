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
    public class Students1Controller : Controller
    {
        private readonly EduPortalContext _context;

        public Students1Controller(EduPortalContext context)
        {
            _context = context;
        }

        // GET: Students1
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.Student.Include(s => s.Spectialization).Include(s => s.Status);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: Students1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Student
                .Include(s => s.Spectialization)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students1/Create
        public IActionResult Create()
        {
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId");
            ViewData["StatusId"] = new SelectList(_context.Status, "StatusId", "StatusId");
            return View();
        }

        // POST: Students1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentId,FullName,JoiningDate,BirthDate,PhoneNumber,Gpa,SpectializationId,StatusId,Image")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", student.SpectializationId);
            ViewData["StatusId"] = new SelectList(_context.Status, "StatusId", "StatusId", student.StatusId);
            return View(student);
        }

        // GET: Students1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Student.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", student.SpectializationId);
            ViewData["StatusId"] = new SelectList(_context.Status, "StatusId", "StatusId", student.StatusId);
            return View(student);
        }

        // POST: Students1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentId,FullName,JoiningDate,BirthDate,PhoneNumber,Gpa,SpectializationId,StatusId,Image")] Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId))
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
            ViewData["SpectializationId"] = new SelectList(_context.Spectialization, "SpectializationId", "SpectializationId", student.SpectializationId);
            ViewData["StatusId"] = new SelectList(_context.Status, "StatusId", "StatusId", student.StatusId);
            return View(student);
        }

        // GET: Students1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Student
                .Include(s => s.Spectialization)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Student.FindAsync(id);
            _context.Student.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Student.Any(e => e.StudentId == id);
        }
    }
}
