using UniTools.Data;
using UniTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UniTools.Controllers
{
    [Authorize]
    public class PlannedCourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlannedCourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var courses = _context.PlannedCourses
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            var gpaProfile = _context.GpaProfiles
                .FirstOrDefault(x => x.UserId == userId);

            int plannedCredits = courses.Sum(x => x.Credits);
            double plannedGpa = 0;

            if (plannedCredits > 0)
            {
                plannedGpa = courses.Sum(x => x.ExpectedGrade4 * x.Credits) / plannedCredits;
            }

            ViewBag.TotalCredits = plannedCredits;
            ViewBag.ExpectedGpa = plannedGpa;

            if (gpaProfile != null)
            {
                ViewBag.CurrentGpa = gpaProfile.CurrentGpa;
                ViewBag.TargetGpa = gpaProfile.TargetGpa;
                ViewBag.CompletedCredits = gpaProfile.CompletedCredits;
                ViewBag.HasGpaProfile = true;

                if (plannedCredits > 0 && gpaProfile.CompletedCredits + plannedCredits > 0)
                {
                    double predictedGpa =
                        ((gpaProfile.CurrentGpa * gpaProfile.CompletedCredits) + (plannedGpa * plannedCredits))
                        / (gpaProfile.CompletedCredits + plannedCredits);

                    ViewBag.PredictedGpa = predictedGpa;
                }
                else
                {
                    ViewBag.PredictedGpa = null;
                }
            }
            else
            {
                ViewBag.CurrentGpa = null;
                ViewBag.TargetGpa = null;
                ViewBag.CompletedCredits = null;
                ViewBag.PredictedGpa = null;
                ViewBag.HasGpaProfile = false;
            }

            return View(courses);
        }

        public IActionResult Create()
        {
            return View(new PlannedCourse
            {
                Credits = 3,
                ExpectedGrade4 = 3.0,
                Difficulty = "Trung bình",
                Status = "Sắp học"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PlannedCourse course)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            course.UserId = userId;
            course.CreatedAt = DateTime.Now;

            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                return View(course);
            }

            _context.PlannedCourses.Add(course);
            _context.SaveChanges();

            TempData["Success"] = "Đã thêm môn học sắp tới.";

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var course = _context.PlannedCourses
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PlannedCourse course)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                return View(course);
            }

            var existingCourse = _context.PlannedCourses
                .FirstOrDefault(x => x.Id == course.Id && x.UserId == userId);

            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.CourseName = course.CourseName;
            existingCourse.Credits = course.Credits;
            existingCourse.Semester = course.Semester;
            existingCourse.ExpectedGrade4 = course.ExpectedGrade4;
            existingCourse.Difficulty = course.Difficulty;
            existingCourse.Status = course.Status;
            existingCourse.Note = course.Note;

            _context.SaveChanges();

            TempData["Success"] = "Đã cập nhật môn học.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var course = _context.PlannedCourses
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var course = _context.PlannedCourses
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (course == null)
            {
                return NotFound();
            }

            _context.PlannedCourses.Remove(course);
            _context.SaveChanges();

            TempData["Success"] = "Đã xóa môn học.";

            return RedirectToAction("Index");
        }
    }
}