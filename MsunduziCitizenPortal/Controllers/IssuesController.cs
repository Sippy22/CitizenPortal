using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Filters;
using MsunduziCitizenPortal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MsunduziCitizenPortal.Controllers
{
    public class IssuesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly ILogger<IssuesController> _logger;
        public IssuesController(MsunduziCitizenPortalContext context, ILogger<IssuesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Issues
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.Issues.Include(i => i.Category).Include(i => i.User);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: Issues/Details/5
        [RequireRole(Roles.Admin)]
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

        // GET: Issues/Create
        /*  public IActionResult Create()
          {


             ViewData["CategoryId"] = new SelectList(_context.IssueCategories, "CategoryId", "CategoryName");
             ViewData["UserId"] = new SelectList(_context.Users, "UserId", "FirstName");
              return View();
          }*/
        // GET: Issues/Create  (residents must be signed in, so each report has a real reporter)
        [RequireRole(Roles.Citizen, Roles.Admin, Roles.Employer)]
        public async Task<IActionResult> Create()
        {
            try
            {
                await RepopulateViewData();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in Create GET: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading the form. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        // POST: Issues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Issues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Citizen, Roles.Admin, Roles.Employer)]
        public async Task<IActionResult> Create(Issue issue)
        {
            try
            {
                _logger.LogInformation("=== Starting Issue Creation ===");

                // The reporter is always the signed-in user, never a value from the form
                issue.UserId = HttpContext.Session.GetInt32("UserId")!.Value;
                ModelState.Remove(nameof(Issue.UserId));

                // Set default values
                issue.Status = "Pending";
                issue.DateReported = DateTime.Now;

                // Handle image conversion from base64 to byte array
                if (!string.IsNullOrEmpty(issue.ImageBase64))
                {
                    _logger.LogInformation("Processing image data...");

                    try
                    {
                        // Convert base64 string to byte array
                        string base64Data = issue.ImageBase64;

                        // Remove data URL prefix if present
                        if (base64Data.Contains(","))
                        {
                            base64Data = base64Data.Split(',')[1];
                        }

                        // Remove any whitespace
                        base64Data = base64Data.Trim();

                        // Validate base64 string
                        if (base64Data.Length % 4 != 0)
                        {
                            // Pad the base64 string if necessary
                            base64Data = base64Data.PadRight(base64Data.Length + (4 - base64Data.Length % 4) % 4, '=');
                        }

                        issue.ImageUrl = Convert.FromBase64String(base64Data);
                        _logger.LogInformation($"Image processed successfully. Size: {issue.ImageUrl?.Length ?? 0} bytes");
                    }
                    catch (FormatException ex)
                    {
                        _logger.LogError($"Base64 format error: {ex.Message}");
                        ModelState.AddModelError("ImageBase64", "Invalid image format. Please upload a valid image.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Image processing error: {ex.Message}");
                        ModelState.AddModelError("ImageBase64", "Error processing image. Please try again.");
                    }
                }
                else
                {
                    _logger.LogInformation("No image data provided");
                }

                // Log issue details
                _logger.LogInformation("Issue Details:");
                _logger.LogInformation($"Title: {issue.Title}");
                _logger.LogInformation($"Description: {issue.Description}");
                _logger.LogInformation($"Location: {issue.Location}");
                _logger.LogInformation($"Status: {issue.Status}");
                _logger.LogInformation($"DateReported: {issue.DateReported}");
                _logger.LogInformation($"CategoryId: {issue.CategoryId}");
                _logger.LogInformation($"UserId: {issue.UserId}");
                _logger.LogInformation($"Image Data Present: {!string.IsNullOrEmpty(issue.ImageBase64)}");
                _logger.LogInformation($"Image Bytes Length: {issue.ImageUrl?.Length ?? 0}");

                // Clear model state errors for navigation properties that we don't want to validate
                ModelState.Remove("User");
                ModelState.Remove("Category");

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Add(issue);
                        await _context.SaveChangesAsync();

                        _logger.LogInformation($"Issue created successfully with ID: {issue.IssueId}");

                        // Show success message
                        TempData["SuccessMessage"] = "Thank you! Your issue has been reported.";
                        return RedirectToAction(nameof(Create));
                    }
                    catch (DbUpdateException dbEx)
                    {
                        _logger.LogError($"Database error: {dbEx.Message}");
                        if (dbEx.InnerException != null)
                        {
                            _logger.LogError($"Inner exception: {dbEx.InnerException.Message}");
                        }
                        ModelState.AddModelError("", "Unable to save changes to database. Please check if the selected user and category exist.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Unexpected error: {ex.Message}");
                        ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
                    }
                }
                else
                {
                    _logger.LogWarning("Model validation failed");
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        _logger.LogWarning($"Validation error: {error.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Critical error in Create action: {ex.Message}");
                ModelState.AddModelError("", "A critical error occurred. Please try again.");
            }

            // Repopulate dropdowns if we need to return to the view
            await RepopulateViewData(issue.CategoryId, issue.UserId);
            return View(issue);
        }

        private async Task RepopulateViewData(int? categoryId = null, int? userId = null)
        {
            try
            {
                ViewData["CategoryId"] = new SelectList(
                    await _context.IssueCategories.ToListAsync(),
                    "CategoryId",
                    "CategoryName",
                    categoryId);

                // No user list here: the reporter is the signed-in user
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error repopulating view data: {ex.Message}");
                // Fallback to empty lists
                ViewData["CategoryId"] = new SelectList(new List<IssueCategory>());
            }
        }

        // GET: Issues/Edit/5
        [RequireRole(Roles.Admin)]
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

        // POST: Issues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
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

        // GET: Issues/Delete/5
        [RequireRole(Roles.Admin)]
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

        // POST: Issues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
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
