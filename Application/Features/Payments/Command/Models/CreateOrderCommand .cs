using Application.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Payments.Command.Models
{
  

    public class CreateOrderCommand : IRequest<Response<PaymentResponseDto>>
    {
        public int ProductId { get; set; }   // الكورس اللي هيشتريه
        public string UserId { get; set; } = default!;  // المستخدم
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
    }

}
