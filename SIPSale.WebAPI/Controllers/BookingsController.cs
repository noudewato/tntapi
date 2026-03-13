using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Common.Interfaces;
using SIPSale.Application.Dtos.BookingAddOnOptions;
using SIPSale.Application.Dtos.BookingAddOns;
using SIPSale.Application.Dtos.Bookings;
using SIPSale.Application.Dtos.Payments;
using SIPSale.Domain.Interfaces;
using System;
using SIPSale.Insfrastructure.Repositories;
using SIPSale.WebAPI.CustomService; // Added this directive
using System.Text.Json;
namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : BaseController
{
    private readonly IEmailService _emailService;
    private readonly IBookingNotificationService _bookingNotificationService;
    public BookingsController(IMapper mapper, IUnitOfWork unitOfWork, IBookingNotificationService bookingNotificationService, IEmailService emailService)
        : base(mapper, unitOfWork)
    {
        _bookingNotificationService = bookingNotificationService;
        _emailService = emailService;
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllBookings()
    {
        try
        {
            var bookings = await _unitOfWork.Bookings.GetAll();
            if (bookings == null || !bookings.Any())
                return NotFound("No bookings found");
            var bookingsWithUsernames = bookings.OrderByDescending(booking => booking.CreatedAt).Select(booking => new BookingResponse()
            {
                Id = booking.Id,
                UserId = booking.UserId,
                UserName = _unitOfWork.Users.GetById(booking.UserId).Result.FullName,
                Email = _unitOfWork.Users.GetById(booking.UserId).Result.Email,
                PhoneNumber = _unitOfWork.Users.GetById(booking.UserId).Result.PhoneNumber,
                BookingType = booking.BookingType,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                CurrencyId = booking.CurrencyId.HasValue ? _unitOfWork.Currencies.GetById(booking.CurrencyId.Value).Result.Id : null,
                CurrencyName = booking.CurrencyId.HasValue ? _unitOfWork.Currencies.GetById(booking.CurrencyId.Value).Result.Symbol : null,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt,
                EventTitle = booking.EventTitle,
                EventDescription = booking.EventDescription,
                PreferredEventDate = booking.PreferredEventDate,
                SpecialRequests = booking.SpecialRequests,
                RequiresFollowUp = booking.RequiresFollowUp,
                UpdatedBy = booking.UpdatedBy ?? 0,
                AmountPaid = booking.AmountPaid ?? 0,
                Reference = booking.Reference,
                VistorName = booking.VistorName,
                VistorPhone = booking.VistorPhone,
                BookingNumber = booking.BookingNumber,
                UpdatedByName = booking.UpdatedBy.HasValue
                    ? _unitOfWork.Users.GetById(booking.UpdatedBy.Value).Result.FullName
                    : null,
                BookingAddOns = booking.BookingAddOns.Select(addOn => new BookingAddOnResponse
                {
                    Id = addOn.Id,
                    BookingId = addOn.BookingId,
                    AddOnId = addOn.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.Name,
                    TotalPrice = addOn.UnitPrice * addOn.Quantity,
                    Quantity = addOn.Quantity,
                    UnitPrice = addOn.UnitPrice,
                    AddOnOptionId = addOn.AddOnOptionId,
                    CurrencyId = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(addOn.CurrencyId.Value).Result.Symbol ?? null,
                }).ToList(),
                BookingAddOnOptions = booking.BookingAddOnOptions.Select(option => new BookingAddOnOptionResponse()
                {
                    Id = option.Id,
                    AddOnId = option.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(option.AddOnId.Value).Result.Name,
                    AddOnOptionId = option.AddOnOptionId,
                    AddOnOptionName = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.Name,
                    Quantity = option.Quantity,
                    UnitPrice = option.UnitPrice,
                    AddOnOptionImageUrl = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.ImageUrl,
                    BookingId = option.BookingId,
                    CurrencyId = _unitOfWork.AddOnOptions.GetById(option.AddOnId.Value).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(option.CurrencyId.Value).Result.Symbol ?? null,

                }).ToList(),
                Payments = booking.Payments.Select(payment => new PaymentResponse
                {
                    Id = payment.Id,
                    PaymentDate = payment.PaymentDate,
                    PaymentMethod = payment.PaymentMethod,
                    BookingId = payment.BookingId,
                    AmountPaid = payment.AmountPaid,
                }).ToList()
            });

            return Ok(bookingsWithUsernames);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById(int id)
{
    try
    {
        var booking = await _unitOfWork.Bookings.GetById(id);
        if (booking == null)
            return NotFound("Booking not found");

        // Fetch related entities
        var user = await _unitOfWork.Users.GetById(booking.UserId);
        var currency = booking.CurrencyId.HasValue
            ? await _unitOfWork.Currencies.GetById(booking.CurrencyId.Value)
            : null;

        var bookingResponse = new BookingResponse()
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = user?.FullName,
            Email = user?.Email,
            PhoneNumber = user?.PhoneNumber,
            BookingType = booking.BookingType,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            CurrencyId = currency?.Id,
            CurrencyName = currency?.Symbol,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            EventTitle = booking.EventTitle,
            EventDescription = booking.EventDescription,
            PreferredEventDate = booking.PreferredEventDate,
            SpecialRequests = booking.SpecialRequests,
            RequiresFollowUp = booking.RequiresFollowUp,
            UpdatedBy = booking.UpdatedBy ?? 0,
            AmountPaid = booking.AmountPaid ?? 0,
            Reference = booking.Reference,
            VistorName = booking.VistorName,
            VistorPhone = booking.VistorPhone,
            BookingNumber = booking.BookingNumber,
            UpdatedByName = booking.UpdatedBy.HasValue
                ? (await _unitOfWork.Users.GetById(booking.UpdatedBy.Value))?.FullName
                : null,
            BookingAddOns = booking.BookingAddOns.Select(addOn => new BookingAddOnResponse
            {
                Id = addOn.Id,
                BookingId = addOn.BookingId,
                AddOnId = addOn.AddOnId,
                AddOnName = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.Name,
                TotalPrice = addOn.UnitPrice * addOn.Quantity,
                Quantity = addOn.Quantity,
                UnitPrice = addOn.UnitPrice,
                AddOnOptionId = addOn.AddOnOptionId,
                CurrencyId = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.CurrencyId ?? null,
                CurrencyName = _unitOfWork.Currencies.GetById(addOn.CurrencyId.Value).Result.Symbol ?? null,

            }).ToList(),
            BookingAddOnOptions = booking.BookingAddOnOptions.Select(option => new BookingAddOnOptionResponse()
            {
                Id = option.Id,
                AddOnId = option.AddOnId,
                AddOnName = _unitOfWork.AddOns.GetById(option.AddOnId.Value).Result.Name,
                AddOnOptionId = option.AddOnOptionId,
                AddOnOptionName = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.Name,
                Quantity = option.Quantity,
                UnitPrice = option.UnitPrice,
                AddOnOptionImageUrl = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.ImageUrl,
                BookingId = option.BookingId,
                CurrencyId = _unitOfWork.AddOnOptions.GetById(option.AddOnId.Value).Result.CurrencyId ?? null,
                CurrencyName = _unitOfWork.Currencies.GetById(option.CurrencyId.Value).Result.Symbol ?? null,

            }).ToList(),
            Payments = booking.Payments.Select(payment => new PaymentResponse
            {
                Id = payment.Id,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                BookingId = payment.BookingId,
                AmountPaid = payment.AmountPaid,
            }).ToList()
        };

        return Ok(bookingResponse);
    }
    catch (Exception e)
    {
        return StatusCode(500, $"Internal server error: {e.Message}");
    }
}
    
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetBookingsByUserId(int userId)
    {
        try
        {
            var bookings = await _unitOfWork.Bookings.GetAll();
            var userBookings = bookings.Where(b => b.UserId == userId).ToList();

            if (!userBookings.Any())
                return NotFound("No bookings found for this user");

            return Ok(userBookings);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpGet("user/email/{email}")]
    public async Task<IActionResult> GetBookingsByEmail(string email)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByEmail(email);
            if (user == null)
                return NotFound("User not found");

            var bookings = await _unitOfWork.Bookings.GetAll();
            var userBookings = bookings.Where(b => b.UserId == user.Id).ToList();

            if (!userBookings.Any())
                return NotFound("No bookings found for this user");

            return Ok(userBookings);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateBooking([FromBody] BookingDto bookingRequest)
{
    if (!ModelState.IsValid)
        return BadRequest("Invalid data provided");

    try
    {
        var createdBooking = _mapper.Map<Domain.Entities.Booking>(bookingRequest);
        await _unitOfWork.Bookings.Add(createdBooking);
        await _unitOfWork.CompleteAsync();
        var booking = await _unitOfWork.Bookings.GetById(createdBooking.Id);

        // 🔔 Notification
        var notificationMessage = $"New booking created: {booking.BookingType} from {booking.VistorName}";
        await _bookingNotificationService.SendNewBookingNotificationAsync(notificationMessage);

        return CreatedAtAction(nameof(GetBookingById), new { id = createdBooking.Id }, booking);
    }
    catch (Exception e)
    {
        return StatusCode(500, $"Internal server error: {e.Message}");
    }
}
    
    [HttpPost("{id}/send-receipt")]
    public async Task<IActionResult> SendBookingReceipt(int id)
        {
            try
            {
                var booking = await _unitOfWork.Bookings.GetById(id);
                if (booking == null)
                    return NotFound("Booking not found");
                
                var currency = booking.CurrencyId.HasValue
                    ? await _unitOfWork.Currencies.GetById(booking.CurrencyId.Value)
                    : null;
                
                var addOns = (await _unitOfWork.BookingAddOns.GetAll())
                    .Where(a => a.BookingId == booking.Id)
                    .ToList();

                var bookingAddOnsResponse = addOns.Select(addOn => new BookingAddOnResponse
                {
                    Id = addOn.Id,
                    BookingId = addOn.BookingId,
                    AddOnId = addOn.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.Name,
                    Quantity = addOn.Quantity,
                    UnitPrice = addOn.UnitPrice,
                    TotalPrice = addOn.UnitPrice * addOn.Quantity,
                    AddOnOptionId = addOn.AddOnOptionId,
                    CurrencyId = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(addOn.CurrencyId.Value).Result.Symbol ?? null,
                }).ToList();
                
                var addOnOptions = (await _unitOfWork.BookingAddOnOptions.GetAll())
                    .Where(a => a.BookingId == booking.Id)
                    .ToList();

                var bookingAddOnOptions = addOnOptions.Select(option => new BookingAddOnOptionResponse()
                {
                    Id = option.Id,
                    AddOnId = option.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(option.AddOnId.Value).Result.Name,
                    AddOnOptionId = option.AddOnOptionId,
                    AddOnOptionName = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.Name,
                    Quantity = option.Quantity,
                    UnitPrice = option.UnitPrice,
                    AddOnOptionImageUrl = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.ImageUrl,
                    BookingId = option.BookingId,
                    CurrencyId = _unitOfWork.AddOnOptions.GetById(option.AddOnId.Value).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(option.CurrencyId.Value).Result.Symbol ?? null,

                }).ToList();

                var bookingResponse = new BookingResponse()
                {
                    Id = booking.Id,
                    UserId = booking.UserId,
                    UserName = booking?.User.FullName,
                    Email = booking?.User?.Email,
                    PhoneNumber = booking?.User?.PhoneNumber,
                    BookingType = booking.BookingType,
                    CheckInDate = booking.CheckInDate,
                    CheckOutDate = booking.CheckOutDate,
                    CurrencyId = booking?.Id,
                    CurrencyName = currency?.Symbol,
                    NumberOfGuests = booking.NumberOfGuests,
                    Status = booking.Status,
                    TotalPrice = booking.TotalPrice,
                    CreatedAt = booking.CreatedAt,
                    EventTitle = booking.EventTitle,
                    EventDescription = booking.EventDescription,
                    PreferredEventDate = booking.PreferredEventDate,
                    SpecialRequests = booking.SpecialRequests,
                    RequiresFollowUp = booking.RequiresFollowUp,
                    UpdatedBy = booking.UpdatedBy ?? 0,
                    AmountPaid = booking.AmountPaid ?? 0,
                    Reference = booking.Reference,
                    VistorName = booking.VistorName,
                    VistorPhone = booking.VistorPhone,
                    BookingNumber = booking.BookingNumber,
                    UpdatedByName = booking.UpdatedBy.HasValue
                        ? (await _unitOfWork.Users.GetById(booking.UpdatedBy.Value))?.FullName
                        : null,
                    BookingAddOns = bookingAddOnsResponse,
                    BookingAddOnOptions = bookingAddOnOptions,
                    Payments = booking.Payments.Select(payment => new PaymentResponse
                    {
                        Id = payment.Id,
                        PaymentDate = payment.PaymentDate,
                        PaymentMethod = payment.PaymentMethod,
                        BookingId = payment.BookingId,
                        AmountPaid = payment.AmountPaid,
                    }).ToList()
                };

                var htmlBody = ReceiptEmailTemplate.GenerateBookingReceipt(bookingResponse);
                
                await _emailService.SendEmailAsync(
                    bookingResponse.Email,
                    "Your TNT Beach Resort Booking Receipt",
                    htmlBody,
                    isHtml: true
                );
                
                // Send email to the admin
                await _emailService.SendEmailAsync(
                    "tntbeachhouse@gmail.com",
                    $"New Booking Receipt - {booking.BookingNumber}",
                    htmlBody,
                    isHtml: true
                );

                return Ok(new { message = "Receipt sent successfully" });
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Internal server error: {e.Message}");
            }
        }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] BookingDto updateBookingRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");

        try
        {
            var existingBooking = await _unitOfWork.Bookings.GetById(id);
            if (existingBooking == null)
                return NotFound("Booking not found");

            _mapper.Map(updateBookingRequest, existingBooking);

            await _unitOfWork.Bookings.Update(existingBooking);
            await _unitOfWork.CompleteAsync();

            return Ok(existingBooking);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] BookingStatusUpdateDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Status))
            return BadRequest("Invalid status provided");

        try
        {
            var existingBooking = await _unitOfWork.Bookings.GetById(id);
            if (existingBooking == null)
                return NotFound("Booking not found");

            existingBooking.Status = request.Status;
            existingBooking.AmountPaid = request.AmountPaid;

            await _unitOfWork.Bookings.Update(existingBooking);
            await _unitOfWork.CompleteAsync();
            
            
            // Send email notification
            var booking = await _unitOfWork.Bookings.GetById(id);
                if (booking == null)
                    return NotFound("Booking not found");
                
                var currency = booking.CurrencyId.HasValue
                    ? await _unitOfWork.Currencies.GetById(booking.CurrencyId.Value)
                    : null;
                
                var addOns = (await _unitOfWork.BookingAddOns.GetAll())
                    .Where(a => a.BookingId == booking.Id)
                    .ToList();

                var bookingAddOnsResponse = addOns.Select(addOn => new BookingAddOnResponse
                {
                    Id = addOn.Id,
                    BookingId = addOn.BookingId,
                    AddOnId = addOn.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.Name,
                    Quantity = addOn.Quantity,
                    UnitPrice = addOn.UnitPrice,
                    TotalPrice = addOn.UnitPrice * addOn.Quantity,
                    AddOnOptionId = addOn.AddOnOptionId,
                    CurrencyId = _unitOfWork.AddOns.GetById(addOn.AddOnId).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(addOn.CurrencyId.Value).Result.Symbol ?? null,
                }).ToList();
                
                var addOnOptions = (await _unitOfWork.BookingAddOnOptions.GetAll())
                    .Where(a => a.BookingId == booking.Id)
                    .ToList();

                var bookingAddOnOptions = addOnOptions.Select(option => new BookingAddOnOptionResponse()
                {
                    Id = option.Id,
                    AddOnId = option.AddOnId,
                    AddOnName = _unitOfWork.AddOns.GetById(option.AddOnId.Value).Result.Name,
                    AddOnOptionId = option.AddOnOptionId,
                    AddOnOptionName = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.Name,
                    Quantity = option.Quantity,
                    UnitPrice = option.UnitPrice,
                    AddOnOptionImageUrl = _unitOfWork.AddOnOptions.GetById(option.AddOnOptionId).Result.ImageUrl,
                    BookingId = option.BookingId,
                    CurrencyId = _unitOfWork.AddOnOptions.GetById(option.AddOnId.Value).Result.CurrencyId ?? null,
                    CurrencyName = _unitOfWork.Currencies.GetById(option.CurrencyId.Value).Result.Symbol ?? null,

                }).ToList();

                var bookingResponse = new BookingResponse()
                {
                    Id = booking.Id,
                    UserId = booking.UserId,
                    UserName = booking?.User.FullName,
                    Email = booking?.User?.Email,
                    PhoneNumber = booking?.User?.PhoneNumber,
                    BookingType = booking.BookingType,
                    CheckInDate = booking.CheckInDate,
                    CheckOutDate = booking.CheckOutDate,
                    CurrencyId = booking?.Id,
                    CurrencyName = currency?.Symbol,
                    NumberOfGuests = booking.NumberOfGuests,
                    Status = booking.Status,
                    TotalPrice = booking.TotalPrice,
                    CreatedAt = booking.CreatedAt,
                    EventTitle = booking.EventTitle,
                    EventDescription = booking.EventDescription,
                    PreferredEventDate = booking.PreferredEventDate,
                    SpecialRequests = booking.SpecialRequests,
                    RequiresFollowUp = booking.RequiresFollowUp,
                    UpdatedBy = booking.UpdatedBy ?? 0,
                    VistorName = booking.VistorName,
                    VistorPhone = booking.VistorPhone,
                    AmountPaid = booking.AmountPaid ?? 0,
                    Reference = booking.Reference,
                    BookingNumber = booking.BookingNumber,
                    UpdatedByName = booking.UpdatedBy.HasValue
                        ? (await _unitOfWork.Users.GetById(booking.UpdatedBy.Value))?.FullName
                        : null,
                    BookingAddOns = bookingAddOnsResponse,
                    BookingAddOnOptions = bookingAddOnOptions,
                    Payments = booking.Payments.Select(payment => new PaymentResponse
                    {
                        Id = payment.Id,
                        PaymentDate = payment.PaymentDate,
                        PaymentMethod = payment.PaymentMethod,
                        BookingId = payment.BookingId,
                        AmountPaid = payment.AmountPaid,
                    }).ToList()
                };
            var htmlBody = ReceiptEmailTemplate.GenerateBookingConfirmation(bookingResponse);
                
            await _emailService.SendEmailAsync(
                bookingResponse.Email,
                "Your TNT Beach Resort Booking Confirmation Receipt",
                htmlBody,
                isHtml: true
            );
            
            return Ok(new { Message = "Booking status updated successfully", Status = existingBooking.Status });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        try
        {
            var existingBooking = await _unitOfWork.Bookings.GetById(id);
            if (existingBooking == null)
                return NotFound("Booking not found");

            await _unitOfWork.Bookings.Delete(existingBooking);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }

    [HttpGet("availability")]
    public async Task<IActionResult> CheckBookingAvailability(
    [FromQuery] string bookingType,
    [FromQuery] DateTime checkInDate,
    [FromQuery] DateTime checkOutDate)
    {
    try
    {
        var bookings = await _unitOfWork.Bookings.GetAll();

        if (bookings == null || !bookings.Any())
            return Ok(new { Status = "Available" });

        var checkInDay = checkInDate.Date;
        var checkOutDay = checkOutDate.Date;

        // Get all bookings that overlap with requested period
        var overlappingBookings = bookings
            .Where(b => b.CheckInDate.HasValue && b.CheckOutDate.HasValue)
            .Where(b =>
                b.CheckInDate.Value.Date <= checkOutDay &&
                b.CheckOutDate.Value.Date >= checkInDay
            )
            .ToList();

        if (!overlappingBookings.Any())
            return Ok(new { Status = "Available" });

        // Handle dynamically based on type
        switch (bookingType)
        {
            case "Day Visit":
                // Any booking on that day means occupied
                bool isDayVisitOccupied = overlappingBookings.Any(b =>
                    b.CheckOutDate.Value.Date == checkOutDay
                );

                return Ok(new
                {
                    Status = isDayVisitOccupied ? "Occupied" : "Available"
                });

            case "Overnight Stay":
                bool isOvernightOccupied = overlappingBookings.Any(b =>
                {
                    if (b.CheckOutDate.Value.Date == checkInDay)
                        return b.CheckOutDate.Value.TimeOfDay > new TimeSpan(12, 0, 0);

                    return true;
                });

                if (isOvernightOccupied)
                {
                    var nextAvailableDate = overlappingBookings
                        .Max(b => b.CheckOutDate.Value)
                        .Date
                        .AddHours(12);

                    return Ok(new
                    {
                        Status = "Occupied",
                        AvailableAt = nextAvailableDate.ToString("yyyy-MM-dd HH:mm")
                    });
                }

                return Ok(new { Status = "Available" });

            default:
                // Generic handling for new booking types
                bool isGenericOccupied = overlappingBookings.Any();
                return Ok(new
                {
                    Status = isGenericOccupied ? "Occupied" : "Available"
                });
        }
    }
    catch (Exception e)
    {
        return StatusCode(500, $"Internal server error: {e.Message}");
    }
    }

}