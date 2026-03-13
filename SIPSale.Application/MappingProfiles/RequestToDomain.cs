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
using SIPSale.Application.Dtos.Payments;
using SIPSale.Application.Dtos.Users;
using SIPSale.Domain.Interfaces;


namespace SIPSale.Application.Helpers;

public class RequestToDomain : Profile
{
    public RequestToDomain()
    {
        CreateMap<CompanyInfoRequest, CompanyInfo>();
        CreateMap<CompanyInfoUpdate, CompanyInfo>();
        CreateMap<AddOnDto, AddOn>();
        CreateMap<AddOnOptionDto, AddOnOption>();
        CreateMap<AuditTrailDto, AuditTrail>();
        CreateMap<BookingAddOnOptionDto, BookingAddOnOption>();
        CreateMap<BookingDto, Booking>();
        CreateMap<BookingAddOnDto, BookingAddOn>();
        CreateMap<BookingTypesDto, BookingType>();
        CreateMap<CurrencyDto, Currency>();
        CreateMap<GalleryImagesDto, GalleryImage>();
        CreateMap<PaymentDto, Payment>();
        CreateMap<UserDto, User>();
    }
}

