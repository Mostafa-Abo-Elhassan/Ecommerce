using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Order : BaseEntity<int>
    {

        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        // بيانات الدفع من PayPal
        public string PayPalOrderId { get; set; } = default!; // External PayPal Order Id
        public string? CaptureId { get; set; } // Transaction Id بعد الدفع

        // المبلغ
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";

        // حالة الدفع
        public string Status { get; set; } = "CREATED";
        // CREATED, APPROVED, COMPLETED, FAILED

        // التواريخ
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }
        // عشان نحتفظ بالـ Response كامل من PayPal للـ Debug
        public string? RawResponse { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }

    }
}
