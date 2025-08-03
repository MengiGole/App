using MediatR;
using AutoMapper;
using Application.DTOs;
using Domain.Entities;
using Application.Interfaces;

namespace Application.Features.ProductGroups.Queries;

public class GetProductGroupByIdQueryHandler : IRequestHandler<GetProductGroupByIdQuery, ProductGroupDto?>
{
    private readonly IGenericRepository<ProductGroup> _repository;
    private readonly IMapper _mapper;

    public GetProductGroupByIdQueryHandler(IGenericRepository<ProductGroup> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductGroupDto?> Handle(GetProductGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var productGroup = await _repository.GetByIdAsync(request.Id);
        return _mapper.Map<ProductGroupDto>(productGroup);
    }
} 