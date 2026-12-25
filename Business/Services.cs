using System.Text.RegularExpressions;
using SkillMatch.Domain;

namespace SkillMatch.Business
{
    public class AccountService
    {
        private readonly IUserRepository _users;
        private readonly PasswordHasher _hasher;
        private readonly IErrorLogger _logger;

        public AccountService(IUserRepository users, PasswordHasher hasher, IErrorLogger logger)
        {
            _users = users;
            _hasher = hasher;
            _logger = logger;
        }

        public OperationResult Register(string name, string email, string password, string confirmPassword)
        {
            var errors = ValidateRegistration(name, email, password, confirmPassword);
            if (errors.Count > 0)
            {
                return new OperationResult { Ok = false, Message = errors[0] };
            }

            var cleanEmail = email.Trim().ToLowerInvariant();
            if (_users.FindByEmail(cleanEmail) != null)
            {
                return new OperationResult { Ok = false, Message = "This email address is already registered." };
            }

            try
            {
                var user = new User
                {
                    Name = name.Trim(),
                    Email = cleanEmail,
                    PasswordHash = _hasher.Hash(password),
                    Role = UserRole.Student
                };
                _users.Save(user);
                return new OperationResult { Ok = true, Message = "Account created.", Id = user.UserId };
            }
            catch (Exception)
            {
                _logger.Log("ACCOUNT_REGISTER", "Registration could not be saved.");
                return new OperationResult { Ok = false, Message = "The account could not be created. Please try again." };
            }
        }

        public User Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = _users.FindByEmail(email.Trim().ToLowerInvariant());
            if (user == null || !_hasher.Matches(password, user.PasswordHash))
            {
                return null;
            }
            return user;
        }

        public User GetProfile(int userId) => _users.FindById(userId);

