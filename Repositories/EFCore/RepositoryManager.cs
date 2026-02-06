using Repositories.Contracts;

namespace Repositories.EFCore;

public class RepositoryManager : IRepositoryManager
{
    private readonly RepositoryContext _context;

    private readonly Lazy<IAdditionRepository> _additionRepository;
    private readonly Lazy<IBillOrderItemRepository> _billOrderItemRepository;
    private readonly Lazy<IBillOrderRepository> _billOrderRepository;
    private readonly Lazy<IBillRepository> _billRepository;
    private readonly Lazy<ICategoryRepository> _categoryRepository;
    private readonly Lazy<IOrderItemRepository> _orderItemRepository;
    private readonly Lazy<IOrderRepository> _orderRepository;
    private readonly Lazy<IProductRepository> _productRepository;
    private readonly Lazy<IQrRepository> _qrRepository;
    private readonly Lazy<IRegionRepository> _regionRepository;
    private readonly Lazy<ITableRepository> _tableRepository;

    public RepositoryManager(RepositoryContext context)
    {
        _context = context;
        _additionRepository = new Lazy<IAdditionRepository>(() => new AdditionRepository(_context));
        _billOrderItemRepository = new Lazy<IBillOrderItemRepository>(() => new BillOrderItemRepository(_context));
        _billOrderRepository = new Lazy<IBillOrderRepository>(() => new BillOrderRepository(_context));
        _billRepository = new Lazy<IBillRepository>(() => new BillRepository(_context));
        _categoryRepository = new Lazy<ICategoryRepository>(() => new CategoryRepository(_context));
        _orderItemRepository = new Lazy<IOrderItemRepository>(() => new OrderItemRepository(_context));
        _orderRepository = new Lazy<IOrderRepository>(() => new OrderRepository(_context));
        _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(context));
        _qrRepository = new Lazy<IQrRepository>(() => new QrRepository(_context));
        _regionRepository = new Lazy<IRegionRepository>(() => new RegionRepository(_context));
        _tableRepository = new Lazy<ITableRepository>(() => new TableRepository(_context));
    }

    public IAdditionRepository Addition => _additionRepository.Value;
    public IBillOrderItemRepository BillOrderItem => _billOrderItemRepository.Value;
    public IBillOrderRepository BillOrder => _billOrderRepository.Value;
    public IBillRepository Bill => _billRepository.Value;
    public ICategoryRepository Category => _categoryRepository.Value;
    public IOrderItemRepository OrderItem => _orderItemRepository.Value;
    public IOrderRepository Order => _orderRepository.Value;
    public IProductRepository Product => _productRepository.Value;
    public IQrRepository Qr => _qrRepository.Value;
    public IRegionRepository Region => _regionRepository.Value;
    public ITableRepository Table => _tableRepository.Value;
    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
    
}