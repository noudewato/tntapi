namespace SIPSale.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICompanyInfoRepository CompanyInfos { get; }
    
    IAddOnRepository AddOns { get; }
    IAddOnOptionRepository AddOnOptions { get; }
    
    IAuditTrailRepository AuditTrails { get; }
    IBookingRepository Bookings { get; }
    IBookingAddOnRepository BookingAddOns { get; }
    IBookingAddOnOptionRepository BookingAddOnOptions { get; }
    IBookingTypeRepository BookingTypes { get; }
    
    ICurrencyRepository Currencies { get; }
    
    IGalleryImageRepository GalleryImages { get; }
    
    IPaymentRepository Payments { get; }
    
    IUserRepository Users { get; }

    Task<bool> CompleteAsync();

}