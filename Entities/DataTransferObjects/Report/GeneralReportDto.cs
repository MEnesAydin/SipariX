using Entities.DataTransferObjects.Product;
using Entities.DataTransferObjects.Waiter;

namespace Entities.DataTransferObjects.Report;

public record GeneralReportDto
{
    public int LastDayTotal { get; init; }
    public int LastWeekTotal { get; init; }
    public int LastMonthTotal { get; init; }
    public List<ProductDtoForReport> ProductsReport { get; init; }
    public List<WaiterDtoForReport> WaitressesReport { get; init; }
}