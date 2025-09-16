using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Payments.Command.Models
{
    public class PaymentResponseDto
    {
        public string PayPalOrderId { get; set; } = default!;
        public string? ApprovalUrl { get; set; }
        public string Status { get; set; } = default!;
    }
}
