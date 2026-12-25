using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;

namespace SkillMatch.Controllers
{
    [Authorize(Roles = "Student")]
    public class CvController : Controller
    {
        private readonly CvService _cvs;

        public CvController(CvService cvs)
        {
            _cvs = cvs;
        }

        public IActionResult Index()
        {
            ViewBag.Skills = _cvs.ListSkills(UserId());
            return View(_cvs.ListCvs(UserId()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(CvService.MaxBytes + 1024)]
        public IActionResult Upload(IFormFile file)
        {
            var result = _cvs.UploadCv(UserId(), file);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            if (!result.Ok)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Review", new { id = result.Id });
        }

        public IActionResult Review(int id)
        {
            var cv = _cvs.GetOwnedCv(UserId(), id);
            if (cv == null)
            {
                return NotFound();
            }
            ViewBag.Cv = cv;
            ViewBag.Candidates = _cvs.CandidateSkills(UserId(), id);
            ViewBag.Catalogue = _cvs.Catalogue();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirm(int id, List<int> skillIds, int? extraSkill, string proficiency)
        {
            var cv = _cvs.GetOwnedCv(UserId(), id);
            if (cv == null)
            {
                return NotFound();
            }
            skillIds = skillIds ?? new List<int>();
            if (extraSkill.HasValue)
            {
                skillIds.Add(extraSkill.Value);
            }
            var result = _cvs.SaveConfirmedSkills(UserId(), skillIds, proficiency);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            if (!result.Ok)
            {
                return RedirectToAction("Review", new { id });
            }
            return RedirectToAction("Skills");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkCurrent(int id)
        {
            var result = _cvs.MarkAsCurrent(UserId(), id);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var result = _cvs.DeleteCv(UserId(), id);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Index");
        }

        public IActionResult Download(int id)
        {
            var cv = _cvs.GetOwnedCv(UserId(), id);
            var path = _cvs.GetOwnedFilePath(UserId(), id);
            if (cv == null || path == null || !System.IO.File.Exists(path))
            {
                return NotFound();
            }
            return PhysicalFile(path, "application/octet-stream", cv.FileName);
        }

        public IActionResult Skills()
        {
            ViewBag.Catalogue = _cvs.Catalogue();
            return View(_cvs.ListSkills(UserId()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSkill(int skillId, string proficiency)
        {
            var result = _cvs.AddSkill(UserId(), skillId, proficiency);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Skills");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSkill(int skillId, string proficiency)
        {
            var result = _cvs.UpdateSkill(UserId(), skillId, proficiency);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Skills");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveSkill(int skillId)
        {
            var result = _cvs.RemoveSkill(UserId(), skillId);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Skills");
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
