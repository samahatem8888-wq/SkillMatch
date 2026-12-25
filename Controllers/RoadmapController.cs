using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;

namespace SkillMatch.Controllers
{
    [Authorize(Roles = "Student")]
    public class RoadmapController : Controller
    {
        private readonly RoadmapService _roadmaps;
        private readonly SkillGapService _gap;

        public RoadmapController(RoadmapService roadmaps, SkillGapService gap)
        {
            _roadmaps = roadmaps;
            _gap = gap;
        }

        public IActionResult Index()
        {
            ViewBag.Careers = _gap.ListCareerPaths();
            return View(_roadmaps.ListRoadmaps(UserId()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int careerId)
        {
            var result = _roadmaps.BuildRoadmap(UserId(), careerId);
            TempData["Message"] = result.Message;
            TempData["Ok"] = result.Ok;
            if (!result.Ok)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Details", new { id = result.Id });
        }

        public IActionResult Details(int id)
        {
            var roadmap = _roadmaps.GetOwned(UserId(), id);
            if (roadmap == null)
            {
                return NotFound();
            }
            return View(roadmap);
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
