using Entities.DataTransferObjects.Report;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IReportService
{
    Task<GeneralReportDto> GetGeneralReport();
    Task<List<ProductReportDto>> GetProductReport(ProductReportParameters parameters);
    Task<WaiterReportDto> GetWaiterReport(string name, DateTimeOffset date);
}