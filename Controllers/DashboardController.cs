using UniTools.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UniTools.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var gpaProfile = _context.GpaProfiles
                .FirstOrDefault(x => x.UserId == userId);

            var upcomingCourses = _context.PlannedCourses
                .Where(x => x.UserId == userId)
                .ToList();

            var studyNotes = _context.StudyNotes
                .Where(x => x.UserId == userId)
                .ToList();


            bool hasGpaProfile = gpaProfile != null;

            int totalUpcomingCredits = upcomingCourses.Sum(x => x.Credits);
            double expectedSemesterGpa = totalUpcomingCredits > 0
                ? upcomingCourses.Sum(x => x.ExpectedGrade4 * x.Credits) / totalUpcomingCredits
                : 0.0;

            double? predictedCumulativeGpa = null;
            double? distanceToTarget = null;
            double targetProgressPercent = 0.0;

            if (gpaProfile != null && totalUpcomingCredits > 0 && gpaProfile.CompletedCredits + totalUpcomingCredits > 0)
            {
                predictedCumulativeGpa =
                    ((gpaProfile.CurrentGpa * gpaProfile.CompletedCredits) + (expectedSemesterGpa * totalUpcomingCredits))
                    / (gpaProfile.CompletedCredits + totalUpcomingCredits);

            }

            if (gpaProfile != null)
            {
                distanceToTarget = Math.Max(gpaProfile.TargetGpa - gpaProfile.CurrentGpa, 0);
            }

            if (gpaProfile != null && gpaProfile.TargetGpa > 0)
            {
                targetProgressPercent = Math.Clamp((gpaProfile.CurrentGpa / gpaProfile.TargetGpa) * 100, 0, 100);
            }

            ViewBag.HasGpaProfile = hasGpaProfile;
            ViewBag.CurrentGpa = gpaProfile?.CurrentGpa ?? 0.0;
            ViewBag.TargetGpa = gpaProfile?.TargetGpa ?? 0.0;
            ViewBag.CompletedCredits = gpaProfile?.CompletedCredits ?? 0;
            ViewBag.TotalCredits = gpaProfile?.TotalCredits ?? 120;
            ViewBag.RemainingCredits = gpaProfile == null
                ? 120
                : Math.Max(gpaProfile.TotalCredits - gpaProfile.CompletedCredits, 0);

            ViewBag.TotalUpcomingCourses = upcomingCourses.Count;
            ViewBag.TotalUpcomingCredits = totalUpcomingCredits;
            ViewBag.ExpectedSemesterGpa = expectedSemesterGpa;
            ViewBag.PredictedCumulativeGpa = predictedCumulativeGpa;
            ViewBag.DistanceToTarget = distanceToTarget;
            ViewBag.TargetProgressPercent = targetProgressPercent;

            ViewBag.TotalNotes = studyNotes.Count;
            ViewBag.PinnedNotes = studyNotes.Count(x => x.IsPinned);


            return View();
        }
    }
}
