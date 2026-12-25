# SkillMatch — Project Documentation

**Project:** SkillMatch – Career Development Platform  
**Based on:** SkillMatch SRS Version 1.1 and Phase 2 System Design Version 1.2  
**Type:** ASP.NET MVC web application with SQL Server

This document explains the implemented system. It does not change the business described in the two source documents.

---

## 1. What the project is

SkillMatch helps a university student understand current skills, see the skills missing for a chosen career path, find suitable internships, and receive an ordered learning roadmap.

The system has six modules:

1. Account Management
2. CV Management and Parsing
3. Skill Gap Analysis
4. Internship Matching
5. Learning Roadmap
6. Admin Management

A student can register and log in. An administrator can log in and manage internships. There is no admin registration page.

The system does not submit internship applications, create employer accounts, schedule interviews, provide chat, host courses, take payments, or call an external internship or paid CV-parsing service.

---

## 2. Team

A team project for the Software Engineering course at E-JUST.

---

## 3. Users

| User | What they can do |
| --- | --- |
| Student | Register, log in, update profile, upload and manage CVs, review skills, run a skill-gap analysis, view internship matches, and create and view roadmaps |
| Admin | Log in and add, update, or delete internship opportunities |

Student and Admin are values of `USER.Role`. They are not separate database entities.

---

## 4. How the site is organised

The code follows the Phase 2 closed layers. A request moves from the page, to a controller, to a service, to a repository interface, and then to the database or file storage.

```text
Browser
  |
  v
Presentation
  Controllers and Razor pages
  |
  v
Business
  AccountService, CVService, SkillGapService,
  InternshipMatchingService, RoadmapService, AdminService
  |
  v
Data access
  Repositories, FileStorageAdapter, ErrorLogger
  |
  v
SQL Server database SkillMatch
CV files in App_Data/CvFiles
```

| Folder | What it is |
| --- | --- |
| `Domain` | The seven entities plus the UserSkill link |
| `Business` | Services, repository interfaces, parser and password hasher |
| `DataAccess` | SQL Server repositories and file storage |
| `Controllers` | One controller for each module, plus the home page |
| `Views` | Student and admin pages |
| `App_Data/CvFiles` | Original uploaded CV files |
| `App_Data/error.log` | Error codes without passwords or CV text |

---

## 5. Database

- Server: `localhost`
- Database: `SkillMatch`
- Login: Windows authentication
- Connection string: `appsettings.json`

The conceptual model has exactly seven entities: USER, CV, SKILL, CAREER_PATH, INTERNSHIP, ROADMAP, and ROADMAP_STEP.

Many-to-many links are stored in junction tables, as allowed by the SRS:

| Table | What it stores |
| --- | --- |
| Users | Name, email, password hash, role |
| CVs | File name, upload date, extracted text, current flag, file reference |
| Skills | Predefined skill catalogue |
| UserSkills | A student's saved skill and proficiency |
| CareerPaths | Predefined career paths |
| CareerPathSkills | Skills required by a career path |
| Internships | Title, company, description, deadline |
| InternshipSkills | Skills required by an internship |
| Roadmaps | One student and one career path |
| RoadmapSteps | Ordered step and one target skill |

A filtered unique index keeps at most one current CV for each student.

Career paths and their required skills are loaded when the database is created. There is no screen to edit them. The first Admin account is also created during setup.

---

## 6. How the features work

### Account

A student registers with a name, email, and password. The password is stored as a hash. If the email is already used, registration is rejected. Login opens the student pages for a Student and the internship pages for an Admin. A student can update the profile name.

### CV and skills

A student can upload a PDF, DOCX, or TXT file up to 5 MB. PdfPig reads PDF files and Open XML reads DOCX files. The parser looks for skill names from the catalogue. The student reviews the candidates and confirms or rejects them before they are saved. A failed upload does not change the saved skill profile.

The student can mark one CV as current. Marking a CV current clears the current flag on the student's other CVs. Deleting a CV also deletes its stored file. A student can open only their own CV records.

Saved skills can be viewed, given a proficiency of Beginner, Intermediate, or Advanced, or removed.

### Skill gap

The student chooses a career path. The system compares the saved skills with the required skills and shows required, matched, and missing skills. If the student has no saved skills, or the career path has no required skills, the page shows an informative message.

### Internships

An internship is shown when the student has at least one of its required skills. The page shows the title, company, description, deadline, and matching skills. No application is submitted. If nothing matches, the page says no suitable matches are available.

### Roadmap

The student requests a roadmap for a career path. The system uses the same missing-skill result as the skill-gap module. It creates one step for each missing skill and orders the steps alphabetically. Each step belongs to one roadmap and targets one skill. If no skills are missing, no roadmap is saved and the student is told that no steps are required.

### Admin

Only an Admin can add, update, or delete an internship. The form requires a title, company, description, and at least one required skill. A deadline can be entered. Invalid data is not saved.

---

## 7. Setup accounts and data

| Account | Email | Password |
| --- | --- | --- |
| Admin | `admin@skillmatch.local` | `Admin123` |

Career paths loaded at setup: Frontend Developer, Backend Developer, Data Analyst, Mobile Developer, UI/UX Designer, and Cybersecurity Analyst.

Sample internships are also loaded so matching can be demonstrated. The Admin can change them.

---

## 8. How to run

1. Make sure SQL Server is running.
2. Open `SkillMatch.sln` in Visual Studio.
3. Press **F5**.

You can also run:

```bash
cd C:\Users\pc\OneDrive\Desktop\SkillMatch
dotnet run
```

The development address is `http://localhost:7290`.

The first run creates the `SkillMatch` database and loads the setup data.

Testing steps are in `TESTING.md`.
