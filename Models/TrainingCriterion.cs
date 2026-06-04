using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class TrainingCriterion
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Học kỳ")]
        public string SemesterName { get; set; } = string.Empty;

        [Display(Name = "Tiêu chí rèn luyện")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Đã hoàn thành")]
        public bool IsCompleted { get; set; }

        [Display(Name = "Minh chứng Google Drive")]
        [Url(ErrorMessage = "Vui lòng nhập đường dẫn hợp lệ.")]
        public string? EvidenceLink { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
