using UniTools.Data;
using UniTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UniTools.Controllers
{
    [Authorize]
    public class GpaProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GpaProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var profile = _context.GpaProfiles
                .FirstOrDefault(x => x.UserId == userId);

            if (profile == null)
            {
                profile = new GpaProfile
                {
                    UserId = userId,
                    CurrentGpa = 0,
                    CompletedCredits = 0,
                    TargetGpa = 0,
                    TotalCredits = 120,
                    TargetRank = "Giỏi"
                };
            }

            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(GpaProfile profile)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            profile.UserId = userId;
            profile.UpdatedAt = DateTime.Now;

            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                return View("Index", profile);
            }

            var existingProfile = _context.GpaProfiles
                .FirstOrDefault(x => x.UserId == userId);

            if (existingProfile == null)
            {
                _context.GpaProfiles.Add(profile);
            }
            else
            {
                existingProfile.CurrentGpa = profile.CurrentGpa;
                existingProfile.CompletedCredits = profile.CompletedCredits;
                existingProfile.TargetGpa = profile.TargetGpa;
                existingProfile.TotalCredits = profile.TotalCredits;
                existingProfile.TargetRank = profile.TargetRank;
                existingProfile.UpdatedAt = DateTime.Now;
            }

            _context.SaveChanges();

            TempData["Success"] = "Đã lưu hồ sơ GPA thành công.";

            return RedirectToAction("Index");
        }
    }
}