using Microsoft.EntityFrameworkCore;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.Services;

var builder = WebApplication.CreateBuilder(args);

// Gemini API key comes from configuration (User Secrets in development), never from source code
GeminiSettings.ApiKey = builder.Configuration["Gemini:ApiKey"] ?? string.Empty;

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Session services - ADD THIS LINE
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure Entity Framework Core
builder.Services.AddDbContext<MsunduziCitizenPortalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Email Service
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();
// Add this line in your services configuration
builder.Services.AddScoped<IPdfTextExtractor, PdfTextExtractor>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Add Session middleware - IMPORTANT: This must come AFTER UseRouting and BEFORE UseEndpoints
app.UseSession();


app.UseEndpoints(endpoints =>
{
    // Map the admin area with a specific pattern
    endpoints.MapAreaControllerRoute(
        name: "admin",
        areaName: "Admin",
        pattern: "Admin/{controller=Home}/{action=Index}/{id?}");


    // Map the admin area with a specific pattern
    endpoints.MapAreaControllerRoute(
        name: "Employer",
        areaName: "Employer",
        pattern: "Employer/{controller=Home2}/{action=Index}/{id?}");

    // Map the default non-area route
    endpoints.MapControllerRoute(
          name: "default",
          pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.Run();