        public OperationResult UpdateProfile(int userId, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name.Trim(), @"^[A-Za-z\s]{3,80}$"))
            {
                return new OperationResult { Ok = false, Message = "Name should be 3 to 80 letters only." };
            }

            var user = _users.FindById(userId);
            if (user == null)
            {
                return new OperationResult { Ok = false, Message = "Account was not found." };
            }

            user.Name = name.Trim();
            _users.Save(user);
            return new OperationResult { Ok = true, Message = "Profile updated." };
        }

        private static List<string> ValidateRegistration(string name, string email, string password, string confirmPassword)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name.Trim(), @"^[A-Za-z\s]{3,80}$"))
            {
                errors.Add("Name should be 3 to 80 letters only.");
            }
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email.Trim(), @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$"))
            {
                errors.Add("Please enter a valid email address.");
            }
            if (string.IsNullOrWhiteSpace(password) || !Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d).{6,50}$"))
            {
                errors.Add("Password should be 6 to 50 characters and include a letter and a number.");
            }
            if (password != confirmPassword)
            {
                errors.Add("The two passwords do not match.");
            }
            return errors;
        }
    }

    public class CvService
    {
        public const long MaxBytes = 5 * 1024 * 1024;
        private static readonly string[] Allowed = { ".pdf", ".docx", ".txt" };
        private static readonly string[] Levels = { "Beginner", "Intermediate", "Advanced" };

        private readonly ICvRepository _cvs;
        private readonly ISkillRepository _skills;
        private readonly IFileStorage _files;
        private readonly CvParserAdapter _parser;
        private readonly IErrorLogger _logger;

        public CvService(ICvRepository cvs, ISkillRepository skills, IFileStorage files, CvParserAdapter parser, IErrorLogger logger)
        {
            _cvs = cvs;
            _skills = skills;
            _files = files;
            _parser = parser;
            _logger = logger;
        }

        public OperationResult UploadCv(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Fail("Please choose a CV file.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!Allowed.Contains(extension))
            {
                return Fail("Please upload a PDF, DOCX or TXT file.");
            }
            if (file.Length > MaxBytes)
            {
                return Fail("The CV file must be 5 MB or smaller.");
            }

            string reference = null;
            try
            {
                ParsedCv parsed;
                using (var parseStream = file.OpenReadStream())
                {
                    parsed = _parser.Parse(file.FileName, parseStream, _skills.FindAll());
                }

                using (var storeStream = file.OpenReadStream())
                {
                    reference = _files.Store(file.FileName, storeStream);
                }

                var cv = new Cv
                {
                    UserId = userId,
                    FileName = Path.GetFileName(file.FileName),
                    UploadDate = DateTime.Now,
                    ExtractedText = parsed.Text,
                    IsCurrent = false,
                    FileReference = reference
                };
                _cvs.Save(cv);
                return new OperationResult { Ok = true, Message = "CV uploaded. Review the extracted skills before saving them.", Id = cv.CvId };
            }
            catch (Exception)
            {
                if (reference != null)
                {
                    _files.Remove(reference);
                }
                _logger.Log("CV_UPLOAD", "CV validation or parsing failed.");
                return Fail("The CV could not be read. Your saved skills were not changed.");
            }
        }

        public List<string> CandidateSkills(int userId, int cvId)
        {
            var cv = OwnedCv(userId, cvId);
            if (cv == null || string.IsNullOrWhiteSpace(cv.ExtractedText))
            {
                return new List<string>();
            }
            return _parser.FindSkills(cv.ExtractedText, _skills.FindAll());
        }

        public OperationResult SaveConfirmedSkills(int userId, List<int> skillIds, string level)
        {
            if (!Levels.Contains(level))
            {
                level = "Intermediate";
            }
            if (skillIds == null || skillIds.Count == 0)
            {
                return Fail("Select at least one skill to save, or leave this page without saving.");
            }

            try
            {
                foreach (var skillId in skillIds.Distinct())
                {
                    if (_skills.FindById(skillId) == null)
                    {
                        return Fail("One of the selected skills is not in the skill list.");
                    }
                    _skills.SaveUserSkill(userId, skillId, level);
                }
                return new OperationResult { Ok = true, Message = "Confirmed skills were saved to your profile." };
            }
            catch (Exception)
            {
                _logger.Log("CV_CONFIRM", "Confirmed skills could not be saved.");
                return Fail("The skills could not be saved. Your previous skills were kept.");
            }
        }

        public OperationResult MarkAsCurrent(int userId, int cvId)
        {
            var cv = OwnedCv(userId, cvId);
            if (cv == null)
            {
                return Fail("CV was not found.");
            }
            _cvs.SetCurrent(userId, cvId);
            return new OperationResult { Ok = true, Message = "This CV is now your current CV." };
        }

        public List<Cv> ListCvs(int userId) => _cvs.FindByUser(userId);

        public Cv GetOwnedCv(int userId, int cvId) => OwnedCv(userId, cvId);

        public string GetOwnedFilePath(int userId, int cvId)
        {
            var cv = OwnedCv(userId, cvId);
            return cv == null ? null : _files.GetFullPath(cv.FileReference);
        }

        public OperationResult DeleteCv(int userId, int cvId)
        {
            var cv = OwnedCv(userId, cvId);
            if (cv == null)
            {
                return Fail("CV was not found.");
            }
            var reference = cv.FileReference;
            _cvs.Delete(cv);
            _files.Remove(reference);
            return new OperationResult { Ok = true, Message = "CV deleted." };
        }

        public List<UserSkill> ListSkills(int userId) => _skills.FindByUser(userId);

        public List<Skill> Catalogue() => _skills.FindAll();

        public OperationResult UpdateSkill(int userId, int skillId, string level)
        {
            if (!Levels.Contains(level))
            {
                return Fail("Choose Beginner, Intermediate or Advanced.");
            }
            var owned = _skills.FindByUser(userId).Any(s => s.SkillId == skillId);
            if (!owned)
            {
                return Fail("That skill is not in your profile.");
            }
            _skills.SaveUserSkill(userId, skillId, level);
            return new OperationResult { Ok = true, Message = "Proficiency updated." };
        }

        public OperationResult AddSkill(int userId, int skillId, string level)
        {
            if (_skills.FindById(skillId) == null)
            {
                return Fail("Choose a skill from the list.");
            }
            if (!Levels.Contains(level))
            {
                return Fail("Choose Beginner, Intermediate or Advanced.");
            }
            _skills.SaveUserSkill(userId, skillId, level);
            return new OperationResult { Ok = true, Message = "Skill saved." };
        }

        public OperationResult RemoveSkill(int userId, int skillId)
        {
            _skills.DeleteUserSkill(userId, skillId);
            return new OperationResult { Ok = true, Message = "Skill removed." };
        }

        private Cv OwnedCv(int userId, int cvId)
        {
            var cv = _cvs.FindById(cvId);
            if (cv == null || cv.UserId != userId)
            {
                return null;
            }
            return cv;
        }

        private static OperationResult Fail(string message) => new OperationResult { Ok = false, Message = message };
    }

    public class SkillGapService
    {
        private readonly ICareerPathRepository _careers;
        private readonly ISkillRepository _skills;

        public SkillGapService(ICareerPathRepository careers, ISkillRepository skills)
        {
            _careers = careers;
            _skills = skills;
        }

        public List<CareerPath> ListCareerPaths() => _careers.FindAll();

        public GapResult Analyse(int userId, int careerId)
        {
            var career = _careers.FindById(careerId);
            var required = career == null ? new List<Skill>() : _careers.FindRequiredSkills(careerId);
            var saved = _skills.FindByUser(userId);
            var savedIds = saved.Select(s => s.SkillId).ToHashSet();

            var result = new GapResult
            {
                CareerPath = career,
                Required = required,
                NoSavedSkills = saved.Count == 0,
                NoRequiredSkills = required.Count == 0
            };

            if (result.NoSavedSkills || result.NoRequiredSkills)
            {
                return result;
            }

            result.Matched = required.Where(s => savedIds.Contains(s.SkillId)).ToList();
            result.Missing = required.Where(s => !savedIds.Contains(s.SkillId)).ToList();
            return result;
        }
    }

    public class InternshipMatchingService
    {
        private readonly IInternshipRepository _internships;
        private readonly ISkillRepository _skills;

        public InternshipMatchingService(IInternshipRepository internships, ISkillRepository skills)
        {
            _internships = internships;
            _skills = skills;
        }

        // ISS-03 decision: an internship is suitable when the student has at least one required skill.
        public bool ApplyRule(List<UserSkill> userSkills, List<Skill> required)
        {
            if (userSkills.Count == 0 || required.Count == 0)
            {
                return false;
            }
            var saved = userSkills.Select(s => s.SkillId).ToHashSet();
            return required.Any(skill => saved.Contains(skill.SkillId));
        }

        public List<InternshipMatch> Match(int userId)
        {
            var userSkills = _skills.FindByUser(userId);
            var matches = new List<InternshipMatch>();
            foreach (var internship in _internships.FindAll())
            {
                var required = internship.InternshipSkills.Select(x => x.Skill).ToList();
                if (!ApplyRule(userSkills, required))
                {
                    continue;
                }
                var savedIds = userSkills.Select(s => s.SkillId).ToHashSet();
                matches.Add(new InternshipMatch
                {
                    Internship = internship,
                    RequiredSkills = required.Select(s => s.SkillName).ToList(),
                    MatchingSkills = required.Where(s => savedIds.Contains(s.SkillId)).Select(s => s.SkillName).ToList()
                });
            }
            return matches.OrderByDescending(m => m.MatchingSkills.Count).ThenBy(m => m.Internship.Title).ToList();
        }
    }

    public class RoadmapService
    {
        private readonly SkillGapService _gap;
        private readonly IRoadmapRepository _roadmaps;
        private readonly IErrorLogger _logger;

        public RoadmapService(SkillGapService gap, IRoadmapRepository roadmaps, IErrorLogger logger)
        {
            _gap = gap;
            _roadmaps = roadmaps;
            _logger = logger;
        }

        public OperationResult BuildRoadmap(int userId, int careerId)
        {
            var gap = _gap.Analyse(userId, careerId);
            if (gap.CareerPath == null)
            {
                return new OperationResult { Ok = false, Message = "Please choose a career path." };
            }
            if (gap.NoSavedSkills)
            {
                return new OperationResult { Ok = false, Message = "Save at least one skill before creating a roadmap." };
            }
            if (gap.NoRequiredSkills)
            {
                return new OperationResult { Ok = false, Message = "This career path has no required skills defined." };
            }
            if (gap.Missing.Count == 0)
            {
                return new OperationResult { Ok = false, Message = "No learning steps are currently required for this career path." };
            }

            try
            {
                var roadmap = new Roadmap
                {
                    UserId = userId,
                    CareerId = careerId,
                    CreationDate = DateTime.Now
                };
                var ordered = gap.Missing.OrderBy(s => s.SkillName).ToList();
                for (var i = 0; i < ordered.Count; i++)
                {
                    var skill = ordered[i];
                    roadmap.Steps.Add(new RoadmapStep
                    {
                        SkillId = skill.SkillId,
                        StepOrder = i + 1,
                        StepTitle = "Learn " + skill.SkillName,
                        Description = "Study and practise " + skill.SkillName + ". This skill is required for " + gap.CareerPath.CareerName + " and is not yet in your saved skills."
                    });
                }
                _roadmaps.Save(roadmap);
                return new OperationResult { Ok = true, Message = "Roadmap saved.", Id = roadmap.RoadmapId };
            }
            catch (Exception)
            {
                _logger.Log("ROADMAP_SAVE", "Roadmap could not be saved.");
                return new OperationResult { Ok = false, Message = "The roadmap could not be saved. Please try again." };
            }
        }

        public List<Roadmap> ListRoadmaps(int userId) => _roadmaps.FindByUser(userId);

        public Roadmap GetOwned(int userId, int roadmapId)
        {
            var roadmap = _roadmaps.FindById(roadmapId);
            if (roadmap == null || roadmap.UserId != userId)
            {
                return null;
            }
            roadmap.Steps = roadmap.Steps.OrderBy(s => s.StepOrder).ToList();
            return roadmap;
        }
    }

    public class AdminService
    {
        private readonly IInternshipRepository _internships;
        private readonly ISkillRepository _skills;
        private readonly IErrorLogger _logger;

        public AdminService(IInternshipRepository internships, ISkillRepository skills, IErrorLogger logger)
        {
            _internships = internships;
            _skills = skills;
            _logger = logger;
        }

        public List<Internship> List() => _internships.FindAll();
        public Internship Get(int id) => _internships.FindById(id);
        public List<Skill> Skills() => _skills.FindAll();

        public ValidationResult ValidateInternship(string title, string company, string description, List<int> skillIds)
        {
            var result = new ValidationResult { Valid = true };
            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length < 3 || title.Trim().Length > 120)
            {
                result.Messages.Add("Title should be 3 to 120 characters.");
            }
            if (string.IsNullOrWhiteSpace(company) || company.Trim().Length < 2 || company.Trim().Length > 120)
            {
                result.Messages.Add("Company name should be 2 to 120 characters.");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 10 || description.Trim().Length > 1000)
            {
                result.Messages.Add("Description should be 10 to 1000 characters.");
            }
            if (skillIds == null || skillIds.Count == 0)
            {
                result.Messages.Add("Choose at least one required skill.");
            }
            else if (skillIds.Any(id => _skills.FindById(id) == null))
            {
                result.Messages.Add("One of the required skills is not in the skill list.");
            }
            result.Valid = result.Messages.Count == 0;
            return result;
        }

        public OperationResult Add(string title, string company, string description, DateTime? deadline, List<int> skillIds)
        {
            var check = ValidateInternship(title, company, description, skillIds);
            if (!check.Valid)
            {
                return new OperationResult { Ok = false, Message = check.Messages[0] };
            }
            try
            {
                var internship = new Internship
                {
                    Title = title.Trim(),
                    CompanyName = company.Trim(),
                    Description = description.Trim(),
                    Deadline = deadline
                };
                _internships.Save(internship, skillIds);
                return new OperationResult { Ok = true, Message = "Internship added.", Id = internship.InternshipId };
            }
            catch (Exception)
            {
                _logger.Log("ADMIN_ADD", "Internship could not be added.");
                return new OperationResult { Ok = false, Message = "The internship could not be saved." };
            }
        }

        public OperationResult Update(int id, string title, string company, string description, DateTime? deadline, List<int> skillIds)
        {
            var internship = _internships.FindById(id);
            if (internship == null)
            {
                return new OperationResult { Ok = false, Message = "Internship was not found." };
            }
            var check = ValidateInternship(title, company, description, skillIds);
            if (!check.Valid)
            {
                return new OperationResult { Ok = false, Message = check.Messages[0] };
            }
            try
            {
                internship.Title = title.Trim();
                internship.CompanyName = company.Trim();
                internship.Description = description.Trim();
                internship.Deadline = deadline;
                _internships.Save(internship, skillIds);
                return new OperationResult { Ok = true, Message = "Internship updated." };
            }
            catch (Exception)
            {
                _logger.Log("ADMIN_UPDATE", "Internship could not be updated.");
                return new OperationResult { Ok = false, Message = "The internship could not be updated." };
            }
        }

        public OperationResult Remove(int id)
        {
            try
            {
                if (_internships.FindById(id) == null)
                {
                    return new OperationResult { Ok = false, Message = "Internship was not found." };
                }
                _internships.Delete(id);
                return new OperationResult { Ok = true, Message = "Internship deleted." };
            }
            catch (Exception)
            {
                _logger.Log("ADMIN_DELETE", "Internship could not be deleted.");
                return new OperationResult { Ok = false, Message = "The internship could not be deleted." };
            }
        }
    }
}
