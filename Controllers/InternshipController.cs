using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatch.Business;

namespace SkillMatch.Controllers
{
    [Authorize(Roles = "Student")]
    public class InternshipController : Controller
    {
        private readonly InternshipMatchingService _matching;
        private readonly CvService _cvs;

        public InternshipController(InternshipMatchingService matching, CvService cvs)
        {
            _matching = matching;
            _cvs = cvs;
        }

        public IActionResult Index()
        {
            ViewBag.HasSkills = _cvs.ListSkills(UserId()).Count > 0;
            return View(_matching.Match(UserId()));
        }

        private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
