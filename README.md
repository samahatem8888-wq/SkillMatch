# SkillMatch — Career Development Platform

A web application that helps a university student see what skills they have, what a chosen career path still
requires, which internships already fit them, and what to learn next, in order.

SkillMatch is a team project for the Software Engineering course at E-JUST.

## What it does

The system has six modules:

| Module | What it does | Where the code is |
| --- | --- | --- |
| Account Management | Register, log in, log out, update the profile name. Students and admins see different navigation. | `Controllers/AccountController.cs`, `Views/Account`, `Business/Services.cs` |
| CV Management and Parsing | Upload a CV (PDF, DOCX or TXT, up to 5 MB), extract its text, review the skills found in it and confirm or reject them. Mark one CV as current; deleting a CV deletes its stored file. | `Controllers/CvController.cs`, `Views/Cv`, `Business/Support.cs`, `DataAccess/Repositories.cs` |
| Skill Gap Analysis | Compare the saved skills with the skills a career path requires and show required, matched and missing skills. | `Controllers/SkillGapController.cs`, `Views/SkillGap` |
| Internship Matching | List the internships where the student has at least one required skill, with company, deadline and the matching skills. | `Controllers/InternshipController.cs`, `Views/Internship` |
| Learning Roadmap | Turn the missing skills into a saved roadmap with one ordered step per skill. | `Controllers/RoadmapController.cs`, `Views/Roadmap` |
| Admin Management | An admin adds, updates and deletes internship opportunities. | `Controllers/AdminController.cs`, `Views/Admin` |

What it deliberately does not do: it does not submit internship applications, create employer accounts,
schedule interviews, host courses, take payments, or call an external internship or CV-parsing service.
CV parsing runs inside the app.

## Stack

| Layer | What is used |
| --- | --- |
| Server | ASP.NET Core MVC on .NET 8 (C#) |
| Pages | Razor views (`.cshtml`) that render HTML, plus one controller per module |
| Styling | Hand-written CSS in `wwwroot/css/site.css` and `Views/Shared/_Layout.cshtml.css`. No CSS framework and no build step; `wwwroot/lib` holds the Bootstrap, jQuery and jQuery Validation files that came with the ASP.NET Core template. |
| Client-side | Plain JavaScript: `wwwroot/js/account.js` validates the register and login forms in the browser, `wwwroot/js/site.js` shows upload progress on the CV form. |
| Data | EF Core 8 with SQL Server, code first. The database and the setup data are created on first run. |
| Authentication | Cookie authentication; passwords are stored as hashes with the ASP.NET Core Identity password hasher, never as text. |
| File parsing | PdfPig for PDF, Open XML SDK for DOCX, plain UTF-8 reading for TXT. |
| CV files | Stored on disk under `App_Data/CvFiles` behind a file-storage adapter. |

### How a request moves through the code

```text
Browser
  -> Controllers and Razor views        (Presentation)
  -> AccountService, CvService, SkillGapService,
     InternshipMatchingService,
     RoadmapService, AdminService       (Business)
  -> Repositories, FileStorageAdapter,
     ErrorLogger                        (Data access)
  -> SQL Server database SkillMatch
     and CV files in App_Data/CvFiles
```

| Folder | What is in it |
| --- | --- |
| `Domain` | The seven entities (User, CV, Skill, CareerPath, Internship, Roadmap, RoadmapStep) plus the UserSkill link |
| `Business` | Services, repository interfaces, the CV parser and the password hasher |
| `DataAccess` | EF Core context, repositories, file storage, error logger, setup data |
| `Controllers` | One controller per module, plus the home page |
| `Views` | Student and admin pages |
| `Models` | The error view model |
| `wwwroot` | CSS, JavaScript, favicon and the template's library files |

## Running it locally

Prerequisites:

- .NET 8 SDK
- SQL Server (Developer, Express or LocalDB) on the same machine
- Windows, because the connection string uses integrated security

Steps:

1. Clone the repository.
2. Check the connection string in `appsettings.json`. The default is
   `Server=localhost;Database=SkillMatch;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`,
   which uses your Windows account against a local SQL Server instance. For LocalDB, use
   `Server=(localdb)\MSSQLLocalDB;Database=SkillMatch;Trusted_Connection=True;TrustServerCertificate=True`.
3. Restore and run:

   ```bash
   dotnet restore
   dotnet run
   ```

   You can also open `SkillMatch.sln` in Visual Studio and press F5.

4. Open `http://localhost:7290`.

On the first run the app creates the `SkillMatch` database and loads the setup data: 20 skills, 6 career paths
(Frontend Developer, Backend Developer, Data Analyst, Mobile Developer, UI/UX Designer, Cybersecurity Analyst),
4 sample internships and one admin account.

Admin login for the local demo:

- Email: `admin@skillmatch.local`
- Password: `Admin123`

There is no admin registration page. Change that password before using the app anywhere other than a local demo.

Uploaded CV files are written to `App_Data/CvFiles` while the app runs, and the error log to `App_Data/error.log`.
Both are ignored by git, so they are not in the repository.

## Documentation

- `DOCUMENTATION.md` describes the implemented system: modules, layers, database tables and how each feature works.
- `TESTING.md` is a step-by-step test script with the expected result for each case.
