using SkillMatch.Business;
using SkillMatch.Domain;

namespace SkillMatch.DataAccess
{
    public static class SeedData
    {
        public static void Initialize(SkillMatchContext db, PasswordHasher hasher)
        {
            if (!db.Users.Any(u => u.Role == UserRole.Admin))
            {
                db.Users.Add(new User
                {
                    Name = "SkillMatch Admin",
                    Email = "admin@skillmatch.local",
                    PasswordHash = hasher.Hash("Admin123"),
                    Role = UserRole.Admin
                });
                db.SaveChanges();
            }

            if (db.Skills.Any())
            {
                return;
            }

            var skills = new Dictionary<string, string>
            {
                ["HTML"] = "Structure of web pages.",
                ["CSS"] = "Styling and layout of web pages.",
                ["JavaScript"] = "Browser and front-end programming.",
                ["C#"] = "Programming language used for .NET applications.",
                ["SQL"] = "Querying and managing relational databases.",
                ["Python"] = "General programming and data work.",
                ["Git"] = "Version control for source code.",
                ["ASP.NET"] = "Building web applications with .NET.",
                ["React"] = "Front-end library for user interfaces.",
                ["Excel"] = "Spreadsheet analysis and reporting.",
                ["Data Analysis"] = "Cleaning data and finding useful patterns.",
                ["Power BI"] = "Building dashboards and reports.",
                ["Java"] = "Programming language used for many applications.",
                ["Android"] = "Building mobile apps for Android.",
                ["UI Design"] = "Designing screens and user flows.",
                ["Figma"] = "Interface design and prototyping.",
                ["Networking"] = "How computers communicate on a network.",
                ["Cybersecurity"] = "Protecting systems and data.",
                ["Linux"] = "Using and managing Linux systems.",
                ["Communication"] = "Explaining ideas clearly to a team."
            };

            foreach (var item in skills)
            {
                db.Skills.Add(new Skill { SkillName = item.Key, Description = item.Value });
            }
            db.SaveChanges();

            var careers = new Dictionary<string, (string Description, string[] Skills)>
            {
                ["Frontend Developer"] = ("Builds the screens and interaction of a website.", new[] { "HTML", "CSS", "JavaScript", "React", "Git", "Communication" }),
                ["Backend Developer"] = ("Builds server logic, databases and application services.", new[] { "C#", "ASP.NET", "SQL", "Git", "Communication" }),
                ["Data Analyst"] = ("Turns data into reports that support decisions.", new[] { "Python", "SQL", "Excel", "Data Analysis", "Power BI", "Communication" }),
                ["Mobile Developer"] = ("Builds applications for mobile devices.", new[] { "Java", "Android", "Git", "UI Design", "Communication" }),
                ["UI/UX Designer"] = ("Designs clear and usable digital products.", new[] { "UI Design", "Figma", "HTML", "CSS", "Communication" }),
                ["Cybersecurity Analyst"] = ("Helps protect systems, networks and information.", new[] { "Networking", "Cybersecurity", "Linux", "Python", "Communication" })
            };

            foreach (var career in careers)
            {
                var path = new CareerPath { CareerName = career.Key, Description = career.Value.Description };
                db.CareerPaths.Add(path);
                db.SaveChanges();
                foreach (var skillName in career.Value.Skills)
                {
                    var skill = db.Skills.First(s => s.SkillName == skillName);
                    db.CareerPathSkills.Add(new CareerPathSkill { CareerId = path.CareerId, SkillId = skill.SkillId });
                }
                db.SaveChanges();
            }

            AddInternship(db, "Frontend Intern", "Nile Apps", "Help build simple website screens and fix layout issues.", DateTime.Today.AddDays(40), new[] { "HTML", "CSS", "JavaScript" });
            AddInternship(db, "Backend Intern", "Delta Soft", "Support a small .NET team with pages, forms and database queries.", DateTime.Today.AddDays(55), new[] { "C#", "SQL", "ASP.NET" });
            AddInternship(db, "Data Intern", "Cairo Insights", "Prepare spreadsheets and simple reports from sample data.", DateTime.Today.AddDays(35), new[] { "Excel", "SQL", "Data Analysis" });
            AddInternship(db, "Design Intern", "Studio North", "Prepare interface drafts and organise design files.", DateTime.Today.AddDays(28), new[] { "Figma", "UI Design" });
        }

        private static void AddInternship(SkillMatchContext db, string title, string company, string description, DateTime deadline, string[] skillNames)
        {
            var internship = new Internship
            {
                Title = title,
                CompanyName = company,
                Description = description,
                Deadline = deadline
            };
            db.Internships.Add(internship);
            db.SaveChanges();
            foreach (var name in skillNames)
            {
                var skill = db.Skills.First(s => s.SkillName == name);
                db.InternshipSkills.Add(new InternshipSkill { InternshipId = internship.InternshipId, SkillId = skill.SkillId });
            }
            db.SaveChanges();
        }
    }
}
