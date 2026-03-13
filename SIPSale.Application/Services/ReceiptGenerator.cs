using System.Reflection.Metadata;
using SIPSale.Application.Dtos.Bookings;
using SIPSale.Domain.Entities;

namespace SIPSale.WebAPI.CustomService;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class ReceiptGenerator
{
    public static byte[] GenerateBookingReceipt(BookingResponse booking)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Text("TNT Beach Resort - Booking Receipt")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(200);
                        columns.RelativeColumn();
                    });

                    table.Cell().Text("Booking ID:");
                    table.Cell().Text(booking.Id.ToString());

                    table.Cell().Text("Name:");
                    table.Cell().Text(booking.UserName);

                    table.Cell().Text("Booking Type:");
                    table.Cell().Text(booking.BookingType);

                    table.Cell().Text("Check-In:");
                    table.Cell().Text(booking.CheckInDate);

                    table.Cell().Text("Check-Out:");
                    table.Cell().Text(booking.CheckOutDate.ToString());

                    table.Cell().Text("Guests:");
                    table.Cell().Text(booking.NumberOfGuests.ToString());

                    table.Cell().Text("Total Price:");
                    table.Cell().Text($"{booking.CurrencyName}{booking.TotalPrice:N2}");
                });

                page.Footer().AlignCenter().Text(txt =>
                {
                    txt.Span("Thank you for booking with TNT Beach Resort!");
                });
            });
        });

        return document.GeneratePdf();
    }
}
