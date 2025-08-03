using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Features.ProductGroups.Queries;
using Application.Features.ProductGroups.Commands;
using Application.DTOs;

namespace App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductGroupsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductGroupsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductGroupDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductGroupsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductGroupDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetProductGroupByIdQuery { Id = id });
        if (result == null)
            return NotFound();
        
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProductGroupDto>> Create([FromBody] CreateProductGroupCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
} 