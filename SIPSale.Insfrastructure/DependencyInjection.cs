using Microsoft.Extensions.DependencyInjection;
using SIPSale.Application.Common.Interfaces;
using SIPSale.Insfrastructure.Services;

namespace SIPSale.Insfrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSignalR(); // Add SignalR
        services.AddScoped<IBookingNotificationService, BookingNotificationService>();
        
        return services;
    }
}