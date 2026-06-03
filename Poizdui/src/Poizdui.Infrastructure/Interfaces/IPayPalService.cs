namespace Poizdui.Infrastructure.Interfaces;

public interface IPayPalService
{
    Task<string> CreateOrderAsync(decimal amount, string currency = "USD");
    Task CaptureOrderAsync(string orderId);
}