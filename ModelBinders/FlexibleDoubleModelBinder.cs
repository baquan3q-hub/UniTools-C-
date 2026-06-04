using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;

namespace UniTools.ModelBinders
{
    public class FlexibleDoubleModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

            var rawValue = valueProviderResult.FirstValue;

            if (string.IsNullOrWhiteSpace(rawValue))
            {
                if (IsNullableDouble(bindingContext.ModelType))
                {
                    bindingContext.Result = ModelBindingResult.Success(null);
                }

                return Task.CompletedTask;
            }

            rawValue = rawValue.Trim();

            if (TryParseFlexibleDouble(rawValue, out double parsedValue))
            {
                bindingContext.Result = ModelBindingResult.Success(parsedValue);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    $"Giá trị '{rawValue}' không phải là số hợp lệ.");
            }

            return Task.CompletedTask;
        }

        private static bool IsNullableDouble(Type modelType)
        {
            return Nullable.GetUnderlyingType(modelType) == typeof(double);
        }

        private static bool TryParseFlexibleDouble(string value, out double result)
        {
            value = value.Replace(" ", "");

            // Người dùng Việt Nam có thể nhập 3,34 hoặc 3.34.
            // Với dữ liệu GPA/điểm, dấu chấm và dấu phẩy đều được hiểu là dấu thập phân.
            if (value.Contains(',') && value.Contains('.'))
            {
                int lastComma = value.LastIndexOf(',');
                int lastDot = value.LastIndexOf('.');

                if (lastComma > lastDot)
                {
                    value = value.Replace(".", "").Replace(',', '.');
                }
                else
                {
                    value = value.Replace(",", "");
                }
            }
            else
            {
                value = value.Replace(',', '.');
            }

            return double.TryParse(
                value,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out result);
        }
    }
}
