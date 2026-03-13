namespace SIPSale.Application.Common.Interfaces;

public interface IBookingNotificationService
{
    Task SendNewBookingNotificationAsync(string message);
}