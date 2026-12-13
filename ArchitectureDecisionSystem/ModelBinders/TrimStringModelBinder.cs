
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ArchitectureDecisionSystem.ModelBinders
{
    public class TrimStringModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(
                bindingContext.ModelName);

            if (valueResult == ValueProviderResult.None)
                return Task.CompletedTask;

            bindingContext.ModelState.SetModelValue(
                bindingContext.ModelName, valueResult);

            var value = valueResult.FirstValue;

            bindingContext.Result = ModelBindingResult.Success(
                string.IsNullOrWhiteSpace(value) ? null : value.Trim());

            return Task.CompletedTask;
        }
    }

    public class TrimStringModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(string))
                return new TrimStringModelBinder();

            return null;
        }
    }
}
