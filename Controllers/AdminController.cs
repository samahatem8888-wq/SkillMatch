using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;

namespace SkillMatch.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AdminService _admin;

        public AdminController(AdminService admin)
        {
            _admin = admin;
        }

        public IActionResult Index()
        {
            return View(_admin.List());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Skills = _admin.Skills();
            ViewBag.Selected = new List<int>();
            return View("Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string title, string companyName, string description, DateTime? deadline, List<int> skillIds)
        {
            var result = _admin.Add(title, companyName, description, deadline, skillIds);
            if (!result.Ok)
            {
                ViewBag.Error = result.Message;
                ViewBag.Skills = _admin.Skills();
                ViewBag.Selected = skillIds ?? new List<int>();
                ViewBag.TitleValue = title;
                ViewBag.Company = companyName;
                ViewBag.Description = description;
                ViewBag.Deadline = deadline?.ToString("yyyy-MM-dd");
                return View("Edit");
            }
            TempData["Message"] = result.Message;
            TempData["Ok"] = true;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var internship = _admin.Get(id);
            if (internship == null)
            {
                return NotFound();
            }
            ViewBag.Skills = _admin.Skills();
            ViewBag.Selected = internship.InternshipSkills.Select(x => x.SkillId).ToList();
            ViewBag.InternshipId = internship.InternshipId;
            ViewBag.TitleValue = internship.Title;
            ViewBag.Company = internship.CompanyName;
            ViewBag.Description = internship.Description;
            ViewBag.Deadline = internship.Deadline?.ToString("yyyy-MM-dd");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string title, string companyName, string description, DateTime? deadline, List<int> skillIds)
        {
            var result = _admin.Update(id, title, companyName, description, deadline, skillIds);
            if (!result.Ok)
            {
                ViewBag.Error = result.Message;
                ViewBag.Skills = _admin.Skills();
                ViewBag.Selected = skillIds ?? new List<int>();
                ViewBag.InternshipId = id;
                ViewBag.TitleValue = title;
                ViewBag.Company = companyName;
                ViewBag.Description = description;
                ViewBag.Deadline = deadline?.ToString("yyyy-MM-dd");
                return View();
            }
            TempData["Message"] = result.Message;
            TempData["Ok"] = true;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var result = _admin.Remove(id);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            return RedirectToAction("Index");
        }
    }
}
