using AutoMapper;
using Entities.DataTransferObjects.Product;
using Entities.DataTransferObjects.Report;
using Entities.DataTransferObjects.Waiter;
using Entities.Exceptions;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class ReportManager : IReportService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public ReportManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<GeneralReportDto> GetGeneralReport() 
    {
        // Tüm siparişleri çek
        var billOrders = await _manager.BillOrder.GetAllBillOrders(new BillOrderParameteres()
        {
            Includes = "BillOrderItems"
        }, false);

        // Debug için kontrol
        if (billOrders == null || !billOrders.Any())
        {
            // Log ekleyebilirsiniz
            return new GeneralReportDto();
        }

        // Tarih hesaplamaları
        var today = DateTimeOffset.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        if (today.DayOfWeek == DayOfWeek.Sunday)
            startOfWeek = startOfWeek.AddDays(-7);
        
        var startOfMonth = new DateTimeOffset(today.Year, today.Month, 1, 0, 0, 0, TimeSpan.Zero);

        // Hesaplamalar için değişkenler
        int lastDayTotal = 0;
        int lastWeekTotal = 0;
        int lastMonthTotal = 0;

        var productSalesDictionary = new Dictionary<string, int>();
        var waiterSalesDictionary = new Dictionary<string, decimal>();

        // Tüm siparişler üzerinde işlem yap (filtresiz)
        foreach (var order in billOrders)
        {
            // Günlük, haftalık, aylık toplam hesaplamaları
            if (order.CreatedDate.Date == today)
                lastDayTotal += (int)order.Total;

            if (order.CreatedDate >= startOfWeek)
                lastWeekTotal += (int)order.Total;

            if (order.CreatedDate >= startOfMonth)
                lastMonthTotal += (int)order.Total;

            // Ürün satışları
            if (order.BillOrderItems != null)
            {
                foreach (var orderItem in order.BillOrderItems.Where(i => !string.IsNullOrEmpty(i.ProductName)))
                {
                    if (!productSalesDictionary.ContainsKey(orderItem.ProductName))
                        productSalesDictionary[orderItem.ProductName] = 0;

                    productSalesDictionary[orderItem.ProductName] += orderItem.Quantity;
                }
            }

            // Garson satışları
            if (!string.IsNullOrEmpty(order.UserName))
            {
                if (!waiterSalesDictionary.ContainsKey(order.UserName))
                    waiterSalesDictionary[order.UserName] = 0;

                waiterSalesDictionary[order.UserName] += order.Total;
            }
        }

        // Raporlama DTO'ları oluştur
        var productsReport = productSalesDictionary
            .Select(p => new ProductDtoForReport
            {
                Name = p.Key,
                Quantity = p.Value.ToString()
            })
            .OrderByDescending(p => int.Parse(p.Quantity))
            .ToList();

        var waitersReport = waiterSalesDictionary
            .Select(w => new WaiterDtoForReport
            {
                Name = w.Key,
                TotalSales = (int)w.Value
            })
            .OrderByDescending(w => w.TotalSales)
            .ToList();
        // Genel raporu döndür
        return new GeneralReportDto
        {
            LastDayTotal = lastDayTotal,
            LastWeekTotal = lastWeekTotal,
            LastMonthTotal = lastMonthTotal,
            ProductsReport = productsReport,
            WaitressesReport = waitersReport
        };
    }
    public async Task<List<ProductReportDto>> GetProductReport(ProductReportParameters parameters)
    {
        var billOrderParameters = new BillOrderItemsParameters
        {
            StartDate = parameters.StartDate,
            EndDate = parameters.EndDate,
        };
        var billOrderItems = await _manager.BillOrderItem.GetAllBillOrderItems(billOrderParameters,false);
        List<ProductReportDto> productReports = new List<ProductReportDto>();
        foreach (var orderItem in billOrderItems)
        {
            var existingProduct = productReports
                .FirstOrDefault(oi => oi.ProductName == orderItem.ProductName);
            if (existingProduct != null)
            {
                existingProduct.SalesQuantity += orderItem.Quantity;
                existingProduct.SalesRevenue += orderItem.Quantity * orderItem.ProductPrice;
            }
            else
            {
                var productReport = new ProductReportDto()
                {
                    ProductName = orderItem.ProductName,
                    SalesQuantity = orderItem.Quantity,
                    SalesRevenue = orderItem.ProductPrice*orderItem.Quantity
                };
                productReports.Add(productReport);
            }

        }
        return productReports;
    }

    public DateTimeOffset DateTimeOffset { get; set; }


    public async Task<WaiterReportDto> GetWaiterReport(string name, DateTimeOffset date)
    {
        var orders = await _manager.BillOrder.GetBillOrdersByWaiterName(name, date, false);
        if (orders is null)
            throw new NotFoundException("Garsona ait sipariş geçmişi bulunamadı");
        if (!orders.Any())
            return new WaiterReportDto() { Name = name, TotalSales = 0, ProductReports = new List<ProductReportDto>() };

        decimal totalSales = 0;
        List<ProductReportDto> productReports = new List<ProductReportDto>();
        foreach (var order in orders)
        {
            foreach (var orderItem in order.BillOrderItems)
            {
                var existingProduct = productReports.FirstOrDefault(oi => oi.ProductName == orderItem.ProductName);
                if (existingProduct != null)
                {
                    existingProduct.SalesQuantity += orderItem.Quantity;
                    existingProduct.SalesRevenue += orderItem.Quantity * orderItem.ProductPrice;
                }
                else
                {
                    var productReport = new ProductReportDto()
                    {
                        ProductName = orderItem.ProductName,
                        SalesQuantity = orderItem.Quantity,
                        SalesRevenue = orderItem.ProductPrice*orderItem.Quantity
                    };
                    productReports.Add(productReport);
                }
                totalSales += orderItem.Quantity * orderItem.ProductPrice;
            }
        }
        productReports = productReports.OrderByDescending(oi => oi.SalesRevenue).ToList();
        return new WaiterReportDto()
        {
            Name = name,
            TotalSales = totalSales,
            ProductReports = productReports
        };
    }

    
    
    /*
    public async Task<GeneralReport?> GenerateGeneralReport()
    {
        var ActiveTableCount = _manager.Table.GetTableCount("Active");
        
    }
    */
}