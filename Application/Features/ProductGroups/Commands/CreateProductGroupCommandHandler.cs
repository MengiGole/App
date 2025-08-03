using MediatR;
using AutoMapper;
using Application.DTOs;
using Domain.Entities;
using Application.Interfaces;

namespace Application.Features.ProductGroups.Commands;

public class CreateProductGroupCommandHandler : IRequestHandler<CreateProductGroupCommand, ProductGroupDto>
{
    private readonly IGenericRepository<ProductGroup> _repository;
    private readonly IMapper _mapper;

    public CreateProductGroupCommandHandler(IGenericRepository<ProductGroup> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductGroupDto> Handle(CreateProductGroupCommand request, CancellationToken cancellationToken)
    {
        var productGroup = new ProductGroup
        {
            Name = request.Name,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        var createdProductGroup = await _repository.AddAsync(productGroup);
        return _mapper.Map<ProductGroupDto>(createdProductGroup);
    }
} 