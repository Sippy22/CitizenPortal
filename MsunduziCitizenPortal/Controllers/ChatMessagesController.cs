using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MsunduziCitizenPortal.Controllers
{
    public class ChatMessagesController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly ILogger<ChatMessagesController> _logger;


        private static readonly string ApiKey = "AIzaSyBnvAI5kCf3RIx4NoPzPP_rv6rYxFcoDOw";
        private static readonly string ApiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={ApiKey}";


        public ChatMessagesController(MsunduziCitizenPortalContext context, ILogger<ChatMessagesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: ChatMessages/Chat
        public IActionResult Chat()
        {
            // FIX: Always return a non-null model
            var model = new AIassistanceViewModel
            {
                ChatHistory = new List<ChatMessageViewModel>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Chat(string message, string selectedService)
        {
            try
            {
                string userQuestion = !string.IsNullOrEmpty(message) ? message : selectedService;

                if (string.IsNullOrEmpty(userQuestion))
                {
                    ViewBag.Error = "Please enter a message or select a service.";
                    return View(new AIassistanceViewModel());
                }

                string prompt = $@"
You are an AI assistant for Msunduzi Municipality in South Africa. 
Your role is to help residents with municipal services and queries.

USER QUERY: {userQuestion}

Please provide a helpful, professional response about municipal services.

Response:";

                string responseText = await GenerateContentAsync(prompt);

                // DEBUG: Show the actual error in the response
                if (responseText.StartsWith("Error:"))
                {
                    // TEMPORARY: Show the actual error for debugging
                    ViewBag.Error = $"API Error: {responseText}";

                    // Use mock response temporarily so you can see it works
                    string mockResponse = GetMockResponse(userQuestion);
                    var debugModel = new AIassistanceViewModel
                    {
                        Question = userQuestion,
                        Answer = mockResponse + " [DEBUG: " + responseText + "]",
                        ChatHistory = new List<ChatMessageViewModel>
                {
                    new ChatMessageViewModel { Text = userQuestion, Type = "user" },
                    new ChatMessageViewModel { Text = mockResponse, Type = "bot" }
                }
                    };
                    return View("Chat", debugModel);
                }

                var chatHistory = new List<ChatMessageViewModel>
        {
            new ChatMessageViewModel { Text = userQuestion, Type = "user" },
            new ChatMessageViewModel { Text = responseText, Type = "bot" }
        };

                var model = new AIassistanceViewModel
                {
                    Question = userQuestion,
                    Answer = responseText,
                    ChatHistory = chatHistory
                };

                return View("Chat", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Chat method");
                ViewBag.Error = $"An error occurred: {ex.Message}";
                return View(new AIassistanceViewModel());
            }
        }

        // Temporary mock for testing
        private string GetMockResponse(string userQuestion)
        {
            if (userQuestion.Contains("water leak", StringComparison.OrdinalIgnoreCase))
                return "To report a water leak, call (033) 392 2000. Provide your address and contact details.";
            else if (userQuestion.Contains("pothole", StringComparison.OrdinalIgnoreCase))
                return "To report a pothole, provide the location and call (033) 392 2000.";
            else if (userQuestion.Contains("electricity", StringComparison.OrdinalIgnoreCase))
                return "For electricity faults, call (033) 392 2555 immediately.";
            else if (userQuestion.Contains("building plan", StringComparison.OrdinalIgnoreCase))
                return "For building plans, visit Town Planning at 83 Langalibalele Street.";
            else
                return "Thank you for contacting Msunduzi Municipality. How can I assist you?";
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
                    new
                    {
                        text = prompt
                    }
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







        // GET: ChatMessages
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.ChatMessages.Include(c => c.User);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        // GET: ChatMessages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatMessage = await _context.ChatMessages
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.ChatId == id);
            if (chatMessage == null)
            {
                return NotFound();
            }

            return View(chatMessage);
        }

        // GET: ChatMessages/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }


        // GET: ChatMessages/Create
        // GET: ChatMessages/Create
    
     
        // POST: ChatMessages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChatId,UserId,Sender,MessageText,Timestamp")] ChatMessage chatMessage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chatMessage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", chatMessage.UserId);
            return View(chatMessage);
        }

        // GET: ChatMessages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatMessage = await _context.ChatMessages.FindAsync(id);
            if (chatMessage == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", chatMessage.UserId);
            return View(chatMessage);
        }

        // POST: ChatMessages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChatId,UserId,Sender,MessageText,Timestamp")] ChatMessage chatMessage)
        {
            if (id != chatMessage.ChatId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chatMessage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChatMessageExists(chatMessage.ChatId))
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
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", chatMessage.UserId);
            return View(chatMessage);
        }

        // GET: ChatMessages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatMessage = await _context.ChatMessages
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.ChatId == id);
            if (chatMessage == null)
            {
                return NotFound();
            }

            return View(chatMessage);
        }

        // POST: ChatMessages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chatMessage = await _context.ChatMessages.FindAsync(id);
            if (chatMessage != null)
            {
                _context.ChatMessages.Remove(chatMessage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChatMessageExists(int id)
        {
            return _context.ChatMessages.Any(e => e.ChatId == id);
        }
    }
}
