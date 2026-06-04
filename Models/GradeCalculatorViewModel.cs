using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class GradeCalculatorViewModel
    {
        [Display(Name = "Loại tính điểm")]
        public string CalculationType { get; set; } = "HocPhan";

        public List<GradeComponentInput> Components { get; set; } = new List<GradeComponentInput>();

        public List<CourseGradeInput> Courses { get; set; } = new List<CourseGradeInput>();

        [Display(Name = "GPA tích lũy hiện tại")]
        public double CurrentGpa { get; set; }

        [Display(Name = "Tín chỉ đã tích lũy")]
        public int CompletedCredits { get; set; }

        [Display(Name = "GPA tích lũy mục tiêu")]
        public double TargetGpa { get; set; }

        [Display(Name = "Tổng tín chỉ toàn khóa")]
        public int TotalCredits { get; set; } = 120;

        public string? ResultTitle { get; set; }

        public string? ResultValue { get; set; }

        public string? ResultMessage { get; set; }

        public bool HasResult { get; set; }
    }

    public class GradeComponentInput
    {
        public string? Name { get; set; }

        public double Percent { get; set; }

        public double Score { get; set; }
    }

    public class CourseGradeInput
    {
        public string? CourseName { get; set; }

        public int Credits { get; set; }

        public double Grade10 { get; set; }
    }
}
