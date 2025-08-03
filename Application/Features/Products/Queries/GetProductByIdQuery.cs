using MediatR;
using Application.DTOs;

namespace Application.Features.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public int Id { get; set; }
} 