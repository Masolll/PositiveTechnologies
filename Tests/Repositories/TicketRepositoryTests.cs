using Microsoft.EntityFrameworkCore;
using Tests.Repositories.Data;
using TestTask.Data.Repositories;
using TestTask.Models.Entities;
using TestTask.Models.Enums;
using Xunit;

namespace Tests.Repositories
{
    [Collection("Database collection")]
    public class TicketRepositoryTests
    {
        private readonly TestDatabaseFixture _fixture;

        public TicketRepositoryTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _fixture.InitializeDatabase();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnTickets()
        {
            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket1 = CreateTestTicket();
            var ticket2 = CreateTestTicket();

            await repository.CreateAsync(ticket1);
            await repository.CreateAsync(ticket2);

            var result = await repository.GetAllAsync();

            Assert.Contains(result, t => t.Id == ticket1.Id);
            Assert.Contains(result, t => t.Id == ticket2.Id);
        }

        [Fact]
        public async Task CreateAsync_ShouldSaveTicketToDatabase()
        {
            _fixture.InitializeDatabase();

            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket = CreateTestTicket();

            var createdTicket = await repository.CreateAsync(ticket);

            Assert.Equal(ticket.Id, createdTicket.Id);

            var savedTicket = await context.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == ticket.Id);

            Assert.NotNull(savedTicket);
            Assert.Equal(ticket.Description, savedTicket.Description);
            Assert.Equal(ticket.Priority, savedTicket.Priority);
            Assert.Equal(ticket.EstimatedCost, savedTicket.EstimatedCost);
        }

        [Fact]
        public async Task GetPagesAsync_ShouldReturnRequestedPage()
        {
            _fixture.InitializeDatabase();

            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket1 = CreateTestTicket();
            var ticket2 = CreateTestTicket();
            var ticket3 = CreateTestTicket();

            await repository.CreateAsync(ticket1);
            await repository.CreateAsync(ticket2);
            await repository.CreateAsync(ticket3);

            var (items, totalCount) = await repository.GetPagesAsync(1, 2);

            Assert.Equal(2, items.Count());
            Assert.True(totalCount >= 3);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnTicket_WhenTicketExists()
        {
            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket = CreateTestTicket();

            await repository.CreateAsync(ticket);

            var result = await repository.GetByIdAsync(ticket.Id);

            Assert.NotNull(result);
            Assert.Equal(ticket.Id, result.Id);
            Assert.Equal(ticket.Description, result.Description);
            Assert.Equal(ticket.Priority, result.Priority);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateTicket_WhenTicketExists()
        {
            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket = CreateTestTicket();

            await repository.CreateAsync(ticket);

            ticket.Priority = 5;
            ticket.EstimatedCost = 2500m;
            ticket.Description = "Ticket after update";

            var result = await repository.UpdateAsync(ticket);

            Assert.True(result);

            var updatedTicket = await repository.GetByIdAsync(ticket.Id);

            Assert.NotNull(updatedTicket);
            Assert.Equal(5, updatedTicket.Priority);
            Assert.Equal(2500m, updatedTicket.EstimatedCost);
            Assert.Equal("Ticket after update", updatedTicket.Description);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenTicketDoesNotExist()
        {
            _fixture.InitializeDatabase();

            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket = CreateTestTicket();

            var result = await repository.UpdateAsync(ticket);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteTicket_WhenTicketExists()
        {
            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var ticket = CreateTestTicket();

            await repository.CreateAsync(ticket);

            var result = await repository.DeleteAsync(ticket.Id);

            Assert.True(result);

            var deletedTicket = await repository.GetByIdAsync(ticket.Id);

            Assert.Null(deletedTicket);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenTicketDoesNotExist()
        {
            _fixture.InitializeDatabase();

            using var context = _fixture.CreateContext();
            var repository = new TicketRepository(context);

            var id = Guid.NewGuid();

            var result = await repository.DeleteAsync(id);

            Assert.False(result);
        }

        private SupportTicket CreateTestTicket()
        {
            return new SupportTicket
            {
                Id = Guid.NewGuid(),
                Priority = 3,
                EstimatedCost = 1500.50m,
                Rating = null,
                ExternalCode = 123456,
                AttachmentCount = 0,
                Description = "Test ticket",
                ContactEmail = "test@example.com",
                CreatedAt = DateTimeOffset.UtcNow,
                EstimatedDuration = TimeSpan.FromHours(2),
                StartDate = null,
                PlannedDate = new DateOnly(2026, 12, 10),
                IsActive = true,
                Status = TicketStatus.New,
                Category = TicketCategory.Other,
                Tags = ["test"],
                AttachmentIds = [],
                Metadata = new Dictionary<string, string>
                {
                    ["source"] = "test"
                },
                AllowedIpAddresses = ["127.0.0.1"],
                DivisionCode = 'A'
            };
        } 
    }
}
