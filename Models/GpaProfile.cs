using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class GpaProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Range(0, 4, ErrorMessage = "GPA tích lũy hiện tại phải từ 0 đến 4.")]
        [Display(Name = "GPA tích lũy hiện tại")]
        public double CurrentGpa { get; set; }

        [Range(0, 300, ErrorMessage = "Số tín chỉ đã tích lũy phải từ 0 đến 300.")]
        [Display(Name = "Số tín chỉ đã tích lũy")]
        public int CompletedCredits { get; set; }

        [Range(0, 4, ErrorMessage = "GPA tích lũy mục tiêu phải từ 0 đến 4.")]
        [Display(Name = "GPA tích lũy mục tiêu")]
        public double TargetGpa { get; set; }

        [Range(1, 300, ErrorMessage = "Tổng tín chỉ toàn khóa phải từ 1 đến 300.")]
        [Display(Name = "Tổng tín chỉ toàn khóa")]
        public int TotalCredits { get; set; }

        [Display(Name = "Loại bằng mong muốn")]
        public string? TargetRank { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}