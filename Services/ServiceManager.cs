using AutoMapper;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class ServiceManager : IServiceManager
{
    private readonly Lazy<IAdditionService> _additionService;
    private readonly Lazy<IBillService> _billService;
    private readonly Lazy<ICategoryService> _categoryService;
    private readonly Lazy<IOrderService> _orderService;
    private readonly Lazy<IOrderItemService> _orderItemService;
    private readonly Lazy<IProductService> _productService;
    private readonly Lazy<IReportService> _reportService;
    private readonly Lazy<IRestorauntService> _restorauntService;
    private readonly Lazy<IQrService> _qrService;
    private readonly Lazy<IRegionService> _regionService;
    private readonly Lazy<ITableService> _tableService;
    
    private readonly Lazy<IAuthenticationService> _authenticationService;
    

    public ServiceManager(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        IConfiguration configuration,
        UserManager<User> userManager)
    {
        _additionService = new Lazy<IAdditionService>(() => new AdditionManager(repositoryManager, mapper));
        _billService = new Lazy<IBillService>(() => new BillManager(repositoryManager, mapper));
        _categoryService = new Lazy<ICategoryService>(() => new CategoryManager(repositoryManager, mapper));
        _orderService = new Lazy<IOrderService>(() => new OrderManager(repositoryManager, mapper));
        _orderItemService = new Lazy<IOrderItemService>(() => new OrderItemManager(repositoryManager, mapper));
        _productService = new Lazy<IProductService>(() => new ProductManager(repositoryManager, mapper));
        _reportService = new Lazy<IReportService>(() => new ReportManager(repositoryManager, mapper));
        _restorauntService = new Lazy<IRestorauntService>(() => new RestorauntManager(repositoryManager, mapper,userManager));
        _qrService = new Lazy<IQrService>(() => new QrManager(repositoryManager, mapper));
        _regionService = new Lazy<IRegionService>(() => new RegionManager(repositoryManager, mapper));
        _tableService = new Lazy<ITableService>(() => new TableManager(repositoryManager,mapper));

        _authenticationService = new Lazy<IAuthenticationService>(() => 
            new AuthenticationManager(mapper, userManager,configuration));
    }
    
    public IAdditionService AdditionService => _additionService.Value;
    public IBillService BillService => _billService.Value;
    public ITableService TableService => _tableService.Value;
    public IOrderService OrderService => _orderService.Value;
    public IOrderItemService OrderItemService => _orderItemService.Value;
    public IProductService ProductService => _productService.Value;
    public IReportService ReportService => _reportService.Value;
    public IRestorauntService RestorauntService => _restorauntService.Value;
    public IQrService QrService => _qrService.Value;
    public IRegionService RegionService => _regionService.Value;
    public ICategoryService CategoryService => _categoryService.Value;
    
    public IAuthenticationService AuthenticationService => _authenticationService.Value;
}
