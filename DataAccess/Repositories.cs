using Microsoft.EntityFrameworkCore;
using SkillMatch.Business;
using SkillMatch.Domain;

namespace SkillMatch.DataAccess
{
    public class UserRepository : IUserRepository
    {
        private readonly SkillMatchContext _db;
        public UserRepository(SkillMatchContext db) { _db = db; }

        public User FindById(int id) => _db.Users.FirstOrDefault(u => u.UserId == id);

        public User FindByEmail(string email) =>
            _db.Users.FirstOrDefault(u => u.Email == email);

        public void Save(User user)
        {
            if (user.UserId == 0)
            {
                _db.Users.Add(user);
            }
            _db.SaveChanges();
        }
    }

    public class CvRepository : ICvRepository
    {
        private readonly SkillMatchContext _db;
        public CvRepository(SkillMatchContext db) { _db = db; }

        public Cv FindById(int id) => _db.Cvs.FirstOrDefault(c => c.CvId == id);

        public List<Cv> FindByUser(int userId) =>
            _db.Cvs.Where(c => c.UserId == userId).OrderByDescending(c => c.UploadDate).ToList();

        public void Save(Cv cv)
        {
            if (cv.CvId == 0)
            {
                _db.Cvs.Add(cv);
            }
            _db.SaveChanges();
        }

        public void Delete(Cv cv)
        {
            _db.Cvs.Remove(cv);
            _db.SaveChanges();
        }

        public void SetCurrent(int userId, int cvId)
        {
            using var tx = _db.Database.BeginTransaction();
            var cvs = _db.Cvs.Where(c => c.UserId == userId).ToList();
            foreach (var cv in cvs)
            {
                cv.IsCurrent = cv.CvId == cvId;
            }
            _db.SaveChanges();
            tx.Commit();
        }
    }

    public class SkillRepository : ISkillRepository
    {
        private readonly SkillMatchContext _db;
        public SkillRepository(SkillMatchContext db) { _db = db; }

        public List<Skill> FindAll() => _db.Skills.OrderBy(s => s.SkillName).ToList();

        public Skill FindById(int id) => _db.Skills.FirstOrDefault(s => s.SkillId == id);

        public Skill FindByName(string name) =>
            _db.Skills.FirstOrDefault(s => s.SkillName.ToLower() == name.ToLower());

        public List<UserSkill> FindByUser(int userId) =>
            _db.UserSkills.Include(us => us.Skill).Where(us => us.UserId == userId).OrderBy(us => us.Skill.SkillName).ToList();

        public void SaveUserSkill(int userId, int skillId, string level)
        {
            var existing = _db.UserSkills.FirstOrDefault(us => us.UserId == userId && us.SkillId == skillId);
            if (existing == null)
            {
                _db.UserSkills.Add(new UserSkill
                {
                    UserId = userId,
                    SkillId = skillId,
                    ProficiencyLevel = level
                });
            }
            else
            {
                existing.ProficiencyLevel = level;
            }
            _db.SaveChanges();
        }

        public void DeleteUserSkill(int userId, int skillId)
        {
            var existing = _db.UserSkills.FirstOrDefault(us => us.UserId == userId && us.SkillId == skillId);
            if (existing != null)
            {
                _db.UserSkills.Remove(existing);
                _db.SaveChanges();
            }
        }
    }

    public class CareerPathRepository : ICareerPathRepository
    {
        private readonly SkillMatchContext _db;
        public CareerPathRepository(SkillMatchContext db) { _db = db; }

        public List<CareerPath> FindAll() => _db.CareerPaths.OrderBy(c => c.CareerName).ToList();

        public CareerPath FindById(int id) => _db.CareerPaths.FirstOrDefault(c => c.CareerId == id);

        public List<Skill> FindRequiredSkills(int careerId) =>
            _db.CareerPathSkills.Where(x => x.CareerId == careerId).Select(x => x.Skill).OrderBy(s => s.SkillName).ToList();
    }

