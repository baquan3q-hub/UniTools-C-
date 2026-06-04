using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class TrainingSemester
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Tên học kỳ")]
        [Required(ErrorMessage = "Vui lòng nhập tên học kỳ.")]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
