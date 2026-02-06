namespace Services.Contracts;

public interface IServiceManager
{
    IAdditionService AdditionService { get; }
    IBillService BillService { get; }
    ICategoryService CategoryService { get; }
    IOrderService OrderService { get; }
    IOrderItemService OrderItemService { get; }
    IProductService ProductService { get; }
    IQrService QrService { get; }
    IRegionService RegionService { get; }
    ITableService TableService { get; }
    IReportService ReportService { get; }
    IRestorauntService RestorauntService { get; }

    IAuthenticationService AuthenticationService { get; }
}