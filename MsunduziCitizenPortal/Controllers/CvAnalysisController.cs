using Microsoft.AspNetCore.Mvc;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using System.Text;
using System.Text.Json;

namespace MsunduziCitizenPortal.Controllers
{
    public class CvAnalysisController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly ILogger<CvAnalysisController> _logger;

        private static readonly string ApiKey = "AIzaSyBnvAI5kCf3RIx4NoPzPP_rv6rYxFcoDOw";
        private static readonly string ApiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={ApiKey}";

        public CvAnalysisController(
            MsunduziCitizenPortalContext context,
            IPdfTextExtractor pdfTextExtractor,
            ILogger<CvAnalysisController> logger)
        {
            _context = context;
            _pdfTextExtractor = pdfTextExtractor;
            _logger = logger;
        }

        // GET: /CvAnalysis
        public IActionResult Index()
        {
            var jobs = _context.Jobs
                .Where(j => j.IsActive)
                .Select(j => j.Title)
                .Distinct()
                .ToList();

            ViewBag.JobTitles = jobs;
            return View(new CvAnalysisViewModel());
        }

        // POST: /CvAnalysis/Analyze
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Analyze(CvAnalysisViewModel model)
        {
            try
            {
                // Basic validation
                if (model.CvFile == null || model.CvFile.Length == 0)
                {
                    ViewBag.Error = "Please upload a PDF file";
                    ViewBag.JobTitles = GetJobTitles();
                    return View("Index", model);
                }

                // Check file type
                var fileExtension = Path.GetExtension(model.CvFile.FileName).ToLower();
                if (fileExtension != ".pdf")
                {
                    ViewBag.Error = "Only PDF files are supported";
                    ViewBag.JobTitles = GetJobTitles();
                    return View("Index", model);
                }

                // Extract text from PDF
                var cvText = await _pdfTextExtractor.ExtractTextFromPdf(model.CvFile);

                if (string.IsNullOrWhiteSpace(cvText))
                {
                    ViewBag.Error = "Could not extract text from the PDF.";
                    ViewBag.JobTitles = GetJobTitles();
                    return View("Index", model);
                }

                // Limit text length for API
                if (cvText.Length > 5000)
                {
                    cvText = cvText.Substring(0, 5000) + "... [truncated]";
                }

                // Get analysis from Gemini
                var aiResponse = await GenerateCVAnalysisAsync(cvText, model.JobTitle);

                // FORMAT the AI response
                model.AnalysisResult = FormatAiResponse(aiResponse);

                ViewBag.JobTitles = GetJobTitles();
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CV Analysis Error");
                ViewBag.Error = $"Error: {ex.Message}";
                ViewBag.JobTitles = GetJobTitles();
                return View("Index", model);
            }
        }

        private List<string> GetJobTitles()
        {
            return _context.Jobs
                .Where(j => j.IsActive)
                .Select(j => j.Title)
                .Distinct()
                .ToList();
        }

        private static async Task<string> GenerateCVAnalysisAsync(string cvText, string jobTitle = "")
        {
            var prompt = CreateCVAnalysisPrompt(cvText, jobTitle);
            return await GenerateContentAsync(prompt);
        }

        private static string CreateCVAnalysisPrompt(string cvText, string jobTitle)
        {
            var prompt = new StringBuilder();

            prompt.AppendLine("You are a professional CV consultant for Msunduzi Municipality job applicants.");
            prompt.AppendLine("Analyze this CV and provide practical improvement suggestions.");

            prompt.AppendLine("\n=== CV TEXT ===");
            prompt.AppendLine(cvText);
            prompt.AppendLine("=== END CV ===");

            if (!string.IsNullOrEmpty(jobTitle))
            {
                prompt.AppendLine($"\nJob being applied for: {jobTitle}");
            }

            prompt.AppendLine("\nProvide response in this format:");
            prompt.AppendLine("1. **Strengths**: [List strengths]");
            prompt.AppendLine("2. **Areas to Improve**: [List improvements]");
            prompt.AppendLine("3. **Key Recommendations**: [3 main suggestions]");
            prompt.AppendLine("4. **Action Steps**: [Specific actions to take]");

            return prompt.ToString();
        }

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

            Console.WriteLine($"Making request to API with key: {ApiKey}");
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

        // SIMPLE FORMATTING METHOD
        private string FormatAiResponse(string aiResponse)
        {
            if (string.IsNullOrEmpty(aiResponse))
                return "<div class='cv-analysis-simple'><p>No analysis available.</p></div>";

            // Clean up the text
            aiResponse = aiResponse.Replace("\r\n", "\n").Replace("\r", "\n");

            var formatted = new StringBuilder();
            formatted.AppendLine("<div class='cv-analysis-simple'>");

            var lines = aiResponse.Split('\n');
            var inList = false;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                // Handle sections
                if (trimmed.StartsWith("1. Strengths:") || trimmed.StartsWith("1. **Strengths**"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    formatted.AppendLine("<div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-check-circle'></i> Key Strengths</h4>");
                    inList = false;
                }
                else if (trimmed.StartsWith("2. Areas to Improve:") || trimmed.StartsWith("2. **Areas to Improve**"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-tools'></i> Areas to Improve</h4>");
                    inList = false;
                }
                else if (trimmed.StartsWith("3. Key Recommendations:") || trimmed.StartsWith("3. **Key Recommendations**"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-lightbulb'></i> Key Recommendations</h4>");
                    inList = false;
                }
                else if (trimmed.StartsWith("4. Action Steps:") || trimmed.StartsWith("4. **Action Steps**"))
                {
                    if (inList) formatted.AppendLine("</ul>");
                    formatted.AppendLine("</div><div class='analysis-section'>");
                    formatted.AppendLine("<h4><i class='bi bi-list-task'></i> Action Steps</h4>");
                    inList = false;
                }
                // Handle bullet points
                else if (trimmed.StartsWith("•") || trimmed.StartsWith("- ") || trimmed.StartsWith("* "))
                {
                    if (!inList)
                    {
                        formatted.AppendLine("<ul>");
                        inList = true;
                    }
                    var content = trimmed.Substring(2).Trim();
                    formatted.AppendLine($"<li>{FormatBoldText(content)}</li>");
                }
                // Handle numbered items
                else if (trimmed.StartsWith("1.") || trimmed.StartsWith("2.") || trimmed.StartsWith("3.") || trimmed.StartsWith("4.") || trimmed.StartsWith("5."))
                {
                    if (!inList)
                    {
                        formatted.AppendLine("<ol>");
                        inList = true;
                    }
                    var match = System.Text.RegularExpressions.Regex.Match(trimmed, @"^\d+\.\s*(.+)");
                    if (match.Success)
                    {
                        formatted.AppendLine($"<li>{FormatBoldText(match.Groups[1].Value)}</li>");
                    }
                }
                else
                {
                    if (inList)
                    {
                        formatted.AppendLine("</ul>");
                        inList = false;
                    }
                    formatted.AppendLine($"<p>{FormatBoldText(trimmed)}</p>");
                }
            }

            if (inList) formatted.AppendLine("</ul>");
            formatted.AppendLine("</div></div>");

            return formatted.ToString();
        }

        private string FormatBoldText(string text)
        {
            // Handle **bold** text
            return System.Text.RegularExpressions.Regex.Replace(
                text,
                @"\*\*(.*?)\*\*",
                "<strong>$1</strong>"
            );
        }
    }
}