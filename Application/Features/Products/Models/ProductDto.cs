using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products.Models
{
    public class ProductDto
    {
        public int Id { get; set; } // مهم عشان نستخدمه في التحديث والحذف
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public ICollection<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
    }
}
