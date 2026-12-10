using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Filters;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.Services;
using MsunduziCitizenPortal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace MsunduziCitizenPortal.Controllers
{
    public class UsersController : Controller
    {
        private readonly MsunduziCitizenPortalContext _context;
        private readonly IEmailService _emailSender;
        private readonly ILogger<UsersController> _logger;
        public UsersController(MsunduziCitizenPortalContext context, ILogger<UsersController> logger, IEmailService emailSender)
        {
            _context = context;
            _logger = logger;
            _emailSender = emailSender;
        }

        // GET: Users  (admins only: lists every account)
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Index()
        {
            var msunduziCitizenPortalContext = _context.Users.Include(u => u.Role);
            return View(await msunduziCitizenPortalContext.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> resetPassword(string email)
        {
            // Get the "Citizen" role
            var citizenRole = await _context.Users
                .FirstOrDefaultAsync(r => r.Email == email);

            TempData["SuccessMessage"] = "Password rest !,Please check your email";


            return View();
        }
        [HttpGet]
        public IActionResult SignIn(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // Clears the session and returns to the home page
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have signed out.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignInViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == model.Email);

                if (existingUser != null &&
                    PasswordSecurity.Verify(existingUser, existingUser.Password, model.Password, out var needsUpgrade))
                {
                    // Accounts from before passwords were hashed get upgraded on their next sign-in
                    if (needsUpgrade)
                    {
                        existingUser.Password = PasswordSecurity.Hash(existingUser, model.Password);
                        await _context.SaveChangesAsync();
                    }

                    TempData["SuccessMessage"] = $"Welcome back, {existingUser.FirstName}!";
                    HttpContext.Session.SetInt32("UserId", existingUser.UserId);

                    // Only follow local return URLs, so the sign-in page can't redirect to another site
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);

                    return existingUser.Role?.RoleName switch
                    {
                        Roles.Admin => RedirectToAction("Index", "Home", new { area = "Admin" }),
                        Roles.Employer => RedirectToAction("Index", "Home2", new { area = "Employer" }),
                        _ => RedirectToAction("Index", "Home")
                    };
                }

                TempData["ErrorMessage"] = "Invalid email or password";
            }

            return View(model);
        }

        // GET: Users/Details/5
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId");
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        /* [HttpPost]
         [ValidateAntiForgeryToken]
         public async Task<IActionResult> Create([Bind("UserId,FirstName,LastName,Email,Phone,Password,RoleId")] User user)
         {
             // Get the "Citizen" role
             var citizenRole = await _context.Roles
                 .FirstOrDefaultAsync(r => r.RoleName == "Citizen");

             if (citizenRole == null)
             {
                 ModelState.AddModelError("", "Citizen role not found.");
                 return View(user);
             }

             // Assign citizen role
             user.RoleId = citizenRole.RoleId;

             if (ModelState.IsValid)
             {
                 _context.Add(user);
                 await _context.SaveChangesAsync();

                 // Now we have the saved user with UserId
                 var fullName = $"{user.FirstName} {user.LastName}";



                         // Send the signup confirmation email - FIXED: Correct method name
                         await _emailSender.SendSignUpConfirmationEmail(

                     Name: fullName,
                     Email: user.Email
                 );





                 // Generate a simple GUID token - FIXED: Create instance first
              /*   var tokenService = new TokenService();
                 var token = tokenService.GenerateTokenForUser(user.UserId.ToString());


                 var welcomeLink = Url.Action(
                     action: "Index",
                     controller: "Home",
                     values: new { userId = user.UserId, token = token },
                     protocol: HttpContext.Request.Scheme
                 );

                 var safeLink = HtmlEncoder.Default.Encode(welcomeLink);*/

        // Send the signup confirmation email - FIXED: Correct method name
        /*   await _emailSender.SendSignUpConfirmationEmail(

               Name: fullName,
               Email: user.Email
           );*/

        //       return RedirectToAction(nameof(Index));
        //  }

        // If we got this far, something failed; redisplay form
        //  return View(user);
        //  }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,FirstName,LastName,Email,Phone,Password,RoleId")] User user)
        {
            // Log entry point
            _logger.LogInformation("🚀 CREATE ACTION STARTED");
            _logger.LogInformation(($"📝 User data received: {user.FirstName} {user.LastName}, Email: {user.Email}"));

            try
            {
                // Get the "Citizen" role
                _logger.LogInformation(("🔍 Searching for Citizen role..."));
                var citizenRole = await _context.Roles
                    .FirstOrDefaultAsync(r => r.RoleName == "Citizen");

                if (citizenRole == null)
                {
                    _logger.LogInformation(("❌ CITIZEN ROLE NOT FOUND!"));
                    ModelState.AddModelError("", "Citizen role not found.");
                    return View(user);
                }

                _logger.LogInformation(($"✅ Citizen role found: {citizenRole.RoleId}"));

                // Assign citizen role
                user.RoleId = citizenRole.RoleId;
                _logger.LogInformation(($"🔧 Role assigned: {user.RoleId}"));
                // If your User model has a Role navigation property, set it too
                user.Role = citizenRole; // ADD THIS LINE

                // CLEAR THE ROLE VALIDATION ERROR
                ModelState.Remove("Role");
                ModelState.Remove("RoleId");



                // Log ModelState validation
                _logger.LogInformation(($"📋 ModelState IsValid: {ModelState.IsValid}"));
                if (!ModelState.IsValid)
                {
                    _logger.LogInformation("❌ MODEL STATE ERRORS:");
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        _logger.LogInformation(($"   - {error.ErrorMessage}"));
                    }
                }

                // Stop duplicate accounts before the database rejects them
                if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "An account with this email already exists. Please sign in instead.");
                }

                if (ModelState.IsValid)
                {
                    _logger.LogInformation(("💾 Attempting to save user to database..."));

                    // Never store the password itself, only a salted hash
                    user.Password = PasswordSecurity.Hash(user, user.Password ?? "");
                    _context.Add(user);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation(($"✅ USER SAVED SUCCESSFULLY! UserId: {user.UserId}"));
                    _logger.LogInformation(($"📧 User email: {user.Email}"));

                    // Now we have the saved user with UserId
                    var fullName = $"{user.FirstName} {user.LastName}";
                    _logger.LogInformation(($"👤 Full name: {fullName}"));

                    try
                    {
                        _logger.LogInformation(("📧 Attempting to send signup confirmation email..."));

                        // Send the signup confirmation email
                        await _emailSender.SendSignUpConfirmationEmail(
                            Name: fullName,
                            Email: user.Email
                        );

                        _logger.LogInformation(("✅ EMAIL SENT SUCCESSFULLY!"));
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogInformation(($"❌ EMAIL SENDING FAILED: {emailEx.Message}"));
                        _logger.LogInformation(($"📞 Stack trace: {emailEx.StackTrace}"));

                        // Continue even if email fails - don't break the user creation
                        TempData["WarningMessage"] = "Account created but welcome email failed to send.";
                    }

                    TempData["SuccessMessage"] = $"Account created successfully for {user.FirstName}! Please sign in.";
                    return RedirectToAction(nameof(SignIn));
                }
                else
                {
                    _logger.LogInformation(("❌ MODEL STATE INVALID - RETURNING TO VIEW"));
                    return View(user);
                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation(($"💥 UNEXPECTED ERROR: {ex.Message}"));
                _logger.LogInformation(($"📞 Stack trace: {ex.StackTrace}"));

                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
                return View(user);
            }
        }

        // GET: Users/Edit/5
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId", user.RoleId);
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,FirstName,LastName,Email,Phone,Password,RoleId")] User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }

            ModelState.Remove("Role");
            user.Password = await PasswordForUpdateAsync(user);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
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
            ViewData["RoleId"] = new SelectList(_context.Roles, "RoleId", "RoleId", user.RoleId);
            return View(user);
        }

        // GET: Users/Delete/5
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [RequireRole(Roles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Blank password on the edit form = keep the current one; anything else is hashed.
        private async Task<string?> PasswordForUpdateAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Password))
            {
                return await _context.Users
                    .AsNoTracking()
                    .Where(u => u.UserId == user.UserId)
                    .Select(u => u.Password)
                    .FirstOrDefaultAsync();
            }

            return PasswordSecurity.Hash(user, user.Password);
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
