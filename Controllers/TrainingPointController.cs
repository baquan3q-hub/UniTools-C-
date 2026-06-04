using UniTools.Data;
using UniTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UniTools.Controllers
{
    [Authorize]
    public class TrainingPointController : Controller
    {
        private static readonly string[] DefaultSemesterNames =
        {
            "HK1 năm học 2024-2025",
            "HK2 năm học 2024-2025",
            "HK3 năm học 2025-2026",
            "HK4 năm học 2025-2026"
        };

        private readonly ApplicationDbContext _context;

        public TrainingPointController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? semesterName)
        {
            string userId = GetCurrentUserId();
            EnsureDefaultSemesters(userId);

            var semesters = _context.TrainingSemesters
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.Id)
                .ToList();

            string semester = NormalizeSemesterName(userId, semesterName, semesters);

            var criteria = _context.TrainingCriteria
                .Where(x => x.UserId == userId && x.SemesterName == semester)
                .OrderBy(x => x.Id)
                .ToList();

            ViewBag.SemesterName = semester;
            ViewBag.Semesters = semesters;
            ViewBag.TotalCriteria = criteria.Count;
            ViewBag.CompletedCriteria = criteria.Count(x => x.IsCompleted);
            ViewBag.EvidenceCount = criteria.Count(x => !string.IsNullOrWhiteSpace(x.EvidenceLink));

            return View(criteria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSemester(string name, string? currentSemesterName)
        {
            string userId = GetCurrentUserId();
            string cleanName = name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên học kỳ.";
                return RedirectToAction(nameof(Index), new { semesterName = currentSemesterName });
            }

            bool exists = _context.TrainingSemesters
                .Any(x => x.UserId == userId && x.Name == cleanName);

            if (exists)
            {
                TempData["ErrorMessage"] = "Học kỳ này đã tồn tại.";
                return RedirectToAction(nameof(Index), new { semesterName = cleanName });
            }

            _context.TrainingSemesters.Add(new TrainingSemester
            {
                UserId = userId,
                Name = cleanName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã thêm học kỳ.";
            return RedirectToAction(nameof(Index), new { semesterName = cleanName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSemester(int id, string name, string? currentSemesterName)
        {
            string userId = GetCurrentUserId();
            string cleanName = name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên học kỳ.";
                return RedirectToAction(nameof(Index), new { semesterName = currentSemesterName });
            }

            var semester = _context.TrainingSemesters.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (semester == null)
            {
                return NotFound();
            }

            bool exists = _context.TrainingSemesters
                .Any(x => x.UserId == userId && x.Id != id && x.Name == cleanName);

            if (exists)
            {
                TempData["ErrorMessage"] = "Tên học kỳ này đã tồn tại.";
                return RedirectToAction(nameof(Index), new { semesterName = currentSemesterName });
            }

            string oldName = semester.Name;
            semester.Name = cleanName;
            semester.UpdatedAt = DateTime.Now;

            var relatedCriteria = _context.TrainingCriteria
                .Where(x => x.UserId == userId && x.SemesterName == oldName)
                .ToList();

            foreach (var criterion in relatedCriteria)
            {
                criterion.SemesterName = cleanName;
                criterion.UpdatedAt = DateTime.Now;
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã cập nhật học kỳ.";
            return RedirectToAction(nameof(Index), new { semesterName = cleanName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSemester(int id, string? currentSemesterName)
        {
            string userId = GetCurrentUserId();
            var semester = _context.TrainingSemesters.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (semester == null)
            {
                return NotFound();
            }

            var relatedCriteria = _context.TrainingCriteria
                .Where(x => x.UserId == userId && x.SemesterName == semester.Name)
                .ToList();

            _context.TrainingCriteria.RemoveRange(relatedCriteria);
            _context.TrainingSemesters.Remove(semester);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã xóa học kỳ và các tiêu chí thuộc học kỳ đó.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCriterion(string title, string? semesterName, string? evidenceLink, bool isCompleted = false)
        {
            string userId = GetCurrentUserId();
            EnsureDefaultSemesters(userId);
            string semester = NormalizeSemesterName(userId, semesterName);
            string cleanTitle = title?.Trim() ?? string.Empty;
            string? cleanLink = evidenceLink?.Trim();

            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên tiêu chí rèn luyện.";
                return RedirectToAction(nameof(Index), new { semesterName = semester });
            }

            if (!string.IsNullOrWhiteSpace(cleanLink) && !IsValidEvidenceLink(cleanLink))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập link Google Drive hoặc Google Docs hợp lệ.";
                return RedirectToAction(nameof(Index), new { semesterName = semester });
            }

            _context.TrainingCriteria.Add(new TrainingCriterion
            {
                UserId = userId,
                SemesterName = semester,
                Title = cleanTitle,
                IsCompleted = isCompleted,
                EvidenceLink = string.IsNullOrWhiteSpace(cleanLink) ? null : cleanLink,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Đã thêm tiêu chí rèn luyện.";

            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCriterion(int id, string title, string? semesterName)
        {
            string userId = GetCurrentUserId();
            string semester = NormalizeSemesterName(userId, semesterName);
            string cleanTitle = title?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên tiêu chí rèn luyện.";
                return RedirectToAction(nameof(Index), new { semesterName = semester });
            }

            var criterion = _context.TrainingCriteria.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (criterion == null)
            {
                return NotFound();
            }

            criterion.Title = cleanTitle;
            criterion.SemesterName = semester;
            criterion.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã cập nhật tiêu chí rèn luyện.";
            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCriterion(int id, string? semesterName)
        {
            string userId = GetCurrentUserId();
            string semester = NormalizeSemesterName(userId, semesterName);
            var criterion = _context.TrainingCriteria.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (criterion == null)
            {
                return NotFound();
            }

            _context.TrainingCriteria.Remove(criterion);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã xóa tiêu chí rèn luyện.";
            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleCompleted(int id, bool isCompleted, string? semesterName)
        {
            string userId = GetCurrentUserId();
            string semester = NormalizeSemesterName(userId, semesterName);
            var criterion = _context.TrainingCriteria.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (criterion == null)
            {
                return NotFound();
            }

            criterion.IsCompleted = isCompleted;
            criterion.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEvidence(int id, string? evidenceLink, string? semesterName)
        {
            string userId = GetCurrentUserId();
            string semester = NormalizeSemesterName(userId, semesterName);
            var criterion = _context.TrainingCriteria.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (criterion == null)
            {
                return NotFound();
            }

            string? cleanLink = evidenceLink?.Trim();

            if (!string.IsNullOrWhiteSpace(cleanLink) && !IsValidEvidenceLink(cleanLink))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập link Google Drive hoặc Google Docs hợp lệ.";
                return RedirectToAction(nameof(Index), new { semesterName = semester });
            }

            criterion.EvidenceLink = string.IsNullOrWhiteSpace(cleanLink) ? null : cleanLink;
            criterion.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã cập nhật minh chứng.";
            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearEvidence(int id, string? semesterName)
        {
            string userId = GetCurrentUserId();
            string semester = NormalizeSemesterName(userId, semesterName);
            var criterion = _context.TrainingCriteria.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (criterion == null)
            {
                return NotFound();
            }

            criterion.EvidenceLink = null;
            criterion.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đã xóa minh chứng. Tiêu chí rèn luyện vẫn được giữ lại.";
            return RedirectToAction(nameof(Index), new { semesterName = semester });
        }

        private void EnsureDefaultSemesters(string userId)
        {
            bool hasSemester = _context.TrainingSemesters.Any(x => x.UserId == userId);

            if (hasSemester)
            {
                return;
            }

            foreach (string semesterName in DefaultSemesterNames)
            {
                _context.TrainingSemesters.Add(new TrainingSemester
                {
                    UserId = userId,
                    Name = semesterName,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }

            _context.SaveChanges();
        }

        private string NormalizeSemesterName(string userId, string? semesterName, List<TrainingSemester>? semesters = null)
        {
            semesters ??= _context.TrainingSemesters
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.Id)
                .ToList();

            if (!string.IsNullOrWhiteSpace(semesterName))
            {
                string cleanSemester = semesterName.Trim();
                if (semesters.Any(x => x.Name == cleanSemester))
                {
                    return cleanSemester;
                }
            }

            return semesters.FirstOrDefault()?.Name ?? DefaultSemesterNames[0];
        }

        private static bool IsValidEvidenceLink(string link)
        {
            return Uri.TryCreate(link, UriKind.Absolute, out Uri? uri)
                && (uri.Host.Equals("drive.google.com", StringComparison.OrdinalIgnoreCase)
                    || uri.Host.Equals("docs.google.com", StringComparison.OrdinalIgnoreCase))
                && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
