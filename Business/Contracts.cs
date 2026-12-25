using SkillMatch.Domain;

namespace SkillMatch.Business
{
    public class ParsedCv
    {
        public string Text { get; set; }
        public List<string> CandidateSkills { get; set; } = new List<string>();
    }

    public class GapResult
    {
        public CareerPath CareerPath { get; set; }
        public List<Skill> Required { get; set; } = new List<Skill>();
        public List<Skill> Matched { get; set; } = new List<Skill>();
        public List<Skill> Missing { get; set; } = new List<Skill>();

        public bool HasNoUserSkills()
        {
            return Matched.Count == 0 && Missing.Count == Required.Count && Required.Count > 0 && Matched.Count + Missing.Count == Required.Count && false;
        }

        public bool NoSavedSkills { get; set; }
        public bool NoRequiredSkills { get; set; }
    }

    public class InternshipMatch
    {
        public Internship Internship { get; set; }
        public List<string> MatchingSkills { get; set; } = new List<string>();
        public List<string> RequiredSkills { get; set; } = new List<string>();
    }

    public class ValidationResult
    {
        public bool Valid { get; set; }
        public List<string> Messages { get; set; } = new List<string>();
    }

    public class OperationResult
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
        public int Id { get; set; }
    }

    public interface IUserRepository
    {
        User FindById(int id);
        User FindByEmail(string email);
        void Save(User user);
    }

    public interface ICvRepository
    {
        Cv FindById(int id);
        List<Cv> FindByUser(int userId);
        void Save(Cv cv);
        void Delete(Cv cv);
        void SetCurrent(int userId, int cvId);
    }

    public interface ISkillRepository
    {
        List<Skill> FindAll();
        Skill FindById(int id);
        Skill FindByName(string name);
        List<UserSkill> FindByUser(int userId);
        void SaveUserSkill(int userId, int skillId, string level);
        void DeleteUserSkill(int userId, int skillId);
    }

    public interface ICareerPathRepository
    {
        List<CareerPath> FindAll();
        CareerPath FindById(int id);
        List<Skill> FindRequiredSkills(int careerId);
    }

    public interface IInternshipRepository
    {
        List<Internship> FindAll();
        Internship FindById(int id);
        List<Skill> FindRequiredSkills(int internshipId);
        void Save(Internship internship, List<int> skillIds);
        void Delete(int id);
    }

    public interface IRoadmapRepository
    {
        Roadmap FindById(int id);
        List<Roadmap> FindByUser(int userId);
        void Save(Roadmap roadmap);
    }

    public interface IFileStorage
    {
        string Store(string originalFileName, Stream content);
        string GetFullPath(string fileReference);
        void Remove(string fileReference);
    }

    public interface IErrorLogger
    {
        void Log(string code, string context);
    }
}
