# SkillMatch — How to Test

**Project:** SkillMatch – Career Development Platform

Use this file to check the student and admin behaviour described in the SRS.

---

## 1. Before you start

1. SQL Server must be running.
2. Open `SkillMatch.sln` and press **F5**, or run `dotnet run` in the project folder.
3. Open `http://localhost:7290`.

In SQL Server Management Studio, connect to `localhost` and open database **SkillMatch**.

Admin login:

- Email: `admin@skillmatch.local`
- Password: `Admin123`

---

## 2. Student registration

1. Open **Register**.
2. Submit the form with name `A1`, email `bad-email`, and empty passwords.

**Expected:** the page stays on Register and shows messages for the name, email, and password.

3. Register with:
   - name: `Hana Student`
   - email: `hana.student@example.com`
   - password: `Skill1`
   - confirm password: `Skill1`

**Expected:** the account is created and My CVs opens.

4. Log out and try to register again with the same email.

**Expected:** the page says the email is already registered.

There is no Register link for an Admin account.

---

## 3. Login

1. Open **Log in**.
2. Enter the student email with password `Wrong1`.

**Expected:** Email or password is not correct.

3. Log in with the correct student password.

**Expected:** My CVs opens.

4. Log out and log in as `admin@skillmatch.local` / `Admin123`.

**Expected:** Internship management opens.

---

## 4. CV upload and skills

Create a text file named `cv.txt` containing:

```text
Hana Student
Skills: HTML, CSS, JavaScript, Git
```

1. Log in as the student.
2. Upload `cv.txt`.

**Expected:** the review page shows HTML, CSS, JavaScript, and Git. They are not saved yet.

3. Keep HTML, CSS, and JavaScript. Leave Git unchecked. Choose Intermediate and save.

**Expected:** My skills shows only the three confirmed skills.

4. Return to My CVs and click **Mark current**.

**Expected:** the CV shows Current = Yes.

5. Upload a file that is not PDF, DOCX, or TXT, or a file larger than 5 MB.

**Expected:** an error appears and the saved skills stay unchanged.

6. Open My skills, change a proficiency, remove a skill, and add another skill from the list.

**Expected:** the profile changes only for this student.

---

## 5. Skill gap

1. Open **Skill gap**.
2. Choose **Frontend Developer** and click **Analyse**.

**Expected:** required, matched, and missing skills are shown. HTML, CSS, and JavaScript are matched if they were saved. React is missing.

3. Remove all saved skills and run the analysis again.

**Expected:** the page says there are no saved skills and does not show a normal gap result.

---

## 6. Internships

1. Save HTML, CSS, and JavaScript again.
2. Open **Internships**.

**Expected:** Frontend Intern is shown with Nile Apps, a description, a deadline, and the matching skills. There is no Apply button.

3. Remove every saved skill and open Internships again.

**Expected:** the page says no suitable matches are available, or asks you to save a skill first.

---

## 7. Roadmap

1. Save only HTML, CSS, and JavaScript.
2. Open **Roadmap**, choose Frontend Developer, and create a roadmap.

**Expected:** a saved roadmap opens with one ordered step for each missing skill, including React.

3. Add every Frontend Developer skill to the profile and create the roadmap again.

**Expected:** the page says no learning steps are currently required, and no new empty roadmap is saved.

---

## 8. Ownership

1. Register a second student.
2. Try to open the first student's review address, for example `/Cv/Review/1`.

**Expected:** the page is not found. The second student does not see the first student's CV or roadmap.

---

## 9. Admin internship management

1. Log in as the Admin.
2. Try to open `/Cv`.

**Expected:** access is denied.

3. Add an internship with a one-letter title and no skills.

**Expected:** the form shows a validation message and does not save it.

4. Add a valid internship:
   - title: `Python Intern`
   - company: `Nile Data`
   - description: `Help prepare simple Python scripts for sample reports.`
   - skill: Python

**Expected:** the internship appears in the admin list.

5. Edit it, then delete it.

**Expected:** the list shows the change, then the internship is gone.

6. Log out, log in as a student who has Python saved, and open Internships.

**Expected:** the internship appears only while it exists and the student has at least one required skill.

---

## 10. Database check

```sql
USE SkillMatch;

SELECT Role, COUNT(*) AS Accounts FROM Users GROUP BY Role;
SELECT COUNT(*) AS Skills FROM Skills;
SELECT COUNT(*) AS CareerPaths FROM CareerPaths;
SELECT COUNT(*) AS Internships FROM Internships;
SELECT FileName, IsCurrent FROM CVs;
SELECT StepOrder, StepTitle FROM RoadmapSteps ORDER BY RoadmapId, StepOrder;
```

**Expected:**

- one Admin account exists after setup
- Skills: 20
- CareerPaths: 6
- passwords in Users are hashes, not the typed password
- a student has at most one CV with IsCurrent = 1

---

## 11. Quick checklist

| Test | Pass? |
| --- | --- |
| Registration rejects bad input and a used email | |
| Student and Admin login open different pages | |
| CV skills are reviewed before saving | |
| A bad upload keeps the old skills | |
| Only one CV is current | |
| Skill gap shows required, matched, and missing skills | |
| Internship list shows matches and does not apply | |
| Roadmap has one ordered step per missing skill | |
| A student cannot open another student's CV | |
| A student cannot open Admin management | |
| Admin can add, update, and delete an internship | |
