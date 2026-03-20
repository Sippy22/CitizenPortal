using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;

namespace MsunduziCitizenPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NewsUpdatesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;

        public NewsUpdatesController(MsunduziCitizenPortalContext context)
        {
            _context = context;
        }

        // GET: Admin/NewsUpdates
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.NewsUpdates.Include(n => n.CreatedByNavigation);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: Admin/NewsUpdates/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsUpdate = await _context.NewsUpdates
                .Include(n => n.CreatedByNavigation)
                .FirstOrDefaultAsync(m => m.NewsId == id);
            if (newsUpdate == null)
            {
                return NotFound();
            }

            return View(newsUpdate);
        }

        // GET: Admin/NewsUpdates/Create
        public IActionResult Create()
        {
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: Admin/NewsUpdates/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NewsId,Title,Content,PublishedDate,CreatedBy")] NewsUpdate newsUpdate)
        {
            if (ModelState.IsValid)
            {
                _context.Add(newsUpdate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "UserId", newsUpdate.CreatedBy);
            return View(newsUpdate);
        }

        // GET: Admin/NewsUpdates/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsUpdate = await _context.NewsUpdates.FindAsync(id);
            if (newsUpdate == null)
            {
                return NotFound();
            }
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "UserId", newsUpdate.CreatedBy);
            return View(newsUpdate);
        }

        // POST: Admin/NewsUpdates/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NewsId,Title,Content,PublishedDate,CreatedBy")] NewsUpdate newsUpdate)
        {
            if (id != newsUpdate.NewsId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(newsUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsUpdateExists(newsUpdate.NewsId))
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
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "UserId", newsUpdate.CreatedBy);
            return View(newsUpdate);
        }

        // GET: Admin/NewsUpdates/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsUpdate = await _context.NewsUpdates
                .Include(n => n.CreatedByNavigation)
                .FirstOrDefaultAsync(m => m.NewsId == id);
            if (newsUpdate == null)
            {
                return NotFound();
            }

            return View(newsUpdate);
        }

        // POST: Admin/NewsUpdates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var newsUpdate = await _context.NewsUpdates.FindAsync(id);
            if (newsUpdate != null)
            {
                _context.NewsUpdates.Remove(newsUpdate);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NewsUpdateExists(int id)
        {
            return _context.NewsUpdates.Any(e => e.NewsId == id);
        }
    }
}
