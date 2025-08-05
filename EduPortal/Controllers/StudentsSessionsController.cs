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
    public class StudentsSessionsController : Controller
    {
        private readonly EduPortalContext _context;

        public StudentsSessionsController(EduPortalContext context)
        {
            _context = context;
        }

        // GET: StudentsSessions
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.StudentsSession.Include(s => s.Session).Include(s => s.Student);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: StudentsSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentsSession = await _context.StudentsSession
                .Include(s => s.Session)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(m => m.StudentsSessionId == id);
            if (studentsSession == null)
            {
                return NotFound();
            }

            return View(studentsSession);
        }

        // GET: StudentsSessions/Create
        public IActionResult Create()
        {
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId");
            ViewData["StudentId"] = new SelectList(_context.Student, "StudentId", "StudentId");
            return View();
        }

        // POST: StudentsSessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentsSessionId,SessionId,StudentId")] StudentsSession studentsSession)
        {
            if (ModelState.IsValid)
            {
                _context.Add(studentsSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", studentsSession.SessionId);
            ViewData["StudentId"] = new SelectList(_context.Student, "StudentId", "StudentId", studentsSession.StudentId);
            return View(studentsSession);
        }

        // GET: StudentsSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentsSession = await _context.StudentsSession.FindAsync(id);
            if (studentsSession == null)
            {
                return NotFound();
            }
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", studentsSession.SessionId);
            ViewData["StudentId"] = new SelectList(_context.Student, "StudentId", "StudentId", studentsSession.StudentId);
            return View(studentsSession);
        }

        // POST: StudentsSessions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentsSessionId,SessionId,StudentId")] StudentsSession studentsSession)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(studentsSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentsSessionExists(studentsSession.StudentsSessionId))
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
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", studentsSession.SessionId);
            ViewData["StudentId"] = new SelectList(_context.Student, "StudentId", "StudentId", studentsSession.StudentId);
            return View(studentsSession);
        }

        // GET: StudentsSessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studentsSession = await _context.StudentsSession
                .Include(s => s.Session)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(m => m.StudentsSessionId == id);
            if (studentsSession == null)
            {
                return NotFound();
            }

            return View(studentsSession);
        }

        // POST: StudentsSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var studentsSession = await _context.StudentsSession.FindAsync(id);
            _context.StudentsSession.Remove(studentsSession);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentsSessionExists(int id)
        {
            return _context.StudentsSession.Any(e => e.StudentsSessionId == id);
        }
    }
}
