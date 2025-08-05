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
    public class ChatsController : Controller
    {
        private readonly EduPortalContext _context;

        public ChatsController(EduPortalContext context)
        {
            _context = context;
        }

        // GET: Chats
        public async Task<IActionResult> Index()
        {
            var eduPortalContext = _context.Chats.Include(c => c.ChatGroup).Include(c => c.Message);
            return View(await eduPortalContext.ToListAsync());
        }

        // GET: Chats/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chats = await _context.Chats
                .Include(c => c.ChatGroup)
                .Include(c => c.Message)
                .FirstOrDefaultAsync(m => m.ChatsId == id);
            if (chats == null)
            {
                return NotFound();
            }

            return View(chats);
        }

        // GET: Chats/Create
        public IActionResult Create()
        {
            ViewData["ChatGroupId"] = new SelectList(_context.ChatGroup, "ChatGroupId", "ChatGroupId");
            ViewData["MessageId"] = new SelectList(_context.Message, "MessageId", "MessageId");
            return View();
        }

        // POST: Chats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChatsId,ChatGroupId,MessageId")] Chats chats)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chats);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ChatGroupId"] = new SelectList(_context.ChatGroup, "ChatGroupId", "ChatGroupId", chats.ChatGroupId);
            ViewData["MessageId"] = new SelectList(_context.Message, "MessageId", "MessageId", chats.MessageId);
            return View(chats);
        }

        // GET: Chats/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chats = await _context.Chats.FindAsync(id);
            if (chats == null)
            {
                return NotFound();
            }
            ViewData["ChatGroupId"] = new SelectList(_context.ChatGroup, "ChatGroupId", "ChatGroupId", chats.ChatGroupId);
            ViewData["MessageId"] = new SelectList(_context.Message, "MessageId", "MessageId", chats.MessageId);
            return View(chats);
        }

        // POST: Chats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChatsId,ChatGroupId,MessageId")] Chats chats)
        {
           

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chats);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChatsExists(chats.ChatsId))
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
            ViewData["ChatGroupId"] = new SelectList(_context.ChatGroup, "ChatGroupId", "ChatGroupId", chats.ChatGroupId);
            ViewData["MessageId"] = new SelectList(_context.Message, "MessageId", "MessageId", chats.MessageId);
            return View(chats);
        }

        // GET: Chats/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chats = await _context.Chats
                .Include(c => c.ChatGroup)
                .Include(c => c.Message)
                .FirstOrDefaultAsync(m => m.ChatsId == id);
            if (chats == null)
            {
                return NotFound();
            }

            return View(chats);
        }

        // POST: Chats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chats = await _context.Chats.FindAsync(id);
            _context.Chats.Remove(chats);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChatsExists(int id)
        {
            return _context.Chats.Any(e => e.ChatsId == id);
        }
    }
}
