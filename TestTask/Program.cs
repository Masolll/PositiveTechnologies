using TestTask.Services.Interfaces;
using TestTask.Services;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using TestTask.Data;
using TestTask.Hubs;

namespace TestTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ApplicationContext>(options => 
                options.UseNpgsql(
                    builder.Configuration.GetConnectionString("DefaultConnection")
            ));

            builder.Services.AddScoped<ITicketService, TicketService>();
            builder.Services.AddScoped<ITicketRepository, TicketRepository>();
            builder.Services.AddSignalR();
            builder.Services.AddScoped<ITicketNotifier, SignalRTicketNotifier>();
            builder.Services.AddScoped<IExportService, ExportService>();
            builder.Services.AddHttpClient<IExportHttpClient, ExportHttpClient>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.MapHub<TicketHub>("/hubs/tickets");

            app.Run();
        }
    }
}
