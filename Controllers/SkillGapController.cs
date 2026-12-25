using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;

namespace SkillMatch.Controllers
{
    [Authorize(Roles = "Student")]
    public class SkillGapController : Controller
    {
        private readonly SkillGapService _gap;

        public SkillGapController(SkillGapService gap)
        {
            _gap = gap;
        }

        public IActionResult Index(int? careerId)
        {
            ViewBag.Careers = _gap.ListCareerPaths();
            if (careerId == null)
            {
                return View(null);
            }
            return View(_gap.Analyse(UserId(), careerId.Value));
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
