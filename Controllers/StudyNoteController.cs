using UniTools.Data;
using UniTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace UniTools.Controllers
{
    [Authorize]
    public class StudyNoteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudyNoteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var notes = _context.StudyNotes
                .Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                notes = notes.Where(x =>
                    x.Title.Contains(search) ||
                    x.Content.Contains(search) ||
                    (x.Tag != null && x.Tag.Contains(search)));
            }

            var result = notes
                .OrderByDescending(x => x.IsPinned)
                .ThenByDescending(x => x.UpdatedAt)
                .ToList();

            ViewBag.Search = search;

            return View(result);
        }

        public IActionResult Create()
        {
            return View(new StudyNote());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudyNote note)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            note.UserId = userId;
            note.CreatedAt = DateTime.Now;
            note.UpdatedAt = DateTime.Now;

            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                return View(note);
            }

            _context.StudyNotes.Add(note);
            _context.SaveChanges();

            TempData["Success"] = "Đã thêm ghi chú học tập.";

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var note = _context.StudyNotes
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudyNote note)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                return View(note);
            }

            var existingNote = _context.StudyNotes
                .FirstOrDefault(x => x.Id == note.Id && x.UserId == userId);

            if (existingNote == null)
            {
                return NotFound();
            }

            existingNote.Title = note.Title;
            existingNote.Content = note.Content;
            existingNote.Tag = note.Tag;
            existingNote.IsPinned = note.IsPinned;
            existingNote.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            TempData["Success"] = "Đã cập nhật ghi chú.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var note = _context.StudyNotes
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (note == null)
            {
                return NotFound();
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var note = _context.StudyNotes
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (note == null)
            {
                return NotFound();
            }

            _context.StudyNotes.Remove(note);
            _context.SaveChanges();

            TempData["Success"] = "Đã xóa ghi chú.";

            return RedirectToAction("Index");
        }
    }
}