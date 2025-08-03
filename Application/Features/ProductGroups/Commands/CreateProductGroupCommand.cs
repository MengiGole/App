using MediatR;
using Application.DTOs;

namespace Application.Features.ProductGroups.Commands;

public class CreateProductGroupCommand : IRequest<ProductGroupDto>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
} 