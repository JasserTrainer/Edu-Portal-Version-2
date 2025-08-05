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
    public class ChatGroupsController : Controller
    {
        private readonly EduPortalContext _context;

        public ChatGroupsController(EduPortalContext context)
        {
            _context = context;
        }

        // GET: ChatGroups
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.ChatGroup.Include(c => c.Session);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: ChatGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatGroup = await _context.ChatGroup
                .Include(c => c.Session)
                .FirstOrDefaultAsync(m => m.ChatGroupId == id);
            if (chatGroup == null)
            {
                return NotFound();
            }

            return View(chatGroup);
        }

        // GET: ChatGroups/Create
        public IActionResult Create()
        {
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId");
            return View();
        }

        // POST: ChatGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChatGroupId,Title,Description,CreatedAt,LastActive,LastMassage,SessionId")] ChatGroup chatGroup)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chatGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", chatGroup.SessionId);
            return View(chatGroup);
        }

        // GET: ChatGroups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatGroup = await _context.ChatGroup.FindAsync(id);
            if (chatGroup == null)
            {
                return NotFound();
            }
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", chatGroup.SessionId);
            return View(chatGroup);
        }

        // POST: ChatGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChatGroupId,Title,Description,CreatedAt,LastActive,LastMassage,SessionId")] ChatGroup chatGroup)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chatGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChatGroupExists(chatGroup.ChatGroupId))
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
            ViewData["SessionId"] = new SelectList(_context.Session, "SessionId", "SessionId", chatGroup.SessionId);
            return View(chatGroup);
        }

        // GET: ChatGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatGroup = await _context.ChatGroup
                .Include(c => c.Session)
                .FirstOrDefaultAsync(m => m.ChatGroupId == id);
            if (chatGroup == null)
            {
                return NotFound();
            }

            return View(chatGroup);
        }

        // POST: ChatGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chatGroup = await _context.ChatGroup.FindAsync(id);
            _context.ChatGroup.Remove(chatGroup);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChatGroupExists(int id)
        {
            return _context.ChatGroup.Any(e => e.ChatGroupId == id);
        }
    }
}
