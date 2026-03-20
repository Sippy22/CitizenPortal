using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;

namespace MsunduziCitizenPortal.Areas.Employer.Controllers
{
    [Area("Employer")]
    public class JobsController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly ILogger<JobsController> _logger;
        public JobsController(MsunduziCitizenPortalContext context, ILogger<JobsController> logger  )
        {
            _context = context;
            _logger = logger;
        }

        // GET: Employer/Jobs
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.Jobs.Include(j => j.Department).Include(j => j.Employer).Include(j => j.JobType).Include(j => j.Requirements);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: Employer/Jobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Department)
                .Include(j => j.Employer)
                .Include(j => j.JobType)
                .Include(j => j.Requirements)
                .FirstOrDefaultAsync(m => m.JobId == id);
            if (job == null)
            {
                return NotFound();
            }

            var Application = new ApplicationViewModel
            {

                Job = job,

            };
            return View(Application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(  string DocumentType, IFormFile file, int id)
        {
            // Get current user ID from session
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please sign in first";
                return RedirectToAction("SignIn", "Users");
            }

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file";
                return RedirectToAction("Details", "Jobs", new { id = id });
            }

            try
            {
                // Convert file to byte array (simple way)
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);

                // Save document to database
                var document = new ApplicantDocument
                {
                    UserId = userId.Value,
                    DocumentType = DocumentType,
                    FileName = file.FileName,
                    FileContent = memoryStream.ToArray(),
                    UploadedDate = DateTime.Now
                };

                _context.ApplicantDocuments.Add(document);
                await _context.SaveChangesAsync();

                // Automatically create an application if it doesn't exist
                var existingApp = await _context.Applications
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.JobId == id);

                if (existingApp == null)
                {
                    // Create new application
                    var application = new Application
                    {
                        UserId = userId.Value,
                        JobId = id,
                        Status = "Applied",
                        SubmittedDate = DateTime.Now
                    };

                    _context.Applications.Add(application);
                    await _context.SaveChangesAsync();

                    // Link document to application
                    var documentMap = new ApplicationDocumentMap
                    {
                        ApplicationId = application.ApplicationId,
                        DocumentId = document.DocumentId
                    };

                    _context.ApplicationDocumentMaps.Add(documentMap);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Link document to existing application
                    var documentMap = new ApplicationDocumentMap
                    {
                        ApplicationId = existingApp.ApplicationId,
                        DocumentId = document.DocumentId
                    };

                    _context.ApplicationDocumentMaps.Add(documentMap);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Document uploaded and application submitted!";
                return RedirectToAction("Details", "Jobs", new { id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload error");
                TempData["ErrorMessage"] = "Error uploading file";
                return RedirectToAction("Details", "Jobs", new { id = id});
            }
        }
        private async Task HandleDocumentUploads(int applicationId, int userId, ApplicationViewModel applicationViewModel)
        {
            var files = Request.Form.Files;

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    // Validate file size (max 5MB)
                    const long maxFileSize = 5 * 1024 * 1024; // 5MB
                    if (file.Length > maxFileSize)
                    {
                        throw new Exception($"File {file.FileName} exceeds maximum size of 5MB.");
                    }

                    // Validate file type
                    var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        throw new Exception($"File type {extension} is not allowed. Allowed types: PDF, DOC, DOCX, JPG, JPEG, PNG");
                    }

                    using var memoryStream = new MemoryStream();
                    await file.CopyToAsync(memoryStream);

                    // Get document type from form or use default
                    var documentType = Request.Form["DocumentType"];
                    if (string.IsNullOrEmpty(documentType))
                    {
                        // Try to infer from filename or use a default
                        documentType = InferDocumentType(file.FileName);
                    }

                    var applicantDocument = new ApplicantDocument
                    {
                        UserId = userId,
                        DocumentType = documentType,
                        FileName = Path.GetFileNameWithoutExtension(file.FileName),
                        FileContent = memoryStream.ToArray(),
                        UploadedDate = DateTime.Now
                    };

                    _context.ApplicantDocuments.Add(applicantDocument);
                    await _context.SaveChangesAsync();

                    // Create the mapping
                    var documentMap = new ApplicationDocumentMap
                    {
                        ApplicationId = applicationId,
                        DocumentId = applicantDocument.DocumentId
                    };

                    _context.ApplicationDocumentMaps.Add(documentMap);
                    await _context.SaveChangesAsync();
                }
            }
        }

        private string InferDocumentType(string fileName)
        {
            fileName = fileName.ToLowerInvariant();

            if (fileName.Contains("cv") || fileName.Contains("resume"))
                return "CV";
            else if (fileName.Contains("id") || fileName.Contains("passport"))
                return "ID Copy";
            else if (fileName.Contains("certificate") || fileName.Contains("cert"))
                return "Certificate";
            else if (fileName.Contains("academic") || fileName.Contains("transcript"))
                return "Academic Record";
            else
                return "Other";
        }












        // GET: Employer/Jobs/Create
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewData["EmployerId"] = new SelectList(_context.Employers, "EmployerId", "EmployerName");
            ViewData["JobTypeId"] = new SelectList(_context.JobTypes, "JobTypeId", "TypeName");

            return View();
        }

        // POST: Employer/Jobs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JobId,Title,DepartmentId,EmployerId,Description,Location,JobTypeId,SalaryRange,ClosingDate,ContactEmail,ApplicationLink,IsActive")] Job job)
        {
            try
            {
                // Log start
                _logger.LogInformation("=== CREATE JOB POST FIRED ===");

                // Auto set posted date
                job.PostedDate = DateOnly.FromDateTime(DateTime.Now);
                _logger.LogInformation("PostedDate set to: {PostedDate}", job.PostedDate);

                // Remove PostedDate from model validation
                ModelState.Remove("PostedDate");

                // Log incoming form values
                _logger.LogInformation("Incoming Job Values:");
                _logger.LogInformation("Title: {Title}", job.Title);
                _logger.LogInformation("DepartmentId: {DepartmentId}", job.DepartmentId);
                _logger.LogInformation("EmployerId: {EmployerId}", job.EmployerId);
                _logger.LogInformation("Description: {Description}", job.Description);
                _logger.LogInformation("Location: {Location}", job.Location);
                _logger.LogInformation("JobTypeId: {JobTypeId}", job.JobTypeId);
                _logger.LogInformation("SalaryRange: {SalaryRange}", job.SalaryRange);
                _logger.LogInformation("ClosingDate: {ClosingDate}", job.ClosingDate);
                _logger.LogInformation("ContactEmail: {ContactEmail}", job.ContactEmail);
                _logger.LogInformation("ApplicationLink: {ApplicationLink}", job.ApplicationLink);

                // Log model state errors
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("MODEL STATE INVALID — Listing Errors:");

                    foreach (var entry in ModelState)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            _logger.LogError("Key: {Key} — Error: {Error}", entry.Key, error.ErrorMessage);
                        }
                    }
                }

                // If valid → save
                if (ModelState.IsValid)
                {
                    _logger.LogInformation("ModelState Valid — Saving to database...");

                    _context.Add(job);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Job saved successfully with ID: {ID}", job.JobId);

                    return RedirectToAction(nameof(Index));
                }

                // DROPDOWNS — Log potential NULL issues
                _logger.LogInformation("Repopulating dropdown lists...");

                ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", job.DepartmentId);
                ViewData["EmployerId"] = new SelectList(_context.Employers, "EmployerId", "EmployerName", job.EmployerId);
                ViewData["JobTypeId"] = new SelectList(_context.JobTypes, "JobTypeId", "TypeName", job.JobTypeId);

                _logger.LogInformation("Dropdowns repopulated successfully.");

                return View(job);
            }
            catch (Exception ex)
            {
                // Log the real exception
                _logger.LogError(ex, "Exception thrown in Job Create POST.");

                ModelState.AddModelError("", "An internal error occurred. Check logs for details.");
                return View(job);
            }
        }


        // GET: Employer/Jobs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentId", job.DepartmentId);
            ViewData["EmployerId"] = new SelectList(_context.Employers, "EmployerId", "EmployerId", job.EmployerId);
            ViewData["JobTypeId"] = new SelectList(_context.JobTypes, "JobTypeId", "JobTypeId", job.JobTypeId);
         
            return View(job);
        }

        // POST: Employer/Jobs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JobId,Title,DepartmentId,EmployerId,Description,RequirementsId,Location,JobTypeId,SalaryRange,ClosingDate,PostedDate,ContactEmail,ApplicationLink,IsActive")] Job job)
        {
            if (id != job.JobId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(job);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobExists(job.JobId))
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
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentId", job.DepartmentId);
            ViewData["EmployerId"] = new SelectList(_context.Employers, "EmployerId", "EmployerId", job.EmployerId);
            ViewData["JobTypeId"] = new SelectList(_context.JobTypes, "JobTypeId", "JobTypeId", job.JobTypeId);
      
            return View(job);
        }

        // GET: Employer/Jobs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Department)
                .Include(j => j.Employer)
                .Include(j => j.JobType)
                .Include(j => j.Requirements)
                .FirstOrDefaultAsync(m => m.JobId == id);
            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // POST: Employer/Jobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job != null)
            {
                _context.Jobs.Remove(job);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.JobId == id);
        }
    }
}
