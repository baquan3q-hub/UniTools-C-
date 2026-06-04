using System.ComponentModel.DataAnnotations;

namespace UniTools.Models
{
    public class TuitionViewModel
    {
        [Display(Name = "Số tín chỉ đăng ký")]
        public int Credits { get; set; }

        [Display(Name = "Đơn giá một tín chỉ")]
        public double PricePerCredit { get; set; }

        [Display(Name = "Miễn giảm (%)")]
        public double DiscountPercent { get; set; }

        public double TotalBeforeDiscount { get; set; }
        public double DiscountAmount { get; set; }
        public double FinalAmount { get; set; }
        public bool HasResult { get; set; }
        public bool HasError { get; set; }
        public string? ResultTitle { get; set; }
        public string? ResultMessage { get; set; }

        public void SetResult(string title, string message)
        {
            HasResult = false;
            HasError = true;
            ResultTitle = title;
            ResultMessage = message;
        }
    }
}
