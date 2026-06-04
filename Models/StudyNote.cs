using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class StudyNote
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề ghi chú.")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung ghi chú.")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Nhãn")]
        public string? Tag { get; set; }

        [Display(Name = "Ghim ghi chú")]
        public bool IsPinned { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}