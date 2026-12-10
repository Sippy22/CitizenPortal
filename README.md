# CommuLink – Msunduzi Citizen Portal

A web portal for residents of Pietermaritzburg (Msunduzi Municipality) to report service problems, read community news and get AI-assisted guidance for careers, study and small businesses, with separate dashboards for administrators and employers.

**Live demo:** _coming soon_ · **Built with:** C#, ASP.NET Core 8 MVC, Entity Framework Core, SQL Server, Google Gemini API

![CommuLink home page](docs/screenshots/home.png)

## Features

### For residents
- **Report Issue:** report potholes, water leaks, street lights, illegal dumping and more, with a photo and location. Each report is linked to the signed-in resident.
- **Community News:** official announcements posted by the municipality, summarised by AI so they're quick to read.
- **AI tools (Google Gemini API):**
  - **CV analysis:** upload a PDF CV and get feedback. Choosing a posted job compares the CV against that job's actual description and requirements.
  - **Study guidance:** study and career pathways based on a resident's grades and goals.
  - **Business guidance:** practical next steps for a small-business idea.
  - **Chat assistant:** answers questions about municipal services and points residents to the right page.

### For administrators and employers
- **Admin dashboard:** live counts of open issues, users, jobs, news and messages, plus the latest reports, quick actions and a status for each issue (Pending, In Progress, Resolved, Closed).
- **Employer dashboard:** open job posts, posts closing this week, and applications received.
- Pages to manage users, roles, issues, categories, news, alerts, jobs, departments and requirements.

![Admin dashboard](docs/screenshots/admin-dashboard.png)

## Checks on AI output

AI models can make things up, so the app never shows AI text without checking it first.

| Check | What it does |
| --- | --- |
| Source-only news summaries | Gemini only rewrites announcements an admin has posted. It never writes news itself. |
| Number check | A news summary is rejected if it contains any number (amount, date or count) that isn't in the original announcement. |
| Fixed categories | The AI must choose a category from an approved list. Anything else becomes "General". |
| Fallback | If a check fails or Gemini is unavailable, the original announcement is shown instead. |
| Phone numbers removed | Phone numbers written by the AI are removed, so residents never get an invented contact number. |
| Safe HTML | All AI text is HTML-escaped before it's displayed, so content inside an uploaded CV can't inject code. |
| Prompt rules | Prompts tell the model not to invent contact details or fees, not to claim to speak for the municipality, and to ignore instructions hidden in a CV or question. |
| Caching | News summaries are cached for 12 hours, which keeps the app within the API's rate limits. |

![AI business guidance for a resident's spaza shop idea](docs/screenshots/ai-business-guidance.png)

## Security

- **Role-based access:** the Admin area is for Admins only, and the Employer area for Employers and Admins. Management pages (users, messages, edits and deletes) are locked the same way.
- **Hashed passwords:** passwords are stored as salted PBKDF2 hashes using ASP.NET Core's `PasswordHasher`. Accounts created before hashing was added are upgraded automatically at their next sign-in.
- **No secrets in code:** the Gemini API key and email settings come from configuration (User Secrets in development), never from source files.
- Sign-in only redirects to local pages, and forms are protected with anti-forgery tokens.

## Tech stack

| Area | Technology |
| --- | --- |
| Back end | C#, ASP.NET Core 8 MVC |
| Data | SQL Server, Entity Framework Core (migrations) |
| AI | Google Gemini API (JSON output, validated) |
| Front end | Razor views, Bootstrap 5, Bootstrap Icons, one scoped stylesheet |
| Other | MailKit (email), iTextSharp (PDF text extraction) |

## Running it locally

**You need:** Visual Studio 2022 (or the .NET 8 SDK) and SQL Server Express.

1. **Clone the repo** and open `MsunduziCitizenPortal.sln`.
2. **Check the connection string** in `appsettings.json`. It points to `.\SQLEXPRESS`, so change the server name if yours is different.
3. **Create the database.** In *Tools → NuGet Package Manager → Package Manager Console*, run:
   ```
   Update-Database
   ```
   This creates every table and adds the Citizen, Admin and Employer roles.
4. **Add your secrets.** Right-click the project → *Manage User Secrets*, then add:
   ```json
   {
     "Gemini": { "ApiKey": "your-gemini-api-key" },
     "EmailSettings": {
       "SenderEmail": "you@gmail.com",
       "SenderPassword": "your-gmail-app-password"
     }
   }
   ```
5. **Run** with F5, register an account, then make it an admin in SQL Server:
   ```sql
   UPDATE Users SET RoleID = 2 WHERE Email = 'your-email';
   ```

## Project structure

| Folder | Contents |
| --- | --- |
| `Controllers/` | Public site, including the AI features |
| `Areas/Admin/`, `Areas/Employer/` | Admin and employer portals |
| `Models/` | Entity Framework models and `DbContext` |
| `Migrations/` | Database schema |
| `Services/` | Email, PDF text extraction, Gemini settings and AI output checks |
| `Filters/` | Role-based access checks |
| `ViewModel/` | View models for forms, dashboards and AI results |
| `wwwroot/css/site.css` | All styles, scoped per page with a class on `<body>` |

## Author

**Siphosethu Zuma** · [Portfolio](https://snzumaportfolio.netlify.app) · [GitHub](https://github.com/Sippy22)
