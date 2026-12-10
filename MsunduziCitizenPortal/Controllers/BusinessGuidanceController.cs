using Microsoft.AspNetCore.Mvc;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MsunduziCitizenPortal.Controllers
{
    public class BusinessGuidanceController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly ILogger<BusinessGuidanceController> _logger;

        // Set from configuration ("Gemini:ApiKey") at startup; see Services/GeminiSettings.cs
        private static string ApiKey => MsunduziCitizenPortal.Services.GeminiSettings.ApiKey;
        private static string ApiUrl => MsunduziCitizenPortal.Services.GeminiSettings.Endpoint;


        // Predefined business categories for Msunduzi
        private readonly List<BusinessCategory> _businessCategories = new()
        {
            new BusinessCategory { CategoryId = 1, CategoryName = "Retail Store", Description = "General merchandise, groceries, clothing, etc." },
            new BusinessCategory { CategoryId = 2, CategoryName = "Food & Restaurant", Description = "Restaurants, food trucks, catering services" },
            new BusinessCategory { CategoryId = 3, CategoryName = "Services", Description = "Hair salon, repair services, cleaning services" },
            new BusinessCategory { CategoryId = 4, CategoryName = "Agriculture", Description = "Farming, livestock, agricultural products" },
            new BusinessCategory { CategoryId = 5, CategoryName = "Tourism & Hospitality", Description = "Accommodation, tour guiding, cultural experiences" },
            new BusinessCategory { CategoryId = 6, CategoryName = "Technology", Description = "IT services, software development, digital services" },
            new BusinessCategory { CategoryId = 7, CategoryName = "Manufacturing", Description = "Small-scale production, crafts, goods manufacturing" },
            new BusinessCategory { CategoryId = 8, CategoryName = "Transport", Description = "Taxi services, delivery, logistics" }
        };

        public BusinessGuidanceController(
            MsunduziCitizenPortalContext context,
            ILogger<BusinessGuidanceController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /BusinessGuidance
        public IActionResult Index()
        {
            var model = new BusinessGuidanceViewModel
            {
                AvailableCategories = _businessCategories
            };

            return View(model);
        }

        // POST: /BusinessGuidance/GetGuidance
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetGuidance(BusinessGuidanceViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.AvailableCategories = _businessCategories;
                    return View("Index", model);
                }

                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null)
                {
                    TempData["ErrorMessage"] = "Please sign in to get business guidance";
                    return RedirectToAction("SignIn", "Users");
                }

                // Get AI guidance
                var aiResponse = await GenerateBusinessGuidanceAsync(
                    model.SelectedCategory,
                    model.BusinessDescription);

                // FORMAT the AI response using the new formatting method
                model.AiGuidance = FormatBusinessResponse(aiResponse);

                // Save to database
                var businessIdea = new BusinessIdea
                {
                    UserId = userId.Value,
                    BusinessCategory = model.SelectedCategory,
                    BusinessDescription = model.BusinessDescription,
                    AiGuidance = model.AiGuidance,
                    SubmittedDate = DateTime.Now
                };

                _context.BusinessIdeas.Add(businessIdea);
                await _context.SaveChangesAsync();

                model.AvailableCategories = _businessCategories;
                // HasGuidance is computed property - don't set it directly
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Business Guidance Error");
                ViewBag.Error = $"Error: {ex.Message}";
                model.AvailableCategories = _businessCategories;
                return View("Index", model);
            }
        }

        // GET: /BusinessGuidance/MyIdeas
        public async Task<IActionResult> MyIdeas()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("SignIn", "Users");
            }

            var ideas = await _context.BusinessIdeas
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.SubmittedDate)
                .ToListAsync();

            return View(ideas);
        }

        private static async Task<string> GenerateBusinessGuidanceAsync(string category, string description)
        {
            var prompt = CreateBusinessGuidancePrompt(category, description);
            return await GenerateContentAsync(prompt);
        }

        private static string CreateBusinessGuidancePrompt(string category, string description)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine("You give general guidance to people starting a small business in Pietermaritzburg (Msunduzi), South Africa.");
            prompt.AppendLine(MsunduziCitizenPortal.Services.AiOutputSafety.PromptRules);
            prompt.AppendLine("Provide practical, actionable guidance for starting a business in this category.");

            prompt.AppendLine("\n=== BUSINESS DETAILS ===");
            prompt.AppendLine($"Category: {category}");
            prompt.AppendLine($"Business Idea: {description}");

            prompt.AppendLine("\n=== INSTRUCTIONS ===");
            prompt.AppendLine("Provide guidance in this EXACT format with clear sections:");
            prompt.AppendLine("");
            prompt.AppendLine("1. **Registration Requirements**:");
            prompt.AppendLine("   • [List specific registration requirements]");
            prompt.AppendLine("   • [Include CIPC, SARS, etc.]");
            prompt.AppendLine("");
            prompt.AppendLine("2. **Licenses & Permits Needed**:");
            prompt.AppendLine("   • [List required licenses]");
            prompt.AppendLine("   • [Include municipal permits]");
            prompt.AppendLine("");
            prompt.AppendLine("3. **Funding Options**:");
            prompt.AppendLine("   • [List funding sources]");
            prompt.AppendLine("   • [Include government programs]");
            prompt.AppendLine("");
            prompt.AppendLine("4. **Location Advice**:");
            prompt.AppendLine("   • [Location recommendations]");
            prompt.AppendLine("   • [Target areas in Pietermaritzburg]");
            prompt.AppendLine("");
            prompt.AppendLine("5. **Common Pitfalls to Avoid**:");
            prompt.AppendLine("   • [List common mistakes]");
            prompt.AppendLine("   • [How to avoid them]");
            prompt.AppendLine("");
            prompt.AppendLine("6. **Municipal Support Available**:");
            prompt.AppendLine("   • [Msunduzi support programs]");
            prompt.AppendLine("   • [Local business resources]");
            prompt.AppendLine("");
            prompt.AppendLine("7. **Important Contacts**:");
            prompt.AppendLine("   • [Organisations to contact, by name and official website only. No phone numbers or addresses.]");

            prompt.AppendLine("\nMake guidance specific to Msunduzi Municipality and practical for small businesses.");
            prompt.AppendLine("Use bullet points (•) for lists and **bold** for important terms.");

            return prompt.ToString();
        }

        private static async Task<string> GenerateContentAsync(string prompt)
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
                return $"Error getting guidance. Please try again later.";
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

                return "Could not generate guidance. Please try again.";
            }
            catch (JsonException)
            {
                return "Error processing guidance. Please try again.";
            }
        }

        // UPDATED: Format business guidance to match CV/Education format
        private string FormatBusinessResponse(string aiResponse)
        {
            if (string.IsNullOrEmpty(aiResponse))
                return "<div class='business-guidance-content'><p>No guidance available.</p></div>";

            // Clean up the text
            aiResponse = aiResponse.Replace("\r\n", "\n").Replace("\r", "\n");

            var formatted = new StringBuilder();
            formatted.AppendLine("<div class='business-guidance-content'>");

            var lines = aiResponse.Split('\n');
            var inList = false;
            var inOrderedList = false;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                // Handle sections with numbers (like "1. Registration Requirements")
                if (trimmed.StartsWith("1. **Registration") || trimmed.StartsWith("1. Registration"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("<div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-file-text'></i> Registration Requirements</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("2. **Licenses") || trimmed.StartsWith("2. Licenses"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-shield-check'></i> Licenses & Permits Needed</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("3. **Funding") || trimmed.StartsWith("3. Funding"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-cash-coin'></i> Funding Options</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("4. **Location") || trimmed.StartsWith("4. Location"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-geo-alt'></i> Location Advice</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("5. **Common Pitfalls") || trimmed.StartsWith("5. Common Pitfalls"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-exclamation-triangle'></i> Common Pitfalls to Avoid</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("6. **Municipal Support") || trimmed.StartsWith("6. Municipal Support"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-building'></i> Municipal Support Available</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("7. **Important Contacts") || trimmed.StartsWith("7. Important Contacts"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-telephone'></i> Important Contacts</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                // Handle bullet points
                else if (trimmed.StartsWith("•") || trimmed.StartsWith("- ") || trimmed.StartsWith("* "))
                {
                    if (!inList)
                    {
                        formatted.AppendLine("<ul>");
                        inList = true;
                        inOrderedList = false;
                    }
                    var content = trimmed.Substring(2).Trim();
                    formatted.AppendLine($"<li>{FormatBoldText(content)}</li>");
                }
                // Handle numbered lists
                else if (Regex.IsMatch(trimmed, @"^[0-9]+\.\s"))
                {
                    if (!inOrderedList)
                    {
                        formatted.AppendLine("<ol>");
                        inOrderedList = true;
                        inList = false;
                    }
                    var content = Regex.Replace(trimmed, @"^[0-9]+\.\s*", "");
                    formatted.AppendLine($"<li>{FormatBoldText(content)}</li>");
                }
                else
                {
                    if (inList)
                    {
                        formatted.AppendLine("</ul>");
                        inList = false;
                    }
                    if (inOrderedList)
                    {
                        formatted.AppendLine("</ol>");
                        inOrderedList = false;
                    }
                    // Only add paragraph if it's not just whitespace or special characters
                    if (!string.IsNullOrWhiteSpace(trimmed) && trimmed.Length > 2)
                    {
                        formatted.AppendLine($"<p>{FormatBoldText(trimmed)}</p>");
                    }
                }
            }

            if (inList) formatted.AppendLine("</ul>");
            if (inOrderedList) formatted.AppendLine("</ol>");
            formatted.AppendLine("</div>");

            return formatted.ToString();
        }

        // Every line of AI text goes through here: phone numbers removed, HTML escaped, **bold** kept.
        private string FormatBoldText(string text) => MsunduziCitizenPortal.Services.AiOutputSafety.ToSafeHtml(text);
    }
}