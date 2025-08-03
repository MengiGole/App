using MediatR;
using Application.DTOs;

namespace Application.Features.ProductGroups.Queries;

public class GetAllProductGroupsQuery : IRequest<IEnumerable<ProductGroupDto>>
{
} 