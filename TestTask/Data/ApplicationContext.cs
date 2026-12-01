using Microsoft.EntityFrameworkCore;
using TestTask.Models.Entities;

namespace TestTask.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<SupportTicket> Tickets { get; set; }

        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
