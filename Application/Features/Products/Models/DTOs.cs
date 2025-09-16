using Application.Features.Products.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products.Models
{
    // إضافة منتج
    using Application.Features.Products.Models;
using MediatR;

public class CreateProductCommand : IRequest<ProductDto>
{
    public AddProductDto Product { get; set; }

    public CreateProductCommand(AddProductDto product)
    {
        Product = product;
    }
}

// تحديث منتج
public class UpdateProductCommand : IRequest<ProductDto>
{
    public UpdateProductDto Product { get; set; }

    public UpdateProductCommand(UpdateProductDto product)
    {
        Product = product;
    }
}

// حذف منتج
public class DeleteProductCommand : IRequest<bool>
{
    public int Id { get; set; }

    public DeleteProductCommand(int id)
    {
        Id = id;
    }
}
}

namespace Application.Features.Products.Queries
{
    // جلب منتج معين
    public class GetProductByIdQuery : IRequest<ProductDto>
    {
        public int Id { get; set; }

        public GetProductByIdQuery(int id)
        {
            Id = id;
        }
    }

    // جلب كل المنتجات
    public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
    {
    }
}
