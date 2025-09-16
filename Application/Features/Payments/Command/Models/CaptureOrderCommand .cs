using Application.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Payments.Command.Models
{
    public class CaptureOrderCommand : IRequest<Response<string>>
    {
        public string PayPalOrderId { get; set; } = default!;
    }
}
