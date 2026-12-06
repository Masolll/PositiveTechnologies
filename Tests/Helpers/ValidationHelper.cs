using System.ComponentModel.DataAnnotations;

namespace Tests.Helpers
{
    public static class ValidationHelper
    {
        public static IList<ValidationResult> Validate(object model)
        {
            var validationResults = new List<ValidationResult>();

            var validationContext = new ValidationContext(model);

            Validator.TryValidateObject(
                model,
                validationContext,
                validationResults,
                validateAllProperties: true
            );

            return validationResults;
        }
    }
}

