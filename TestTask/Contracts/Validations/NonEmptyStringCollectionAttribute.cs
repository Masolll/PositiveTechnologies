using System.ComponentModel.DataAnnotations;

namespace TestTask.Contracts.Validations
{
    public class NonEmptyStringCollectionAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not IEnumerable<string> items)
                return false;

            return items.All(item => !string.IsNullOrWhiteSpace(item));
        }
    }
}
