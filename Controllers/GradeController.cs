using UniTools.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UniTools.Controllers
{
    public class GradeController : Controller
    {
        public IActionResult Index()
        {
            return View(CreateDefaultModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(GradeCalculatorViewModel model)
        {
            EnsureRows(model);

            if (model.CalculationType == "HocPhan")
            {
                CalculateCourseGrade(model);
            }
            else if (model.CalculationType == "HocKy")
            {
                CalculateSemesterGpa(model);
            }
            else if (model.CalculationType == "TichLuy")
            {
                CalculateCumulativeGpa(model);
            }
            else if (model.CalculationType == "KyVong")
            {
                CalculateTargetGpa(model);
            }

            return View(model);
        }

        private GradeCalculatorViewModel CreateDefaultModel()
        {
            var model = new GradeCalculatorViewModel();

            model.Components.Add(new GradeComponentInput
            {
                Name = "Chuyên cần",
                Percent = 10,
                Score = 0
            });

            model.Components.Add(new GradeComponentInput
            {
                Name = "Giữa kỳ",
                Percent = 30,
                Score = 0
            });

            model.Components.Add(new GradeComponentInput
            {
                Name = "Cuối kỳ",
                Percent = 60,
                Score = 0
            });

            model.Courses.Add(new CourseGradeInput());
            model.Courses.Add(new CourseGradeInput());
            model.Courses.Add(new CourseGradeInput());

            model.TotalCredits = 120;

            return model;
        }

        private void EnsureRows(GradeCalculatorViewModel model)
        {
            if (model.Components == null)
            {
                model.Components = new List<GradeComponentInput>();
            }

            if (model.Courses == null)
            {
                model.Courses = new List<CourseGradeInput>();
            }

            if (!model.Components.Any())
            {
                model.Components.Add(new GradeComponentInput());
            }

            if (!model.Courses.Any())
            {
                model.Courses.Add(new CourseGradeInput());
            }
        }

        private void CalculateCourseGrade(GradeCalculatorViewModel model)
        {
            var validComponents = model.Components
                .Where(x => x.Percent > 0 || x.Score > 0 || !string.IsNullOrWhiteSpace(x.Name))
                .ToList();

            if (!validComponents.Any())
            {
                SetResult(model, "Lỗi dữ liệu", "Không tính được", "Vui lòng nhập ít nhất một đầu điểm.");
                return;
            }

            if (validComponents.Any(x => x.Percent <= 0))
            {
                SetResult(model, "Lỗi tỷ lệ điểm", "Không tính được", "Mỗi đầu điểm được nhập phải có tỷ lệ phần trăm lớn hơn 0.");
                return;
            }

            double totalPercent = validComponents.Sum(x => x.Percent);

            if (Math.Abs(totalPercent - 100) > 0.01)
            {
                SetResult(model, "Lỗi tỷ lệ điểm", "Không tính được", $"Tổng tỷ lệ hiện tại là {totalPercent:0.##}%. Tổng tỷ lệ phải bằng 100%.");
                return;
            }

            if (validComponents.Any(x => x.Score < 0 || x.Score > 10))
            {
                SetResult(model, "Lỗi điểm số", "Không tính được", "Điểm thành phần phải nằm trong khoảng từ 0 đến 10.");
                return;
            }

            double finalScore = validComponents.Sum(x => x.Score * x.Percent / 100);

            double roundedScore = RoundVnuScore(finalScore);
            var vnuGrade = ConvertToVnuGrade(roundedScore);

            SetResult(
                model,
                "Kết quả điểm học phần",
                roundedScore.ToString("0.0"),
                $"Điểm chữ VNU: {vnuGrade.Letter} | Điểm hệ 4: {vnuGrade.Grade4:0.0}"
            );
        }

        private void CalculateSemesterGpa(GradeCalculatorViewModel model)
        {
            var validCourses = model.Courses
                .Where(x => x.Credits > 0 || x.Grade10 > 0 || !string.IsNullOrWhiteSpace(x.CourseName))
                .ToList();

            if (!validCourses.Any())
            {
                SetResult(model, "Lỗi dữ liệu", "Không tính được", "Vui lòng nhập ít nhất một môn học.");
                return;
            }

            if (validCourses.Any(x => x.Credits <= 0))
            {
                SetResult(model, "Lỗi tín chỉ", "Không tính được", "Mỗi môn học được nhập phải có số tín chỉ lớn hơn 0.");
                return;
            }

            if (validCourses.Any(x => x.Grade10 < 0 || x.Grade10 > 10))
            {
                SetResult(model, "Lỗi điểm số", "Không tính được", "Điểm môn học phải nằm trong khoảng từ 0 đến 10.");
                return;
            }

            int totalCredits = validCourses.Sum(x => x.Credits);
            double semesterGpa = validCourses.Sum(x => ConvertToVnuGrade(RoundVnuScore(x.Grade10)).Grade4 * x.Credits) / totalCredits;

            SetResult(
                model,
                "Kết quả GPA học kỳ",
                semesterGpa.ToString("0.00"),
                $"Tổng số tín chỉ học kỳ: {totalCredits}. Điểm hệ 10 đã được quy đổi sang hệ 4 theo thang VNU."
            );
        }

        private void CalculateCumulativeGpa(GradeCalculatorViewModel model)
        {
            var validCourses = model.Courses
                .Where(x => x.Credits > 0 || x.Grade10 > 0 || !string.IsNullOrWhiteSpace(x.CourseName))
                .ToList();

            if (model.CurrentGpa < 0 || model.CurrentGpa > 4)
            {
                SetResult(model, "Lỗi GPA tích lũy hiện tại", "Không tính được", "GPA tích lũy hiện tại phải nằm trong khoảng từ 0 đến 4.");
                return;
            }

            if (model.CompletedCredits < 0)
            {
                SetResult(model, "Lỗi tín chỉ", "Không tính được", "Tín chỉ đã tích lũy không hợp lệ.");
                return;
            }

            if (!validCourses.Any())
            {
                SetResult(model, "Lỗi dữ liệu", "Không tính được", "Vui lòng nhập các môn học mới.");
                return;
            }

            if (validCourses.Any(x => x.Credits <= 0))
            {
                SetResult(model, "Lỗi tín chỉ", "Không tính được", "Mỗi môn học mới phải có số tín chỉ lớn hơn 0.");
                return;
            }

            if (validCourses.Any(x => x.Grade10 < 0 || x.Grade10 > 10))
            {
                SetResult(model, "Lỗi điểm số", "Không tính được", "Điểm môn học phải nằm trong khoảng từ 0 đến 10.");
                return;
            }

            int newCredits = validCourses.Sum(x => x.Credits);
            int totalCreditsAfter = model.CompletedCredits + newCredits;

            if (totalCreditsAfter <= 0)
            {
                SetResult(model, "Lỗi dữ liệu", "Không tính được", "Tổng tín chỉ sau khi cộng môn mới không hợp lệ.");
                return;
            }

            double newGpa =
                ((model.CurrentGpa * model.CompletedCredits) +
                validCourses.Sum(x => ConvertToVnuGrade(RoundVnuScore(x.Grade10)).Grade4 * x.Credits))
                / totalCreditsAfter;

            SetResult(
                model,
                "Kết quả GPA tích lũy mới",
                newGpa.ToString("0.00"),
                $"Tổng tín chỉ sau khi cộng môn mới: {totalCreditsAfter}. Các môn mới đã được quy đổi theo thang điểm 4 VNU."
            );
        }

        private void CalculateTargetGpa(GradeCalculatorViewModel model)
        {
            if (model.TargetGpa < 0 || model.TargetGpa > 4)
            {
                SetResult(model, "Lỗi GPA tích lũy mục tiêu", "Không tính được", "GPA tích lũy mục tiêu phải nằm trong khoảng từ 0 đến 4.");
                return;
            }

            if (model.CurrentGpa < 0 || model.CurrentGpa > 4)
            {
                SetResult(model, "Lỗi GPA tích lũy hiện tại", "Không tính được", "GPA tích lũy hiện tại phải nằm trong khoảng từ 0 đến 4.");
                return;
            }

            int remainingCredits = model.TotalCredits - model.CompletedCredits;

            if (remainingCredits <= 0)
            {
                SetResult(model, "Lỗi tín chỉ", "Không tính được", "Tổng tín chỉ toàn khóa phải lớn hơn tín chỉ đã tích lũy.");
                return;
            }

            double requiredGpa =
                ((model.TargetGpa * model.TotalCredits) -
                (model.CurrentGpa * model.CompletedCredits))
                / remainingCredits;

            string message;

            if (requiredGpa > 4)
            {
                message = "Mục tiêu này rất khó đạt vì GPA cần đạt vượt quá 4.0.";
            }
            else if (requiredGpa <= 0)
            {
                message = "Bạn đã đạt hoặc vượt GPA mục tiêu hiện tại.";
            }
            else
            {
                message = $"Bạn còn {remainingCredits} tín chỉ và cần đạt trung bình khoảng {requiredGpa:0.00} ở phần tín chỉ còn lại.";
            }

            SetResult(
                model,
                "GPA cần đạt",
                requiredGpa.ToString("0.00"),
                message
            );
        }

        private void SetResult(GradeCalculatorViewModel model, string title, string value, string message)
        {
            model.HasResult = true;
            model.ResultTitle = title;
            model.ResultValue = value;
            model.ResultMessage = message;
        }

        private double RoundVnuScore(double score)
        {
            return Math.Round(score, 1, MidpointRounding.AwayFromZero);
        }

        private (string Letter, double Grade4) ConvertToVnuGrade(double score)
        {
            if (score >= 9.0)
            {
                return ("A+", 4.0);
            }

            if (score >= 8.5)
            {
                return ("A", 3.7);
            }

            if (score >= 8.0)
            {
                return ("B+", 3.5);
            }

            if (score >= 7.0)
            {
                return ("B", 3.0);
            }

            if (score >= 6.5)
            {
                return ("C+", 2.5);
            }

            if (score >= 5.5)
            {
                return ("C", 2.0);
            }

            if (score >= 5.0)
            {
                return ("D+", 1.5);
            }

            if (score >= 4.0)
            {
                return ("D", 1.0);
            }

            return ("F", 0);
        }
    }
}
