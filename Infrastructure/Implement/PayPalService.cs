using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;
using System;
//using PaypalServerSdk.Standard.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Order = PayPalCheckoutSdk.Orders.Order;
using OrderRequest = PayPalCheckoutSdk.Orders.OrderRequest;
using PurchaseUnitRequest = PayPalCheckoutSdk.Orders.PurchaseUnitRequest;
using AmountWithBreakdown = PayPalCheckoutSdk.Orders.AmountWithBreakdown;

namespace Infrastructure.Implement
{
    public class PayPalService : IPayPalService
    {
        private readonly PayPalHttpClient _client;
        private readonly IConfiguration _config;

        public PayPalService(IConfiguration config)
        {
            _config = config;
            var clientId = _config["PayPal:ClientId"];
            var secret = _config["PayPal:ClientSecret"];
            var mode = _config["PayPal:Mode"] ?? "Sandbox";

            // اختيار البيئة حسب الـ Mode
            PayPalEnvironment environment = mode == "Live"
                ? new LiveEnvironment(clientId, secret)
                : new SandboxEnvironment(clientId, secret);

            _client = new PayPalHttpClient(environment);
        }

        // إنشاء Order على PayPal
        public async Task<Order> CreateOrderAsync(decimal amount, string currency = "USD", string? returnUrl = null, string? cancelUrl = null)
        {
            var orderRequest = new OrderRequest
            {
                CheckoutPaymentIntent = "CAPTURE",
                PurchaseUnits = new List<PurchaseUnitRequest>
            {
                new PurchaseUnitRequest
                {
                    AmountWithBreakdown = new AmountWithBreakdown
                    {
                        CurrencyCode = currency,
                        Value = amount.ToString("F2")
                    }
                }
            },
                ApplicationContext = new ApplicationContext
                {
                    ReturnUrl = returnUrl ?? _config["PayPal:ReturnUrl"],
                    CancelUrl = cancelUrl ?? _config["PayPal:CancelUrl"]
                }
            };

            var request = new OrdersCreateRequest();
            request.Prefer("return=representation");
            request.RequestBody(orderRequest);

            var response = await _client.Execute(request);
            return response.Result<Order>();
        }

        // تنفيذ عملية Capture
        public async Task<Order> CaptureOrderAsync(string payPalOrderId)
        {
            var request = new OrdersCaptureRequest(payPalOrderId);
            request.Prefer("return=representation");
            request.RequestBody(new OrderActionRequest());
            var response = await _client.Execute(request);
            return response.Result<Order>();
        }
    }
}
