using Tests.Helpers;
using TestTask.Contracts.Dtos;
using TestTask.Models.Enums;

namespace Tests.Contracts
{
    public class UpdateTicketRequestTests
    {
        private UpdateTicketRequest GetValidRequest()
        {
            return new UpdateTicketRequest
            {
                Priority = 3,
                EstimatedCost = 1500m,
                Rating = 4,
                ExternalCode = 12345,
                AttachmentCount = 2,
                Description = "Test ticket",
                ContactEmail = "test@example.com",
                EstimatedDuration = TimeSpan.FromHours(2),
                StartDate = DateTime.UtcNow,
                PlannedDate = new DateOnly(2026, 12, 10),
                IsActive = true,
                Status = (TicketStatus)0,
                Category = (TicketCategory)0,
                Tags = ["test"],
                AttachmentIds = [Guid.NewGuid()],
                Metadata = new Dictionary<string, string>
                {
                    ["key"] = "value"
                },
                AllowedIpAddresses = ["127.0.0.1"],
                DivisionCode = 'A'
            };
        }

        [Fact]
        public void Validate_ShouldPass_WhenRequestIsValid()
        {
            var request = GetValidRequest();

            var errors = ValidationHelper.Validate(request);

            Assert.Empty(errors);
        }


        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void Validate_ShouldFail_WhenRatingIsOutOfRange(double rating)
        {
            var request = GetValidRequest();
            request.Rating = rating;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Rating)));
        }

        [Fact]
        public void Validate_ShouldPass_WhenRatingIsNull()
        {
            var request = GetValidRequest();
            request.Rating = null;

            var errors = ValidationHelper.Validate(request);

            Assert.DoesNotContain(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Rating)));
        }


        [Fact]
        public void Validate_ShouldFail_WhenStatusIsInvalid()
        {
            var request = GetValidRequest();
            request.Status = (TicketStatus)999;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Status)));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void Validate_ShouldFail_WhenPriorityIsOutOfRange(byte priority)
        {
            var request = GetValidRequest();
            request.Priority = priority;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Priority)));
        }

        [Fact]
        public void Validate_ShouldFail_WhenEstimatedCostIsNegative()
        {
            var request = GetValidRequest();
            request.EstimatedCost = -1m;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.EstimatedCost)));
        }


        [Fact]
        public void Validate_ShouldFail_WhenAttachmentCountIsNegative()
        {
            var request = GetValidRequest();
            request.AttachmentCount = -1;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.AttachmentCount)));
        }


        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Validate_ShouldFail_WhenDescriptionIsMissing(string? description)
        {
            var request = GetValidRequest();
            request.Description = description!;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Description)));
        }


        [Fact]
        public void Validate_ShouldFail_WhenContactEmailIsInvalid()
        {
            var request = GetValidRequest();
            request.ContactEmail = "invalid-email";

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.ContactEmail)));
        }


        [Fact]
        public void Validate_ShouldFail_WhenCategoryIsInvalid()
        {
            var request = GetValidRequest();
            request.Category = (TicketCategory)999;

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(UpdateTicketRequest.Category)));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_ShouldFail_WhenTagsContainEmptyOrWhitespaceString(string tag)
        {
            var request = GetValidRequest();
            request.Tags = [tag];

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(CreateTicketRequest.Tags)));
        }


        [Theory]
        [InlineData("", "value")]
        [InlineData("key", "")]
        [InlineData(" ", "value")]
        [InlineData("key", " ")]
        public void Validate_ShouldFail_WhenMetadataContainsEmptyOrWhitespaceKeyOrValue(
    string key,
    string value)
        {
            var request = GetValidRequest();
            request.Metadata = new Dictionary<string, string>
            {
                [key] = value
            };

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(CreateTicketRequest.Metadata)));
        }


        [Theory]
        [InlineData("invalid-ip")]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_ShouldFail_WhenAllowedIpAddressesContainInvalidAddress(string address)
        {
            var request = GetValidRequest();
            request.AllowedIpAddresses = [address];

            var errors = ValidationHelper.Validate(request);

            Assert.Contains(errors, error =>
                error.MemberNames.Contains(nameof(CreateTicketRequest.AllowedIpAddresses)));
        }
    }
}

