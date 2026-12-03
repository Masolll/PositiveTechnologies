using System.ComponentModel.DataAnnotations;
using TestTask.Models.Enums;

namespace TestTask.Contracts.Tickets
{
    public class CreateTicketRequest
    {
        //Id нет

        [Range(1, 5)]
        public byte Priority { get; set; }

        [Range(0, double.MaxValue)]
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
        public TicketCategory Category { get; set; }

        public List<string> Tags { get; set; } = [];
        public List<Guid> AttachmentIds { get; set; } = [];

        public Dictionary<string, string> Metadata { get; set; } = [];

        public string[] AllowedIpAddresses { get; set; } = [];

        public char DivisionCode { get; set; }
    }
}