    public class InternshipRepository : IInternshipRepository
    {
        private readonly SkillMatchContext _db;
        public InternshipRepository(SkillMatchContext db) { _db = db; }

        public List<Internship> FindAll() =>
            _db.Internships.Include(i => i.InternshipSkills).ThenInclude(x => x.Skill).OrderBy(i => i.Title).ToList();

        public Internship FindById(int id) =>
            _db.Internships.Include(i => i.InternshipSkills).ThenInclude(x => x.Skill).FirstOrDefault(i => i.InternshipId == id);

        public List<Skill> FindRequiredSkills(int internshipId) =>
            _db.InternshipSkills.Where(x => x.InternshipId == internshipId).Select(x => x.Skill).OrderBy(s => s.SkillName).ToList();

        public void Save(Internship internship, List<int> skillIds)
        {
            if (internship.InternshipId == 0)
            {
                _db.Internships.Add(internship);
                _db.SaveChanges();
            }
            else
            {
                var old = _db.InternshipSkills.Where(x => x.InternshipId == internship.InternshipId).ToList();
                _db.InternshipSkills.RemoveRange(old);
                _db.SaveChanges();
            }

            foreach (var skillId in skillIds.Distinct())
            {
                _db.InternshipSkills.Add(new InternshipSkill
                {
                    InternshipId = internship.InternshipId,
                    SkillId = skillId
                });
            }
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var internship = _db.Internships.FirstOrDefault(i => i.InternshipId == id);
            if (internship == null)
            {
                return;
            }
            var links = _db.InternshipSkills.Where(x => x.InternshipId == id).ToList();
            _db.InternshipSkills.RemoveRange(links);
            _db.Internships.Remove(internship);
            _db.SaveChanges();
        }
    }

    public class RoadmapRepository : IRoadmapRepository
    {
        private readonly SkillMatchContext _db;
        public RoadmapRepository(SkillMatchContext db) { _db = db; }

        public Roadmap FindById(int id) =>
            _db.Roadmaps.Include(r => r.CareerPath).Include(r => r.Steps).ThenInclude(s => s.Skill)
                .FirstOrDefault(r => r.RoadmapId == id);

        public List<Roadmap> FindByUser(int userId) =>
            _db.Roadmaps.Include(r => r.CareerPath).Include(r => r.Steps).ThenInclude(s => s.Skill)
                .Where(r => r.UserId == userId).OrderByDescending(r => r.CreationDate).ToList();

        public void Save(Roadmap roadmap)
        {
            _db.Roadmaps.Add(roadmap);
            _db.SaveChanges();
        }
    }

    public class FileStorageAdapter : IFileStorage
    {
        private readonly string _folder;

        public FileStorageAdapter(IWebHostEnvironment env)
        {
            _folder = Path.Combine(env.ContentRootPath, "App_Data", "CvFiles");
            Directory.CreateDirectory(_folder);
        }

        public string Store(string originalFileName, Stream content)
        {
            var extension = Path.GetExtension(originalFileName);
            var reference = Guid.NewGuid().ToString("N") + extension.ToLowerInvariant();
            var path = Path.Combine(_folder, reference);
            using var file = File.Create(path);
            content.CopyTo(file);
            return reference;
        }

        public string GetFullPath(string fileReference)
        {
            return Path.Combine(_folder, Path.GetFileName(fileReference));
        }

        public void Remove(string fileReference)
        {
            var path = GetFullPath(fileReference);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    public class ErrorLogger : IErrorLogger
    {
        private readonly string _path;

        public ErrorLogger(IWebHostEnvironment env)
        {
            var folder = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(folder);
            _path = Path.Combine(folder, "error.log");
        }

        public void Log(string code, string context)
        {
            var line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + code + " " + context + Environment.NewLine;
            File.AppendAllText(_path, line);
        }
    }
}
