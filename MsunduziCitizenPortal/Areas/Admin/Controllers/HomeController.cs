using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;

namespace MsunduziCitizenPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private static readonly string[] ClosedStatuses = { "Resolved", "Closed" };

        private readonly MsunduziCitizenPortalContext _context;

        public HomeController(MsunduziCitizenPortalContext context)
        {
            _context = context;
        }

        // GET: Admin  (the admin dashboard)
        public async Task<IActionResult> Index()
        {
            var since = DateTime.Now.AddDays(-30);

            var model = new AdminDashboardViewModel
            {
                TotalIssues = await _context.Issues.CountAsync(),
                OpenIssues = await _context.Issues.CountAsync(i => i.Status == null || !ClosedStatuses.Contains(i.Status)),
                RegisteredUsers = await _context.Users.CountAsync(),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive),
                NewsPosts = await _context.NewsUpdates.CountAsync(),
                ActiveAlerts = await _context.Alerts.CountAsync(a => a.IsActive == true),
                MessagesLast30Days = await _context.ContactMessages.CountAsync(m => m.DateSent >= since),

                // Only the columns the dashboard needs, so issue photos aren't loaded
                RecentIssues = await _context.Issues
                    .OrderByDescending(i => i.DateReported)
                    .ThenByDescending(i => i.IssueId)
                    .Take(6)
                    .Select(i => new RecentIssue
                    {
                        IssueId = i.IssueId,
                        Title = i.Title ?? "(no title)",
                        Category = i.Category.CategoryName ?? "",
                        Location = i.Location ?? "",
                        Status = i.Status ?? "Pending",
                        DateReported = i.DateReported
                    })
                    .ToListAsync(),

                RecentNews = await _context.NewsUpdates
                    .OrderByDescending(n => n.PublishedDate)
                    .ThenByDescending(n => n.NewsId)
                    .Take(5)
                    .Select(n => new RecentNews
                    {
                        NewsId = n.NewsId,
                        Title = n.Title ?? "(no title)",
                        PublishedDate = n.PublishedDate
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
