namespace Repositories.Contracts;

public interface IRepositoryManager
{
    IAdditionRepository Addition { get; }
    IBillRepository Bill { get; }
    IBillOrderRepository BillOrder { get; }
    IBillOrderItemRepository BillOrderItem { get; }
    ICategoryRepository Category { get; }
    IOrderItemRepository OrderItem { get; }
    IOrderRepository Order { get; }
    IProductRepository Product { get; }
    IQrRepository Qr { get; }
    IRegionRepository Region { get; }
    ITableRepository Table { get; }
    Task Save();
}