using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MsunduziCitizenPortal.Controllers
{
    public class EducationalGuidanceController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly ILogger<EducationalGuidanceController> _logger;

        private static readonly string ApiKey = "AIzaSyBnvAI5kCf3RIx4NoPzPP_rv6rYxFcoDOw";
        private static readonly string ApiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={ApiKey}";

        // Pietermaritzburg areas for location selection
        private readonly List<string> _pmbAreas = new()
        {
            "Pietermaritzburg CBD",
            "Scottsville",
            "Northdale",
            "Hayfields",
            "Sobantu",
            "Edendale",
            "Plessislaer",
            "Imbali",
            "Ashburton",
            "Howick",
            "Cedara",
            "Hilton",
            "Wembley"
        };

        // Matric result types
        private readonly List<string> _matricResults = new()
        {
            "Bachelor Pass",
            "Diploma Pass",
            "Higher Certificate Pass",
            "National Senior Certificate",
            "Did not complete matric",
            "Adult Matric"
        };

        public EducationalGuidanceController(
            MsunduziCitizenPortalContext context,
            ILogger<EducationalGuidanceController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /EducationalGuidance
        public IActionResult Index()
        {
            var model = new EducationalGuidanceViewModel
            {
                GradeOptions = GetGradeOptions(),
                MatricResultOptions = GetMatricResultOptions(),
                LocationOptions = GetLocationOptions()
            };

            return View(model);
        }

        // POST: /EducationalGuidance/GetRecommendations
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetRecommendations(EducationalGuidanceViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.GradeOptions = GetGradeOptions();
                    model.MatricResultOptions = GetMatricResultOptions();
                    model.LocationOptions = GetLocationOptions();
                    return View("Index", model);
                }

                var userId = HttpContext.Session.GetInt32("UserId");

                if (userId == null)
                {
                    TempData["ErrorMessage"] = "Please sign in to get educational guidance";
                    return RedirectToAction("SignIn", "Users");
                }

                // Get AI recommendations
                var aiResponse = await GenerateEducationalRecommendationsAsync(model);

                // FORMAT the AI response using the same method as CV analysis
                model.AiRecommendations = FormatEducationResponse(aiResponse);

                // Get local institutions from database
                var localInstitutions = await GetLocalInstitutionsAsync(model.CurrentLocation);
                var institutionsSection = FormatInstitutionsForDisplay(localInstitutions);

                // Add institutions to the formatted response
                model.AiRecommendations += $"\n<div class='analysis-section'>";
                model.AiRecommendations += $"<h4><i class='bi bi-building'></i> Local Educational Institutions in {model.CurrentLocation}</h4>";
                model.AiRecommendations += institutionsSection;
                model.AiRecommendations += "</div>";

                // Save to database
                var profile = new EducationalProfile
                {
                    UserId = userId.Value,
                    Age = model.Age,
                    CurrentLocation = model.CurrentLocation,
                    LastCompletedGrade = model.LastCompletedGrade,
                    MatricResults = model.MatricResults,
                    TertiaryQualification = model.TertiaryQualification,
                    StudyGoal = model.StudyGoal,
                    CareerGoal = model.CareerGoal,
                    Challenges = model.Challenges,
                    AiRecommendations = model.AiRecommendations,
                    CreatedDate = DateTime.Now
                };

                _context.EducationalProfiles.Add(profile);
                await _context.SaveChangesAsync();

                model.GradeOptions = GetGradeOptions();
                model.MatricResultOptions = GetMatricResultOptions();
                model.LocationOptions = GetLocationOptions();
            //    model.HasRecommendations = true;

                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Educational Guidance Error");
                ViewBag.Error = $"Error: {ex.Message}";
                model.GradeOptions = GetGradeOptions();
                model.MatricResultOptions = GetMatricResultOptions();
                model.LocationOptions = GetLocationOptions();
                return View("Index", model);
            }
        }

        // GET: /EducationalGuidance/MyProfiles
        public async Task<IActionResult> MyProfiles()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("SignIn", "Users");
            }

            var profiles = await _context.EducationalProfiles
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            return View(profiles);
        }

        private List<SelectListItem> GetGradeOptions()
        {
            var grades = new List<SelectListItem>();

            for (int grade = 1; grade <= 12; grade++)
            {
                grades.Add(new SelectListItem
                {
                    Value = grade.ToString(),
                    Text = $"Grade {grade}"
                });
            }

            // Add post-matric options
            grades.Add(new SelectListItem { Value = "13", Text = "Post-Matric (Adult Education)" });
            grades.Add(new SelectListItem { Value = "14", Text = "Tertiary Education (College/University)" });

            return grades;
        }

        private List<SelectListItem> GetMatricResultOptions()
        {
            var options = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "-- Select if applicable --" }
            };

            options.AddRange(_matricResults.Select(result =>
                new SelectListItem { Value = result, Text = result }));

            return options;
        }

        private List<SelectListItem> GetLocationOptions()
        {
            return _pmbAreas.Select(area =>
                new SelectListItem { Value = area, Text = area }).ToList();
        }

        private async Task<List<EducationalInstitution>> GetLocalInstitutionsAsync(string location)
        {
            // Check database first
            var institutions = await _context.EducationalInstitutions
                .Where(i => i.IsActive &&
                    (i.Location.Contains(location) || i.Location.Contains("Pietermaritzburg")))
                .ToListAsync();

            // If no institutions in database, return default ones
            if (!institutions.Any())
            {
                return GetDefaultPmbInstitutions();
            }

            return institutions;
        }

        private List<EducationalInstitution> GetDefaultPmbInstitutions()
        {
            return new List<EducationalInstitution>
            {
                new EducationalInstitution
                {
                    Name = "University of KwaZulu-Natal (UKZN)",
                    Type = "University",
                    Location = "Pietermaritzburg",
                    Address = "University Road, Scottsville",
                    ContactNumber = "(033) 260 6111",
                    Website = "https://www.ukzn.ac.za",
                    Programs = "Undergraduate degrees, Postgraduate studies, Research programs"
                },
                new EducationalInstitution
                {
                    Name = "Msunduzi FET College",
                    Type = "FET College",
                    Location = "Pietermaritzburg CBD",
                    Address = "Corner Church & Longmarket Streets",
                    ContactNumber = "(033) 394 1160",
                    Website = "https://www.msunduzifet.edu.za",
                    Programs = "NATED courses, NCV programs, Skills training"
                },
                new EducationalInstitution
                {
                    Name = "Pietermaritzburg Adult Learning Centre",
                    Type = "Adult Education",
                    Location = "Northdale",
                    Address = "1 Mafukuzela Street, Northdale",
                    ContactNumber = "(033) 387 9940",
                    Programs = "Adult Matric, ABET levels, Basic literacy"
                },
                new EducationalInstitution
                {
                    Name = "Eduvos (formerly Pearson Institute)",
                    Type = "Private College",
                    Location = "Pietermaritzburg",
                    Address = "145 Alexandra Road",
                    ContactNumber = "0861 000 467",
                    Website = "https://www.eduvos.com",
                    Programs = "Business, IT, Law, Psychology degrees"
                },
                new EducationalInstitution
                {
                    Name = "Pietermaritzburg Technical College",
                    Type = "Technical College",
                    Location = "Scottsville",
                    Address = "35 Golf Road, Scottsville",
                    ContactNumber = "(033) 386 9320",
                    Programs = "Engineering, Electrical, Mechanical trades"
                }
            };
        }

        private string FormatInstitutionsForDisplay(List<EducationalInstitution> institutions)
        {
            var display = new StringBuilder();
            display.AppendLine("<div class='institutions-list'>");

            foreach (var institution in institutions.Take(5)) // Show top 5
            {
                display.AppendLine("<div class='institution-card mb-3 p-3 border rounded'>");
                display.AppendLine($"<h5 class='text-dark-green mb-2'><i class='bi bi-building me-2'></i>{institution.Name}</h5>");
                display.AppendLine($"<p class='mb-1'><strong>Type:</strong> {institution.Type}</p>");
                display.AppendLine($"<p class='mb-1'><strong>Location:</strong> {institution.Location}</p>");

                if (!string.IsNullOrEmpty(institution.Address))
                    display.AppendLine($"<p class='mb-1'><strong>Address:</strong> {institution.Address}</p>");

                if (!string.IsNullOrEmpty(institution.ContactNumber))
                    display.AppendLine($"<p class='mb-1'><strong>Contact:</strong> {institution.ContactNumber}</p>");

                if (!string.IsNullOrEmpty(institution.Website))
                    display.AppendLine($"<p class='mb-1'><strong>Website:</strong> <a href='{institution.Website}' target='_blank'>{institution.Website}</a></p>");

                if (!string.IsNullOrEmpty(institution.Programs))
                    display.AppendLine($"<p class='mb-0'><strong>Programs:</strong> {institution.Programs}</p>");

                display.AppendLine("</div>");
            }

            display.AppendLine("</div>");
            return display.ToString();
        }

        private static async Task<string> GenerateEducationalRecommendationsAsync(EducationalGuidanceViewModel model)
        {
            var prompt = CreateEducationalPrompt(model);
            return await GenerateContentAsync(prompt);
        }

        private static string CreateEducationalPrompt(EducationalGuidanceViewModel model)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine("You are an educational guidance counselor for Msunduzi Municipality in Pietermaritzburg, South Africa.");
            prompt.AppendLine("Provide personalized educational pathway recommendations based on the user's profile.");

            prompt.AppendLine("\n=== USER PROFILE ===");
            prompt.AppendLine($"Age: {model.Age}");
            prompt.AppendLine($"Location: {model.CurrentLocation}, Pietermaritzburg");
            prompt.AppendLine($"Last Completed Grade: {model.LastCompletedGrade}");

            if (!string.IsNullOrEmpty(model.MatricResults))
                prompt.AppendLine($"Matric Results: {model.MatricResults}");

            if (!string.IsNullOrEmpty(model.TertiaryQualification))
                prompt.AppendLine($"Existing Qualification: {model.TertiaryQualification}");

            prompt.AppendLine($"Study Goal: {model.StudyGoal}");

            if (!string.IsNullOrEmpty(model.CareerGoal))
                prompt.AppendLine($"Career Goal: {model.CareerGoal}");

            if (!string.IsNullOrEmpty(model.Challenges))
                prompt.AppendLine($"Challenges: {model.Challenges}");

            prompt.AppendLine("\n=== INSTRUCTIONS ===");
            prompt.AppendLine("Provide recommendations in this EXACT format with clear sections:");
            prompt.AppendLine("");
            prompt.AppendLine("1. **Assessment of Current Situation**: [Brief assessment based on age, grade, and goals]");
            prompt.AppendLine("2. **Recommended Pathways**:");
            prompt.AppendLine("   • Option 1: [Primary recommended pathway]");
            prompt.AppendLine("   • Option 2: [Alternative pathway]");
            prompt.AppendLine("   • Option 3: [Skills/Short course option]");
            prompt.AppendLine("3. **Funding & Support Options**:");
            prompt.AppendLine("   • NSFAS (National Student Financial Aid Scheme)");
            prompt.AppendLine("   • Municipal bursaries");
            prompt.AppendLine("   • Learnerships and apprenticeships");
            prompt.AppendLine("4. **Next Steps**:");
            prompt.AppendLine("   • [Immediate action 1]");
            prompt.AppendLine("   • [Immediate action 2]");
            prompt.AppendLine("   • [Immediate action 3]");
            prompt.AppendLine("5. **Support Contacts**:");
            prompt.AppendLine("   • Msunduzi Education Department: (033) 392 2000");
            prompt.AppendLine("   • KZN Department of Education: 0800 202 933");
            prompt.AppendLine("   • NSFAS Helpline: 08000 67327");

            prompt.AppendLine("\nMake recommendations practical, specific to Pietermaritzburg, and consider the user's age and educational background.");
            prompt.AppendLine("Use bullet points (•) for lists and **bold** for important terms.");

            return prompt.ToString();
        }

        // SIMPLE FORMATTING METHOD (modified for education)
        private string FormatEducationResponse(string aiResponse)
        {
            if (string.IsNullOrEmpty(aiResponse))
                return "<div class='recommendations-content'><p>No recommendations available.</p></div>";

            // Clean up the text
            aiResponse = aiResponse.Replace("\r\n", "\n").Replace("\r", "\n");

            var formatted = new StringBuilder();
            formatted.AppendLine("<div class='recommendations-content'>");

            var lines = aiResponse.Split('\n');
            var inList = false;
            var inOrderedList = false;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                // Handle sections with numbers (like "1. Assessment")
                if (trimmed.StartsWith("1. **Assessment") || trimmed.StartsWith("1. Assessment"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("<div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-clipboard-check'></i> Assessment of Current Situation</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("2. **Recommended") || trimmed.StartsWith("2. Recommended"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-signpost-split'></i> Recommended Pathways</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("3. **Funding") || trimmed.StartsWith("3. Funding"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-cash-coin'></i> Funding & Support Options</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("4. **Next Steps") || trimmed.StartsWith("4. Next Steps"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-list-task'></i> Next Steps</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                else if (trimmed.StartsWith("5. **Support") || trimmed.StartsWith("5. Support"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    if (inOrderedList) formatted.AppendLine("</ol>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-telephone'></i> Support Contacts</h4>");
                    inList = false;
                    inOrderedList = false;
                }
                // Handle sub-options within Recommended Pathways
                else if (trimmed.StartsWith("Option 1:") || trimmed.StartsWith("Option 2:") || trimmed.StartsWith("Option 3:"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    formatted.AppendLine($"<h5 class='mt-3 mb-2'>{trimmed}</h5>");
                    inList = false;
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
                // Handle numbered lists (for Next Steps)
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

        private string FormatBoldText(string text)
        {
            // Handle **bold** text
            return Regex.Replace(
                text,
                @"\*\*(.*?)\*\*",
                "<strong>$1</strong>"
            );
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
                return $"Error getting recommendations. Please try again later.";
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

                return "Could not generate recommendations. Please try again.";
            }
            catch (JsonException)
            {
                return "Error processing recommendations. Please try again.";
            }
        }
    }
}