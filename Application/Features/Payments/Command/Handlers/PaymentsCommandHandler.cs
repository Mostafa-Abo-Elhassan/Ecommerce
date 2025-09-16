using Application.Bases;
using Application.Features.Payments.Command.Models;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

public class PaymentsCommandHandler : ResponseHandler,
    IRequestHandler<CreateOrderCommand, Response<PaymentResponseDto>>,
    IRequestHandler<CaptureOrderCommand, Response<string>>
{
    private readonly IPayPalService _paypal;
    private readonly ApplicationDbContext _db;

    public PaymentsCommandHandler(IPayPalService paypal, ApplicationDbContext db)
    {
        _paypal = paypal;
        _db = db;
    }

    // ✅ Create Order for LMS Course
    public async Task<Response<PaymentResponseDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. تأكد إن الكورس موجود
        var course = await _db.Products.FirstOrDefaultAsync(c => c.Id == request.ProductId, cancellationToken);
        if (course == null)
            return  NotFound<PaymentResponseDto>( "Course not found");

        // 2. اعمل Order على PayPal
        var paypalOrder = await _paypal.CreateOrderAsync(request.Amount, request.Currency);

        var approvalUrl = paypalOrder.Links?.FirstOrDefault(l => l.Rel == "approve")?.Href;

        // 3. خزن الطلب في جدول CourseOrder
        var order = new Order
        {
            UserId = request.UserId,
            ProductId = request.ProductId,
            PayPalOrderId = paypalOrder.Id,
            Amount = request.Amount,
            Currency = request.Currency,
            Status = paypalOrder.Status,
            RawResponse = JsonSerializer.Serialize(paypalOrder)
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        var dto = new PaymentResponseDto
        {
            PayPalOrderId = paypalOrder.Id,
            ApprovalUrl = approvalUrl,
            Status = paypalOrder.Status
        };

        return new Response<PaymentResponseDto>(dto);
    }

    // ✅ Capture Order
    public async Task<Response<string>> Handle(CaptureOrderCommand request, CancellationToken cancellationToken)
    {
        var local = await _db.Orders
            .FirstOrDefaultAsync(o => o.PayPalOrderId == request.PayPalOrderId, cancellationToken);

        if (local == null)
            return  NotFound<string>( "Order not found");


        if (local.Status == "COMPLETED")
            return  Created<string>("Already completed");

        var captureResult = await _paypal.CaptureOrderAsync(request.PayPalOrderId);

        if (captureResult.Status == "COMPLETED")
        {
            var captureId = captureResult.PurchaseUnits?.FirstOrDefault()
                ?.Payments?.Captures?.FirstOrDefault()?.Id;

            local.Status = "COMPLETED";
            local.PaidAt = DateTime.UtcNow;
            local.CaptureId = captureId;
            local.RawResponse += "\nCAPTURE:" + JsonSerializer.Serialize(captureResult);

            await _db.SaveChangesAsync(cancellationToken);
            return  Created<string>( "Payment completed");
        }

        local.Status = captureResult.Status;
        local.RawResponse += "\nCAPTURE_FAILED:" + JsonSerializer.Serialize(captureResult);
        await _db.SaveChangesAsync(cancellationToken);

        return  BadRequest<string>( "Payment not completed");
    }
}
