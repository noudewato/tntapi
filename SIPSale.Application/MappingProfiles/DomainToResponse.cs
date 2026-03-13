using AutoMapper;
using SIPSale.Application.Dtos;
using SIPSale.Application.Dtos.AddOns;
using SIPSale.Application.Dtos.AuditTrail;
using SIPSale.Application.Dtos.BookingAddOnOptions;
using SIPSale.Application.Dtos.BookingAddOns;
using SIPSale.Application.Dtos.Bookings;
using SIPSale.Application.Dtos.BookingTypes;
using SIPSale.Domain.Entities;
using SIPSale.Application.Dtos.CompanyInfo;
using SIPSale.Application.Dtos.Currency;
using SIPSale.Application.Dtos.GalleryImages;
using SIPSale.Application.Dtos.Users;


namespace SIPSale.Application.Helpers;

public class DomainToResponse : Profile
{
    public DomainToResponse()
    {
        CreateMap<CompanyInfo, CompanyInfoResponse>();
        CreateMap<AddOn, AddOnResponse>();
        CreateMap<AddOnOption, AddOnOptionResponse>();
        CreateMap<AuditTrail, AuditTrailResponse>();
        CreateMap<BookingAddOnOption, BookingAddOnOptionResponse>();
        CreateMap<BookingAddOn, BookingAddOnResponse>();
        CreateMap<BookingType, BookingTypesResponse>();
        CreateMap<Booking, BookingResponse>();
        CreateMap<Currency, CurrencyResponse>();
        CreateMap<GalleryImage, GalleryImagesResponse>();
        CreateMap<User, UserResponse>();
    }
}