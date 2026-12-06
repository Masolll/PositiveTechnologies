using Moq;
using TestTask.Contracts.Dtos;
using TestTask.Contracts.Events;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Models.Entities;
using TestTask.Models.Enums;
using TestTask.Services;
using TestTask.Services.Interfaces;

namespace Tests.Services
{
    public class TicketServiceTests
    {
        private readonly Mock<ITicketRepository> _repositoryMock;
        private readonly Mock<ITicketNotifier> _notifierMock;
        private readonly TicketService _ticketService;

        public TicketServiceTests()
        {
            _repositoryMock = new Mock<ITicketRepository>();
            _notifierMock = new Mock<ITicketNotifier>();

            _ticketService = new TicketService(
                _repositoryMock.Object,
                _notifierMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateTicketAndNotify()
        {
            SupportTicket? createdTicket = null;

            _repositoryMock
                .Setup(repository => repository.CreateAsync(
                    It.IsAny<SupportTicket>()))
                .Callback<SupportTicket>(ticket => createdTicket = ticket)
                .ReturnsAsync((SupportTicket ticket) => ticket);

            var request = new CreateTicketRequest
            {
                Priority = 3,
                EstimatedCost = 1500m,
                ExternalCode = 12345,
                AttachmentCount = 2,
                Description = "Test ticket",
                ContactEmail = "test@example.com",
                EstimatedDuration = TimeSpan.FromHours(2),
                PlannedDate = new DateOnly(2026, 12, 10),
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

            var result = await _ticketService.CreateAsync(request);

            Assert.NotNull(createdTicket);

            Assert.Equal(result.Id, createdTicket.Id);
            Assert.NotEqual(Guid.Empty, result.Id);

            Assert.Equal(request.Priority, result.Priority);
            Assert.Equal(request.EstimatedCost, result.EstimatedCost);
            Assert.Equal(request.ExternalCode, result.ExternalCode);
            Assert.Equal(request.AttachmentCount, result.AttachmentCount);
            Assert.Equal(request.Description, result.Description);
            Assert.Equal(request.ContactEmail, result.ContactEmail);

            Assert.Null(result.Rating);
            Assert.Null(result.StartDate);
            Assert.True(result.IsActive);
            Assert.Equal(TicketStatus.New, result.Status);

            Assert.True(result.CreatedAt <= DateTimeOffset.UtcNow);

            _repositoryMock.Verify(
                repository => repository.CreateAsync(
                    It.IsAny<SupportTicket>()),
                Times.Once);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.Is<TicketChangedEvent>(notification =>
                        notification.TicketId == result.Id &&
                        notification.ChangeType == TicketChangeType.Created)),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateTicketAndNotify()
        {
            var id = Guid.NewGuid();
            var oldTicket = GetTestTicket(id);
            SupportTicket? updatedTicket = null;

            _repositoryMock
                .Setup(repository => repository.GetByIdAsync(id))
                .ReturnsAsync(oldTicket);

            _repositoryMock
                .Setup(repository => repository.UpdateAsync(
                    It.IsAny<SupportTicket>()))
                .Callback<SupportTicket>(ticket => updatedTicket = ticket)
                .ReturnsAsync(true);

            var request = GetTestUpdateRequest();

            var result = await _ticketService.UpdateAsync(id, request);

            Assert.True(result);
            Assert.NotNull(updatedTicket);

            Assert.Equal(id, updatedTicket.Id);
            Assert.Equal(request.Description, updatedTicket.Description);
            Assert.Equal(request.Priority, updatedTicket.Priority);

            // Дата создания должна сохраниться.
            Assert.Equal(oldTicket.CreatedAt, updatedTicket.CreatedAt);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.Is<TicketChangedEvent>(notification =>
                        notification.TicketId == id &&
                        notification.ChangeType == TicketChangeType.Updated)),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenTicketDoesNotExist()
        {
            var id = Guid.NewGuid();

            _repositoryMock
                .Setup(repository => repository.GetByIdAsync(id))
                .ReturnsAsync((SupportTicket?)null);

            var result = await _ticketService.UpdateAsync(
                id,
                GetTestUpdateRequest());

            Assert.False(result);

            _repositoryMock.Verify(
                repository => repository.UpdateAsync(
                    It.IsAny<SupportTicket>()),
                Times.Never);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.IsAny<TicketChangedEvent>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ShouldNotNotify_WhenRepositoryUpdateFails()
        {
            var id = Guid.NewGuid();
            var oldTicket = GetTestTicket(id);

            _repositoryMock
                .Setup(repository => repository.GetByIdAsync(id))
                .ReturnsAsync(oldTicket);

            _repositoryMock
                .Setup(repository => repository.UpdateAsync(
                    It.IsAny<SupportTicket>()))
                .ReturnsAsync(false);

            var result = await _ticketService.UpdateAsync(
                id,
                GetTestUpdateRequest());

            Assert.False(result);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.IsAny<TicketChangedEvent>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteTicketAndNotify()
        {
            var id = Guid.NewGuid();

            _repositoryMock
                .Setup(repository => repository.DeleteAsync(id))
                .ReturnsAsync(true);

            var result = await _ticketService.DeleteAsync(id);

            Assert.True(result);

            _repositoryMock.Verify(
                repository => repository.DeleteAsync(id),
                Times.Once);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.Is<TicketChangedEvent>(notification =>
                        notification.TicketId == id &&
                        notification.ChangeType == TicketChangeType.Deleted)),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldNotNotify_WhenRepositoryDeleteFails()
        {
            var id = Guid.NewGuid();

            _repositoryMock
                .Setup(repository => repository.DeleteAsync(id))
                .ReturnsAsync(false);

            var result = await _ticketService.DeleteAsync(id);

            Assert.False(result);

            _notifierMock.Verify(
                notifier => notifier.NotifyAsync(
                    It.IsAny<TicketChangedEvent>()),
                Times.Never);
        }

        private static SupportTicket GetTestTicket(Guid id)
        {
            return new SupportTicket
            {
                Id = id,
                Priority = 2,
                EstimatedCost = 1000m,
                Rating = 4.5,
                ExternalCode = 12345,
                AttachmentCount = 1,
                Description = "Old ticket",
                ContactEmail = "old@example.com",
                CreatedAt = new DateTimeOffset(
                    2026, 1, 1, 10, 0, 0, TimeSpan.Zero),
                EstimatedDuration = TimeSpan.FromHours(1),
                StartDate = new DateTime(2026, 1, 2),
                PlannedDate = new DateOnly(2026, 1, 3),
                IsActive = true,
                Status = TicketStatus.New,
                Category = (TicketCategory)0,
                Tags = ["old"],
                AttachmentIds = [],
                Metadata = [],
                AllowedIpAddresses = [],
                DivisionCode = 'A'
            };
        }

        private static UpdateTicketRequest GetTestUpdateRequest()
        {
            return new UpdateTicketRequest
            {
                Priority = 4,
                EstimatedCost = 2000m,
                Rating = 5,
                ExternalCode = 54321,
                AttachmentCount = 3,
                Description = "Updated ticket",
                ContactEmail = "updated@example.com",
                EstimatedDuration = TimeSpan.FromHours(3),
                StartDate = new DateTime(2026, 2, 1),
                PlannedDate = new DateOnly(2026, 2, 2),
                IsActive = false,
                Status = TicketStatus.New,
                Category = (TicketCategory)0,
                Tags = ["updated"],
                AttachmentIds = [],
                Metadata = [],
                AllowedIpAddresses = [],
                DivisionCode = 'B'
            };
        }
    }
}
