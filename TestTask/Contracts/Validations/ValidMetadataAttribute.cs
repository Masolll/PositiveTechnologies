using Microsoft.Net.Http.Headers;
using System.ComponentModel.DataAnnotations;

namespace TestTask.Contracts.Validations
{
    public class ValidMetadataAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not Dictionary<string, string> items)
                return false;

            return items.All(pair 
                => !string.IsNullOrWhiteSpace(pair.Key) 
                && !string.IsNullOrWhiteSpace(pair.Value));
        }
    }
}
