using Microsoft.AspNetCore.Mvc;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;

namespace PriceManagement.API.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] ItemQueryParameters query)
    {
        var data = await _itemService.GetListAsync(query);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _itemService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(new { message = "Item not found." });
        }

        return Ok(data);
    }

    [HttpGet("{id:int}/supplier-prices")]
    public async Task<IActionResult> GetSupplierPrices(int id)
    {
        var data = await _itemService.GetSupplierPricesAsync(id);
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ItemCreateRequest request)
    {
        var created = await _itemService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ItemUpdateRequest request)
    {
        var updated = await _itemService.UpdateAsync(id, request);
        return Ok(updated);
    }
}
