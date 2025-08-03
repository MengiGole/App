using MediatR;
using Application.DTOs;

namespace Application.Features.Products.Queries;

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
} 