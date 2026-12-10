# Msunduzi Citizen Portal

A web portal for residents of the Msunduzi Municipality (Pietermaritzburg) to report service issues, read municipal news, see municipal job posts and get AI-assisted guidance.

## Features

- **Citizen services:** report issues (potholes, water leaks, street lights and more), view alerts and news, contact the municipality
- **AI features (Google Gemini API):**
  - CV analysis: extracts text from an uploaded PDF CV and gives feedback against a selected municipal job
  - Educational guidance: personalised study pathways from a user's grades and goals
  - Business guidance: feedback on a business idea
  - Citizen chat assistant
  - News content generation
- **Admin area:** manage users, roles, issues, issue categories, jobs, alerts, news and messages
- **Employer area:** manage departments, jobs, job types and requirements
- Email notifications (MailKit / SMTP)

## Tech stack

C# · ASP.NET Core 8 MVC · Entity Framework Core · SQL Server · Bootstrap 5 · Google Gemini API · MailKit · iTextSharp (PDF text extraction)

## Running it locally

**Requirements:** Visual Studio 2022 (or the .NET 8 SDK) and SQL Server Express.

1. **Connection string.** `appsettings.json` points to `.\SQLEXPRESS`. Change the server name if yours is different.
2. **Create the database.** In Visual Studio, open *Tools → NuGet Package Manager → Package Manager Console* and run:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   This creates every table and adds the Citizen, Admin and Employer roles.
3. **Add your secrets.** Right-click the project → *Manage User Secrets* and add:
   ```json
   {
     "Gemini": { "ApiKey": "your-gemini-api-key" },
     "EmailSettings": {
       "SenderEmail": "you@gmail.com",
       "SenderPassword": "your-gmail-app-password"
     }
   }
   ```
   Secrets are never stored in the repository.
4. Press **F5** to run.

## Project structure

| Folder | Contents |
| --- | --- |
| `Controllers/` | Public site controllers, including the AI features |
| `Areas/Admin/`, `Areas/Employer/` | Admin and employer back offices |
| `Models/` | Entity Framework models and `DbContext` |
| `ViewModel/` | View models for forms and AI results |
| `Services/`, `Interfaces/` | Email, PDF text extraction and Gemini settings |
| `wwwroot/css/site.css` | All site styles, scoped per page with a class on `<body>` |
