using System.ComponentModel.DataAnnotations;
using System.Net;

namespace TestTask.Contracts.Validations
{
    public class IpAddressArrayAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not string[] addresses)
                return false;

            foreach (var address in addresses)
            {
                if (string.IsNullOrWhiteSpace(address))
                    return false;

                if (!IPAddress.TryParse(address, out _))
                    return false;
            }

            return true;
        }
    }
}
