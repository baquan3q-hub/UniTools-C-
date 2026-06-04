using UniTools.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace UniTools.Controllers
{
    public class TuitionController : Controller
    {
        public IActionResult Index()
        {
            return View(new TuitionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(TuitionViewModel model)
        {
            if (model.Credits <= 0)
            {
                model.SetResult("Lỗi dữ liệu", "Số tín chỉ phải lớn hơn 0.");
                return View(model);
            }

            if (model.PricePerCredit <= 0)
            {
                model.SetResult("Lỗi dữ liệu", "Đơn giá một tín chỉ phải lớn hơn 0.");
                return View(model);
            }

            if (model.DiscountPercent < 0 || model.DiscountPercent > 100)
            {
                model.SetResult("Lỗi dữ liệu", "Phần trăm miễn giảm phải nằm trong khoảng từ 0 đến 100.");
                return View(model);
            }

            model.TotalBeforeDiscount = model.Credits * model.PricePerCredit;
            model.DiscountAmount = model.TotalBeforeDiscount * model.DiscountPercent / 100;
            model.FinalAmount = model.TotalBeforeDiscount - model.DiscountAmount;
            model.HasResult = true;
            return View(model);
        }
    }
}
