using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Filters;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace MsunduziCitizenPortal.Controllers
{
    public class NewsUpdatesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly ILogger<NewsUpdatesController> _logger;
        private readonly IMemoryCache _cache;

        // Set from configuration ("Gemini:ApiKey") at startup; see Services/GeminiSettings.cs
        private static string ApiKey => MsunduziCitizenPortal.Services.GeminiSettings.ApiKey;
        private static string ApiUrl => MsunduziCitizenPortal.Services.GeminiSettings.Endpoint;

        public NewsUpdatesController(
            MsunduziCitizenPortalContext context,
            IPdfTextExtractor pdfTextExtractor,
            ILogger<NewsUpdatesController> logger,
            IMemoryCache cache)
        {
            _context = context;
            _pdfTextExtractor = pdfTextExtractor;
            _logger = logger;
            _cache = cache;
        }

        // GET: NewsUpdates
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.NewsUpdates.Include(n => n.CreatedByNavigation);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: NewsUpdates/Details/5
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

        // GET: NewsUpdates/Create
        [RequireRole(Roles.Admin)]
        public IActionResult Create()
        {
            var now = DateTime.Now;
            var currentUserId = HttpContext.Session.GetInt32("UserId");

            LoadAuthors(currentUserId);
            return View(new NewsUpdate
            {
                // Defaults: published now, posted by whoever is signed in
                PublishedDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
                CreatedBy = currentUserId
            });
        }

        // POST: NewsUpdates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Create([Bind("NewsId,Title,Content,PublishedDate,CreatedBy")] NewsUpdate newsUpdate)
        {
            if (string.IsNullOrWhiteSpace(newsUpdate.Title))
                ModelState.AddModelError(nameof(NewsUpdate.Title), "Please enter a title.");
            if (string.IsNullOrWhiteSpace(newsUpdate.Content))
                ModelState.AddModelError(nameof(NewsUpdate.Content), "Please write the announcement.");
            newsUpdate.PublishedDate ??= DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Add(newsUpdate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            LoadAuthors(newsUpdate.CreatedBy);
            return View(newsUpdate);
        }

        // GET: NewsUpdates/Edit/5
        [RequireRole(Roles.Admin)]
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

        // POST: NewsUpdates/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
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

        // GET: NewsUpdates/Delete/5
        [RequireRole(Roles.Admin)]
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

        // POST: NewsUpdates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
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

        // ------------------------------------------------------------------
        // Community news feed
        //
        // The feed shows the official announcements admins post in the
        // NewsUpdates table. Gemini is only asked to rewrite each one as a
        // short headline and summary. Every AI result is checked before it is
        // shown, and if a check fails the original announcement is shown
        // instead. Dates always come from the database, never from the AI.
        // ------------------------------------------------------------------

        private const int FeedSize = 20;
        private const int MaxHeadlineLength = 100;
        private const int MaxSummaryLength = 400;
        private const int MaxContentSentToAi = 3000;
        private static readonly TimeSpan SummaryCacheTime = TimeSpan.FromHours(12);
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        // GET: /NewsUpdates/NewsFeed
        public async Task<IActionResult> NewsFeed()
        {
            var model = new NewsFeedViewModel { LastUpdated = DateTime.Now };

            try
            {
                var announcements = await _context.NewsUpdates
                    .AsNoTracking()
                    .Where(n => n.Title != null && n.Title != "" && n.Content != null && n.Content != "")
                    .OrderByDescending(n => n.PublishedDate)
                    .ThenByDescending(n => n.NewsId)
                    .Take(FeedSize)
                    .ToListAsync();

                model.FeedItems = await BuildFeedItemsAsync(announcements);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "News feed error");
                ViewBag.Error = "Unable to load the news feed at this time.";
            }

            return View("NewsFeed", model);
        }

        private async Task<List<NewsFeedItem>> BuildFeedItemsAsync(List<NewsUpdate> announcements)
        {
            var summaries = new Dictionary<int, AiNewsSummary>();
            var needSummary = new List<NewsUpdate>();

            // Reuse summaries made earlier, so Gemini isn't called on every page view.
            foreach (var announcement in announcements)
            {
                if (_cache.TryGetValue(SummaryCacheKey(announcement), out AiNewsSummary? cached) && cached != null)
                    summaries[announcement.NewsId] = cached;
                else
                    needSummary.Add(announcement);
            }

            if (needSummary.Count > 0)
            {
                var fresh = await SummariseWithGeminiAsync(needSummary);
                foreach (var announcement in needSummary)
                {
                    if (fresh.TryGetValue(announcement.NewsId, out var summary))
                    {
                        summaries[announcement.NewsId] = summary;
                        _cache.Set(SummaryCacheKey(announcement), summary, SummaryCacheTime);
                    }
                }
            }

            return announcements.Select(announcement =>
                summaries.TryGetValue(announcement.NewsId, out var summary)
                    ? new NewsFeedItem
                    {
                        NewsId = announcement.NewsId,
                        Headline = summary.Headline,
                        Summary = summary.Summary,
                        Category = summary.Category,
                        PublishedDate = announcement.PublishedDate,
                        IsAiSummary = true
                    }
                    : OriginalAnnouncement(announcement)).ToList();
        }

        // Fallback: the announcement exactly as the admin wrote it.
        private static NewsFeedItem OriginalAnnouncement(NewsUpdate announcement) => new NewsFeedItem
        {
            NewsId = announcement.NewsId,
            Headline = announcement.Title!.Trim(),
            Summary = Shorten(announcement.Content!.Trim(), MaxSummaryLength),
            Category = "General",
            PublishedDate = announcement.PublishedDate,
            IsAiSummary = false
        };

        // The key changes when the announcement is edited, so edits get a new summary.
        private static string SummaryCacheKey(NewsUpdate announcement) =>
            $"news-summary:{announcement.NewsId}:{(announcement.Title + "\n" + announcement.Content).GetHashCode()}";

        private async Task<Dictionary<int, AiNewsSummary>> SummariseWithGeminiAsync(List<NewsUpdate> announcements)
        {
            var accepted = new Dictionary<int, AiNewsSummary>();

            if (string.IsNullOrWhiteSpace(ApiKey))
            {
                _logger.LogWarning("Gemini API key is not set; showing original announcements.");
                return accepted;
            }

            var input = announcements.Select(a => new
            {
                id = a.NewsId,
                title = a.Title,
                content = Shorten(a.Content!, MaxContentSentToAi)
            });

            var prompt = new StringBuilder();
            prompt.AppendLine("You rewrite official announcements from Msunduzi Municipality (Pietermaritzburg, South Africa) for a community news feed.");
            prompt.AppendLine("Rules:");
            prompt.AppendLine("- Use ONLY facts stated in the announcement. Never add names, numbers, amounts, dates, places or quotes that are not in it.");
            prompt.AppendLine("- headline: plain and factual, at most 12 words.");
            prompt.AppendLine("- summary: 1 or 2 plain sentences, at most 60 words.");
            prompt.AppendLine($"- category: exactly one of: {string.Join(", ", NewsFeedViewModel.AllowedCategories)}.");
            prompt.AppendLine("Return a JSON array with one object per announcement, in this shape:");
            prompt.AppendLine("[{\"id\": 1, \"headline\": \"...\", \"summary\": \"...\", \"category\": \"...\"}]");
            prompt.AppendLine();
            prompt.AppendLine("Announcements (JSON):");
            prompt.AppendLine(JsonSerializer.Serialize(input));

            string? responseText;
            try
            {
                responseText = await GenerateJsonAsync(prompt.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini request failed; showing original announcements.");
                return accepted;
            }

            if (string.IsNullOrWhiteSpace(responseText))
                return accepted;

            List<AiNewsSummaryDto>? results;
            try
            {
                results = JsonSerializer.Deserialize<List<AiNewsSummaryDto>>(
                    StripCodeFence(responseText),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Gemini returned invalid JSON; showing original announcements.");
                return accepted;
            }

            var byId = announcements.ToDictionary(a => a.NewsId);

            foreach (var result in results ?? new List<AiNewsSummaryDto>())
            {
                if (!byId.TryGetValue(result.Id, out var source) || accepted.ContainsKey(result.Id))
                    continue; // unknown or repeated id

                var problem = CheckSummary(result, source);
                if (problem != null)
                {
                    _logger.LogWarning("AI summary for news {NewsId} rejected: {Problem}", result.Id, problem);
                    continue;
                }

                var category = NewsFeedViewModel.AllowedCategories
                    .FirstOrDefault(c => c.Equals(result.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                    ?? "General";

                accepted[result.Id] = new AiNewsSummary(result.Headline!.Trim(), result.Summary!.Trim(), category);
            }

            return accepted;
        }

        // Returns null when the summary passes every check, otherwise the reason it failed.
        private static string? CheckSummary(AiNewsSummaryDto result, NewsUpdate source)
        {
            if (string.IsNullOrWhiteSpace(result.Headline) || string.IsNullOrWhiteSpace(result.Summary))
                return "headline or summary is empty";

            if (result.Headline.Length > MaxHeadlineLength)
                return "headline is too long";

            if (result.Summary.Length > MaxSummaryLength)
                return "summary is too long";

            // Every number the AI wrote (amounts, counts, dates) must appear in the original.
            var originalDigits = Regex.Matches(source.Title + " " + source.Content, @"\d+")
                .Select(m => m.Value)
                .ToHashSet();

            foreach (Match number in Regex.Matches(result.Headline + " " + result.Summary, @"\d+"))
            {
                if (!originalDigits.Contains(number.Value))
                    return $"contains the number {number.Value}, which is not in the announcement";
            }

            return null;
        }

        private static string Shorten(string text, int maxLength) =>
            text.Length <= maxLength ? text : text[..maxLength].TrimEnd() + "…";

        private static string StripCodeFence(string text)
        {
            var trimmed = text.Trim();
            if (!trimmed.StartsWith("```"))
                return trimmed;

            var firstLineEnd = trimmed.IndexOf('\n');
            var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            return firstLineEnd > 0 && lastFence > firstLineEnd
                ? trimmed[(firstLineEnd + 1)..lastFence].Trim()
                : trimmed;
        }

        // Calls Gemini and asks for a JSON response. Returns the response text.
        private static async Task<string?> GenerateJsonAsync(string prompt)
        {
            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } },
                generationConfig = new { responseMimeType = "application/json", temperature = 0.2 }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            using var response = await Http.PostAsync(ApiUrl, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini returned {(int)response.StatusCode}: {responseString}");

            using var jsonDoc = JsonDocument.Parse(responseString);
            var root = jsonDoc.RootElement;

            if (root.TryGetProperty("candidates", out var candidates) &&
                candidates.GetArrayLength() > 0 &&
                candidates[0].TryGetProperty("content", out var contentElement) &&
                contentElement.TryGetProperty("parts", out var parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out var text))
            {
                return text.GetString();
            }

            return null;
        }

        private sealed record AiNewsSummary(string Headline, string Summary, string Category);

        private sealed class AiNewsSummaryDto
        {
            public int Id { get; set; }
            public string? Headline { get; set; }
            public string? Summary { get; set; }
            public string? Category { get; set; }
        }

        // Fills the "Posted by" list with readable names instead of user numbers.
        private void LoadAuthors(int? selectedUserId)
        {
            var authors = _context.Users
                .AsNoTracking()
                .ToList()
                .OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
                .Select(u => new
                {
                    u.UserId,
                    Name = $"{u.FirstName} {u.LastName}".Trim() + (string.IsNullOrWhiteSpace(u.Email) ? "" : $" ({u.Email})")
                })
                .ToList();

            ViewData["CreatedBy"] = new SelectList(authors, "UserId", "Name", selectedUserId);
        }

        private bool NewsUpdateExists(int id)
        {
            return _context.NewsUpdates.Any(e => e.NewsId == id);
        }
    }
}