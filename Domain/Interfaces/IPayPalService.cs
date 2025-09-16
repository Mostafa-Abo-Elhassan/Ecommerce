using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPayPalService
    {
        Task<Order> CreateOrderAsync(decimal amount, string currency = "USD", string? returnUrl = null, string? cancelUrl = null);
        Task<Order> CaptureOrderAsync(string payPalOrderId);
    }
}
