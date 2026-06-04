using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UniTools.ModelBinders
{
    public class FlexibleDoubleModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var modelType = context.Metadata.ModelType;
            var nullableType = Nullable.GetUnderlyingType(modelType);

            if (modelType == typeof(double) || nullableType == typeof(double))
            {
                return new FlexibleDoubleModelBinder();
            }

            return null;
        }
    }
}
