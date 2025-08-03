using MediatR;
using Application.DTOs;

namespace Application.Features.ProductGroups.Queries;

public class GetProductGroupByIdQuery : IRequest<ProductGroupDto?>
{
    public int Id { get; set; }
} 