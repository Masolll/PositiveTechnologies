using System.ComponentModel.DataAnnotations;
using TestTask.Models.Enums;
using TestTask.Contracts.Validations;

namespace TestTask.Contracts.Dtos
{
    public class CreateTicketRequest
    {
        //Id нет

        [Range(1, 5)]
        public byte Priority { get; set; }

        [Range(typeof(decimal), "0", $"79228162514264337593543950335")] //decimal.MaxValue
        public decimal EstimatedCost { get; set; }

        //Rating нет. Заполняется при обновлении

        public long ExternalCode { get; set; }

        [Range(0, int.MaxValue)]
        public int AttachmentCount { get; set; }


        [Required]
        public string Description { get; set; } = string.Empty;

        [EmailAddress]
        public string? ContactEmail { get; set; }


        //CreatedAt нет. При создании DateTimeOffset.UtcNow
        public TimeSpan? EstimatedDuration { get; set; }
        //StartDate нет. Заполняется при обновлении
        public DateOnly? PlannedDate { get; set; }

        //IsActive нет. При создании по умолчанию true

        //Status нет. При создании по умолчанию New

        [EnumDataType(typeof(TicketCategory))]
        public TicketCategory Category { get; set; }

        [NonEmptyStringCollection]
        public List<string> Tags { get; set; } = [];
        public List<Guid> AttachmentIds { get; set; } = [];

        [ValidMetadata]
        public Dictionary<string, string> Metadata { get; set; } = [];

        [IpAddressArray]
        public string[] AllowedIpAddresses { get; set; } = [];

        public char DivisionCode { get; set; }
    }
}
