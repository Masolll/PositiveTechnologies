using System.ComponentModel.DataAnnotations;
using TestTask.Models.Enums;
using TestTask.Contracts.Validations;

namespace TestTask.Contracts.Dtos
{
    public class UpdateTicketRequest
    {
        //Id нет
        
        [Range(1, 5)]
        public byte Priority { get; set; }

        [Range(typeof(decimal), "0", $"79228162514264337593543950335")] //decimal.MaxValue
        public decimal EstimatedCost { get; set; }

        [Range(1, 5)]
        public double? Rating { get; set; }

        public long ExternalCode { get; set; }

        [Range(0, int.MaxValue)]
        public int AttachmentCount { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [EmailAddress]
        public string? ContactEmail { get; set; }

        //CreatedAt нет
        public TimeSpan? EstimatedDuration { get; set; }
        public DateTime? StartDate { get; set; }
        public DateOnly? PlannedDate { get; set; }

        public bool IsActive { get; set; }

        [EnumDataType(typeof(TicketStatus))]
        public TicketStatus Status { get; set; }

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
