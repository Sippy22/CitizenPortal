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
    public class IssuesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;

        public IssuesController(MsunduziCitizenPortalContext context)
        {
            _context = context;
        }

        // GET: Admin/Issues
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.Issues.Include(i => i.Category).Include(i => i.User);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: Admin/Issues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issue = await _context.Issues
                .Include(i => i.Category)
                .Include(i => i.User)
                .FirstOrDefaultAsync(m => m.IssueId == id);
            if (issue == null)
            {
                return NotFound();
            }

            return View(issue);
        }

        // GET: Admin/Issues/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.IssueCategories, "CategoryId", "CategoryId");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: Admin/Issues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IssueId,UserId,CategoryId,Title,Description,Location,Status,ImageUrl,DateReported")] Issue issue)
        {
            if (ModelState.IsValid)
            {
                _context.Add(issue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.IssueCategories, "CategoryId", "CategoryId", issue.CategoryId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", issue.UserId);
            return View(issue);
        }

        // GET: Admin/Issues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.IssueCategories, "CategoryId", "CategoryId", issue.CategoryId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", issue.UserId);
            return View(issue);
        }

        // POST: Admin/Issues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IssueId,UserId,CategoryId,Title,Description,Location,Status,ImageUrl,DateReported")] Issue issue)
        {
            if (id != issue.IssueId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(issue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IssueExists(issue.IssueId))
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
            ViewData["CategoryId"] = new SelectList(_context.IssueCategories, "CategoryId", "CategoryId", issue.CategoryId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", issue.UserId);
            return View(issue);
        }

        // GET: Admin/Issues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issue = await _context.Issues
                .Include(i => i.Category)
                .Include(i => i.User)
                .FirstOrDefaultAsync(m => m.IssueId == id);
            if (issue == null)
            {
                return NotFound();
            }

            return View(issue);
        }

        // POST: Admin/Issues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue != null)
            {
                _context.Issues.Remove(issue);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IssueExists(int id)
        {
            return _context.Issues.Any(e => e.IssueId == id);
        }
    }
}
