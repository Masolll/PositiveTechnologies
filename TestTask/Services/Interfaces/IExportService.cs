using TestTask.Contracts.Dtos;

namespace TestTask.Services.Interfaces
{
    public interface IExportService
    {
        Task ExportAsync(CancellationToken ct = default);
    }
}
