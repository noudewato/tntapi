using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SIPSale.Domain.Entities;
using SIPSale.Domain.Interfaces;
using SIPSale.Insfrastructure.DBContext;

namespace SIPSale.Insfrastructure.Repositories;

public class UnitOfWork : IUnitOfWork

{
    private readonly SIPSaleDbContext _context;
    private readonly IConfiguration _config;

    public UnitOfWork(SIPSaleDbContext context, ILoggerFactory loggerFactory, IConfiguration config)
    {
        _context = context;
        _config = config;
        var logger = loggerFactory.CreateLogger("logs");
        
        CompanyInfos = new CompanyInfoRepository(logger, context);
        AddOns = new AddOnRepository(logger, context);
        AddOnOptions = new AddOnOptionRepository(logger, context);
        AuditTrails = new AuditTrailRepository(logger, context);
        BookingAddOns = new BookingAddOnRepository(logger, context);
        BookingAddOnOptions = new BookingAddOnOptionRepository(logger, context);
        Bookings = new BookingRepository(logger, context);
        BookingTypes = new BookingTypeRepository(logger, context);
        Currencies = new CurrencyRepository(logger, context);
        GalleryImages = new GalleryImageRepository(logger, context);
        Payments = new PaymentRepository(logger, context);
        Users = new UserRepository(logger, context, config);
        
    }
    
    public ICompanyInfoRepository CompanyInfos { get; }
    public IAddOnRepository AddOns { get; }
    public IAddOnOptionRepository AddOnOptions { get; }
    
    public IAuditTrailRepository AuditTrails { get; }
    public IBookingAddOnRepository BookingAddOns { get; }
    public IBookingAddOnOptionRepository BookingAddOnOptions { get; }
    public IBookingRepository Bookings { get; }
    public IBookingTypeRepository BookingTypes { get; }
    
    public ICurrencyRepository Currencies { get; }
    public IGalleryImageRepository GalleryImages { get; }
    public IPaymentRepository Payments { get; }
    public IUserRepository Users { get; }
    
    public async Task<bool> CompleteAsync()
    {
        var result = await _context.SaveChangesAsync();

        return result > 0;

    }

    public void Dispose()
    {
        _context.Dispose();
    }
}