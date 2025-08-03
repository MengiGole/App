using MediatR;
using AutoMapper;
using Application.DTOs;
using Domain.Entities;
using Application.Interfaces;

namespace Application.Features.ProductGroups.Queries;

public class GetAllProductGroupsQueryHandler : IRequestHandler<GetAllProductGroupsQuery, IEnumerable<ProductGroupDto>>
{
    private readonly IGenericRepository<ProductGroup> _repository;
    private readonly IMapper _mapper;

    public GetAllProductGroupsQueryHandler(IGenericRepository<ProductGroup> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductGroupDto>> Handle(GetAllProductGroupsQuery request, CancellationToken cancellationToken)
    {
        var productGroups = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ProductGroupDto>>(productGroups);
    }
} 