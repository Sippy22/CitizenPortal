using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MsunduziCitizenPortal.Controllers
{
    public class NewsUpdatesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly ILogger<NewsUpdatesController> _logger;

        private static readonly string ApiKey = "AIzaSyBnvAI5kCf3RIx4NoPzPP_rv6rYxFcoDOw";
        private static readonly string ApiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={ApiKey}";

        public NewsUpdatesController(
            MsunduziCitizenPortalContext context,
            IPdfTextExtractor pdfTextExtractor,
            ILogger<NewsUpdatesController> logger)
        {
            _context = context;
            _pdfTextExtractor = pdfTextExtractor;
            _logger = logger;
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
        public IActionResult Create()
        {
            ViewData["CreatedBy"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: NewsUpdates/Create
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

        // GET: NewsUpdates/Edit/5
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

        // GET: /NewsUpdates/NewsFeed
        public async Task<IActionResult> NewsFeed()
        {
            var model = new NewsFeedViewModel();

            try
            {
                // Generate news feed items
                model.FeedItems = await GenerateNewsFeedAsync();
                model.LastUpdated = DateTime.Now;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "News Feed Generation Error");
                ViewBag.Error = "Unable to load news feed at this time.";
            }

            return View("NewsFeed", model);
        }

        // POST: /NewsUpdates/RefreshFeed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefreshFeed()
        {
            try
            {
                var feedItems = await GenerateNewsFeedAsync();
                return Json(new
                {
                    success = true,
                    data = feedItems,
                    lastUpdated = DateTime.Now.ToString("dd MMM yyyy HH:mm")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "News Feed Refresh Error");
                return Json(new { success = false, error = ex.Message });
            }
        }

        // Generate news feed items
        private async Task<List<NewsFeedItem>> GenerateNewsFeedAsync()
        {
            var feedItems = new List<NewsFeedItem>();

            // Generate different categories of news
            var headlines = await GenerateCommunityNewsAsync("headlines", "South Africa");
            var developments = await GenerateCommunityNewsAsync("developments", "South Africa");
            var events = await GenerateCommunityNewsAsync("events", "South Africa");
            var updates = await GenerateCommunityNewsAsync("updates", "South Africa");

            // Parse and add to feed items
            feedItems.AddRange(ParseNewsItems(headlines, "Headlines"));
            feedItems.AddRange(ParseNewsItems(developments, "Development"));
            feedItems.AddRange(ParseNewsItems(events, "Events"));
            feedItems.AddRange(ParseNewsItems(updates, "Updates"));

            // Sort by published date (simulated)
            return feedItems.OrderByDescending(x => x.PublishedDate).ToList();
        }

        // Generate specific category news
        private async Task<string> GenerateCommunityNewsAsync(string category, string location)
        {
            var prompt = CreateNewsFeedPrompt(category, location);
            return await GenerateContentAsync(prompt);
        }

        // Create prompt for news feed
        private static string CreateNewsFeedPrompt(string category, string location)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine("You are a community news reporter for Msunduzi Municipality in South Africa.");
            prompt.AppendLine($"Generate 5 {category} news items about community matters in {location}.");

            prompt.AppendLine("\nEach news item must include:");
            prompt.AppendLine("- A catchy headline");
            prompt.AppendLine("- A brief summary (2-3 sentences)");
            prompt.AppendLine("- A category tag");
            prompt.AppendLine("- A location");
            prompt.AppendLine("- A simulated published date (recent)");

            prompt.AppendLine("\nFormat each news item as follows:");
            prompt.AppendLine("---");
            prompt.AppendLine("HEADLINE: [headline here]");
            prompt.AppendLine("SUMMARY: [summary here]");
            prompt.AppendLine("CATEGORY: [category here]");
            prompt.AppendLine("LOCATION: [location here]");
            prompt.AppendLine("DATE: [date here]");
            prompt.AppendLine("---");

            return prompt.ToString();
        }

        // Parse news items from AI response
        private List<NewsFeedItem> ParseNewsItems(string aiResponse, string defaultCategory)
        {
            var items = new List<NewsFeedItem>();

            if (string.IsNullOrEmpty(aiResponse))
                return items;

            var newsBlocks = aiResponse.Split(new[] { "---" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var block in newsBlocks)
            {
                try
                {
                    var item = new NewsFeedItem();
                    var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                    foreach (var line in lines)
                    {
                        if (line.StartsWith("HEADLINE:"))
                            item.Headline = line.Substring(9).Trim();
                        else if (line.StartsWith("SUMMARY:"))
                            item.Summary = line.Substring(8).Trim();
                        else if (line.StartsWith("CATEGORY:"))
                            item.Category = line.Substring(9).Trim();
                        else if (line.StartsWith("LOCATION:"))
                            item.Location = line.Substring(9).Trim();
                        else if (line.StartsWith("DATE:"))
                        {
                            var dateStr = line.Substring(5).Trim();
                            if (DateTime.TryParse(dateStr, out DateTime date))
                                item.PublishedDate = date;
                            else
                                item.PublishedDate = DateTime.Now.AddDays(-new Random().Next(1, 30));
                        }
                    }

                    // Set defaults if missing
                    if (string.IsNullOrEmpty(item.Headline)) continue;
                    if (string.IsNullOrEmpty(item.Category)) item.Category = defaultCategory;
                    if (string.IsNullOrEmpty(item.Location)) item.Location = "South Africa";
                    if (item.PublishedDate == DateTime.MinValue)
                        item.PublishedDate = DateTime.Now.AddDays(-new Random().Next(1, 30));

                    // Generate a unique ID
                    item.Id = Guid.NewGuid().ToString();

                    items.Add(item);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error parsing news item");
                }
            }

            return items;
        }

        // Generate content from Gemini API
        public static async Task<string> GenerateContentAsync(string prompt)
        {
            using HttpClient client = new HttpClient();

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            string jsonString = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(ApiUrl, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return $"Error: {response.StatusCode} - {responseString}";
            }

            try
            {
                using JsonDocument jsonDoc = JsonDocument.Parse(responseString);
                JsonElement root = jsonDoc.RootElement;

                if (root.TryGetProperty("candidates", out JsonElement candidates) &&
                    candidates.GetArrayLength() > 0 &&
                    candidates[0].TryGetProperty("content", out JsonElement contentElement) &&
                    contentElement.TryGetProperty("parts", out JsonElement parts) &&
                    parts.GetArrayLength() > 0)
                {
                    return parts[0].GetProperty("text").GetString();
                }

                return "Error: Unexpected API response format.";
            }
            catch (JsonException ex)
            {
                return $"Error: Failed to parse API response. {ex.Message}";
            }
        }

        private bool NewsUpdateExists(int id)
        {
            return _context.NewsUpdates.Any(e => e.NewsId == id);
        }
    }
}