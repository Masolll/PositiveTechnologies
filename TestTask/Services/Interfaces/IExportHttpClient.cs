using TestTask.Contracts.Dtos;

namespace TestTask.Services.Interfaces
{
    public interface IExportHttpClient
    {
        Task ExportAsync(ExportTicketsRequest request, CancellationToken ct = default);
    }
}
