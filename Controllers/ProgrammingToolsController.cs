using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace UniTools.Controllers
{
    public class ProgrammingToolsController : Controller
    {
        public IActionResult Prime() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Prime(int number)
        {
            ViewBag.Number = number;
            if (number < 2)
            {
                ViewBag.Result = $"{number} không phải là số nguyên tố vì số nguyên tố phải lớn hơn hoặc bằng 2.";
                ViewBag.IsSuccess = false;
                return View();
            }

            var divisors = new List<int>();
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                {
                    divisors.Add(i);
                    if (i != number / i) divisors.Add(number / i);
                }
            }

            if (!divisors.Any())
            {
                ViewBag.Result = $"{number} là số nguyên tố.";
                ViewBag.IsSuccess = true;
            }
            else
            {
                divisors.Sort();
                ViewBag.Result = $"{number} không phải là số nguyên tố vì chia hết cho {string.Join(", ", divisors)}.";
                ViewBag.IsSuccess = false;
            }
            return View();
        }

        public IActionResult Factorial() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Factorial(int n)
        {
            ViewBag.N = n;
            if (n < 0)
            {
                ViewBag.Result = "Không thể tính giai thừa của số âm.";
                ViewBag.IsSuccess = false;
                return View();
            }
            if (n > 50)
            {
                ViewBag.Result = "Vui lòng nhập n không quá 50 để kết quả hiển thị gọn và tránh quá lớn.";
                ViewBag.IsSuccess = false;
                return View();
            }

            BigInteger result = 1;
            var steps = new List<string>();
            for (int i = 1; i <= n; i++)
            {
                result *= i;
                steps.Add(i.ToString());
            }
            ViewBag.Result = $"{n}! = {result}";
            ViewBag.Process = n == 0 ? "0! = 1" : $"{n}! = {string.Join(" × ", steps)}";
            ViewBag.IsSuccess = true;
            return View();
        }

        public IActionResult Equation() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Equation(string equationType, double a, double b, double c)
        {
            ViewBag.EquationType = equationType;
            ViewBag.A = a;
            ViewBag.B = b;
            ViewBag.C = c;
            ViewBag.IsSuccess = true;

            if (equationType == "linear")
            {
                if (a == 0 && b == 0)
                {
                    ViewBag.Result = "Phương trình có vô số nghiệm.";
                }
                else if (a == 0)
                {
                    ViewBag.Result = "Phương trình vô nghiệm.";
                    ViewBag.IsSuccess = false;
                }
                else
                {
                    double x = -b / a;
                    ViewBag.Result = $"Nghiệm của phương trình là x = {x:0.###}";
                }
                return View();
            }

            if (a == 0)
            {
                if (b == 0 && c == 0)
                {
                    ViewBag.Result = "Phương trình có vô số nghiệm.";
                }
                else if (b == 0)
                {
                    ViewBag.Result = "Phương trình vô nghiệm.";
                    ViewBag.IsSuccess = false;
                }
                else
                {
                    double x = -c / b;
                    ViewBag.Result = $"Vì a = 0, phương trình trở thành bậc nhất. Nghiệm: x = {x:0.###}";
                }
                return View();
            }

            double delta = b * b - 4 * a * c;
            ViewBag.Delta = delta;
            if (delta < 0)
            {
                ViewBag.Result = $"Delta = {delta:0.###}. Phương trình vô nghiệm trong tập số thực.";
                ViewBag.IsSuccess = false;
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                ViewBag.Result = $"Delta = 0. Phương trình có nghiệm kép x = {x:0.###}";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                ViewBag.Result = $"Delta = {delta:0.###}. Phương trình có 2 nghiệm phân biệt: x1 = {x1:0.###}, x2 = {x2:0.###}";
            }
            return View();
        }

        public IActionResult Geometry() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Geometry(string shape, double a, double b, double c)
        {
            ViewBag.Shape = shape;
            ViewBag.A = a;
            ViewBag.B = b;
            ViewBag.C = c;
            ViewBag.IsSuccess = true;
            double area = 0;
            double perimeter = 0;

            if (shape == "square")
            {
                if (a <= 0) return GeometryError("Cạnh hình vuông phải lớn hơn 0.");
                area = a * a;
                perimeter = 4 * a;
            }
            else if (shape == "rectangle")
            {
                if (a <= 0 || b <= 0) return GeometryError("Chiều dài và chiều rộng phải lớn hơn 0.");
                area = a * b;
                perimeter = 2 * (a + b);
            }
            else if (shape == "circle")
            {
                if (a <= 0) return GeometryError("Bán kính phải lớn hơn 0.");
                area = Math.PI * a * a;
                perimeter = 2 * Math.PI * a;
            }
            else
            {
                if (a <= 0 || b <= 0 || c <= 0) return GeometryError("Ba cạnh tam giác phải lớn hơn 0.");
                if (a + b <= c || a + c <= b || b + c <= a) return GeometryError("Ba cạnh đã nhập không tạo thành tam giác hợp lệ.");
                perimeter = a + b + c;
                double p = perimeter / 2;
                area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            }

            ViewBag.Area = area;
            ViewBag.Perimeter = perimeter;
            ViewBag.Result = $"Chu vi = {perimeter:0.###}; Diện tích = {area:0.###}";
            return View();
        }

        private IActionResult GeometryError(string message)
        {
            ViewBag.Result = message;
            ViewBag.IsSuccess = false;
            return View("Geometry");
        }

        public IActionResult GcdLcm() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GcdLcm(int a, int b)
        {
            ViewBag.A = a;
            ViewBag.B = b;
            if (a == 0 && b == 0)
            {
                ViewBag.Result = "Không thể tính ƯCLN và BCNN khi cả hai số đều bằng 0.";
                ViewBag.IsSuccess = false;
                return View();
            }
            int gcd = Gcd(Math.Abs(a), Math.Abs(b));
            int lcm = a == 0 || b == 0 ? 0 : Math.Abs(a * b) / gcd;
            ViewBag.Gcd = gcd;
            ViewBag.Lcm = lcm;
            ViewBag.Result = $"ƯCLN = {gcd}; BCNN = {lcm}";
            ViewBag.IsSuccess = true;
            return View();
        }

        private int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;
        }

        public IActionResult SortNumbers() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SortNumbers(string numbers)
        {
            ViewBag.Numbers = numbers;
            try
            {
                var list = numbers.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(double.Parse)
                    .ToList();
                if (!list.Any())
                {
                    ViewBag.Result = "Vui lòng nhập ít nhất một số.";
                    ViewBag.IsSuccess = false;
                    return View();
                }
                ViewBag.Asc = string.Join(", ", list.OrderBy(x => x).Select(x => x.ToString("0.###")));
                ViewBag.Desc = string.Join(", ", list.OrderByDescending(x => x).Select(x => x.ToString("0.###")));
                ViewBag.Result = "Sắp xếp dãy số thành công.";
                ViewBag.IsSuccess = true;
            }
            catch
            {
                ViewBag.Result = "Dãy số chưa hợp lệ. Hãy nhập các số cách nhau bằng dấu phẩy, ví dụ: 5, 2, 9, 1.";
                ViewBag.IsSuccess = false;
            }
            return View();
        }
    }
}
