namespace SkillMatch.Domain
{
    public enum UserRole
    {
        Student,
        Admin
    }

    // USER. Student and Admin are roles, not separate entities.
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }

        public List<Cv> Cvs { get; set; } = new List<Cv>();
        public List<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
        public List<Roadmap> Roadmaps { get; set; } = new List<Roadmap>();
    }

    public class Cv
    {
        public int CvId { get; set; }
        public int UserId { get; set; }
        public string FileName { get; set; }
        public DateTime UploadDate { get; set; }
        public string ExtractedText { get; set; }
        public bool IsCurrent { get; set; }
        public string FileReference { get; set; }
        public User User { get; set; }
    }

    public class Skill
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; }
        public string Description { get; set; }
    }

    // Association between USER and SKILL. Proficiency belongs to this link.
    public class UserSkill
    {
        public int UserId { get; set; }
        public int SkillId { get; set; }
        public string ProficiencyLevel { get; set; }
        public User User { get; set; }
        public Skill Skill { get; set; }
    }

    public class CareerPath
    {
        public int CareerId { get; set; }
        public string CareerName { get; set; }
        public string Description { get; set; }
        public List<CareerPathSkill> CareerPathSkills { get; set; } = new List<CareerPathSkill>();
    }

    public class CareerPathSkill
    {
        public int CareerId { get; set; }
        public int SkillId { get; set; }
        public CareerPath CareerPath { get; set; }
        public Skill Skill { get; set; }
    }

    public class Internship
    {
        public int InternshipId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string Description { get; set; }
        public DateTime? Deadline { get; set; }
        public List<InternshipSkill> InternshipSkills { get; set; } = new List<InternshipSkill>();
    }

    public class InternshipSkill
    {
        public int InternshipId { get; set; }
        public int SkillId { get; set; }
        public Internship Internship { get; set; }
        public Skill Skill { get; set; }
    }

    public class Roadmap
    {
        public int RoadmapId { get; set; }
        public int UserId { get; set; }
        public int CareerId { get; set; }
        public DateTime CreationDate { get; set; }
        public User User { get; set; }
        public CareerPath CareerPath { get; set; }
        public List<RoadmapStep> Steps { get; set; } = new List<RoadmapStep>();
    }

    public class RoadmapStep
    {
        public int StepId { get; set; }
        public int RoadmapId { get; set; }
        public int SkillId { get; set; }
        public string StepTitle { get; set; }
        public int StepOrder { get; set; }
        public string Description { get; set; }
        public Roadmap Roadmap { get; set; }
        public Skill Skill { get; set; }
    }
}
