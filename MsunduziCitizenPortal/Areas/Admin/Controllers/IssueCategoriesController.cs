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
    public class IssueCategoriesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;

        public IssueCategoriesController(MsunduziCitizenPortalContext context)
        {
            _context = context;
        }

        // GET: Admin/IssueCategories
        public async Task<IActionResult> Index()
        {
            return View(await _context.IssueCategories.ToListAsync());
        }

        // GET: Admin/IssueCategories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueCategory = await _context.IssueCategories
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (issueCategory == null)
            {
                return NotFound();
            }

            return View(issueCategory);
        }

        // GET: Admin/IssueCategories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/IssueCategories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,CategoryName")] IssueCategory issueCategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(issueCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(issueCategory);
        }

        // GET: Admin/IssueCategories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueCategory = await _context.IssueCategories.FindAsync(id);
            if (issueCategory == null)
            {
                return NotFound();
            }
            return View(issueCategory);
        }

        // POST: Admin/IssueCategories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,CategoryName")] IssueCategory issueCategory)
        {
            if (id != issueCategory.CategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(issueCategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IssueCategoryExists(issueCategory.CategoryId))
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
            return View(issueCategory);
        }

        // GET: Admin/IssueCategories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueCategory = await _context.IssueCategories
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (issueCategory == null)
            {
                return NotFound();
            }

            return View(issueCategory);
        }

        // POST: Admin/IssueCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issueCategory = await _context.IssueCategories.FindAsync(id);
            if (issueCategory != null)
            {
                _context.IssueCategories.Remove(issueCategory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IssueCategoryExists(int id)
        {
            return _context.IssueCategories.Any(e => e.CategoryId == id);
        }
    }
}
