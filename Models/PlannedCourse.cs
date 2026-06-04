using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class PlannedCourse
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên môn học.")]
        [Display(Name = "Tên môn học")]
        public string CourseName { get; set; } = string.Empty;

        [Range(1, 20, ErrorMessage = "Số tín chỉ phải từ 1 đến 20.")]
        [Display(Name = "Số tín chỉ")]
        public int Credits { get; set; }

        [Display(Name = "Học kỳ dự kiến")]
        public string? Semester { get; set; }

        [Range(0, 4, ErrorMessage = "Điểm mong muốn hệ 4 phải từ 0 đến 4.")]
        [Display(Name = "Điểm mong muốn hệ 4")]
        public double ExpectedGrade4 { get; set; }

        [Display(Name = "Mức độ khó")]
        public string? Difficulty { get; set; }

        [Display(Name = "Trạng thái")]
        public string? Status { get; set; }

        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}