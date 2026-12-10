using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;

namespace MsunduziCitizenPortal.Areas.Employer.Controllers
{
    [Area("Employer")]
    public class Home2Controller : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;

        public Home2Controller(MsunduziCitizenPortalContext context)
        {
            _context = context;
        }

        // GET: Employer  (the employer dashboard)
        public async Task<IActionResult> Index()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var inAWeek = today.AddDays(7);
            var lastWeek = DateTime.Now.AddDays(-7);

            var model = new EmployerDashboardViewModel
            {
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive && (j.ClosingDate == null || j.ClosingDate >= today)),
                ClosingThisWeek = await _context.Jobs.CountAsync(j => j.IsActive && j.ClosingDate >= today && j.ClosingDate <= inAWeek),
                TotalApplications = await _context.Applications.CountAsync(),
                NewApplications = await _context.Applications.CountAsync(a => a.SubmittedDate >= lastWeek),
                Departments = await _context.Departments.CountAsync(),
                Employers = await _context.Employers.CountAsync(),

                RecentJobs = await _context.Jobs
                    .OrderByDescending(j => j.PostedDate)
                    .ThenByDescending(j => j.JobId)
                    .Take(8)
                    .Select(j => new EmployerJobRow
                    {
                        JobId = j.JobId,
                        Title = j.Title,
                        Department = j.Department != null ? j.Department.DepartmentName : "",
                        Location = j.Location,
                        Applications = j.Applications.Count,
                        ClosingDate = j.ClosingDate,
                        IsActive = j.IsActive
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}