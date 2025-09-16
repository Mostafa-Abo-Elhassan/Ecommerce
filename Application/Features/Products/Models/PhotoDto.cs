using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products.Models
{
    public class PhotoDto
    {
        public int Id { get; set; }
        public string ImageName { get; set; } = string.Empty;
        public int ProductId { get; set; }
    }
}
