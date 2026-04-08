using Microsoft.AspNetCore.Mvc;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;

namespace PriceManagement.API.Controllers;

[ApiController]
[Route("api/prices")]
public class PricesController : ControllerBase
{
    private readonly IPriceService _priceService;

    public PricesController(IPriceService priceService)
    {
        _priceService = priceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PriceQueryParameters query)
    {
        var data = await _priceService.GetListAsync(query);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _priceService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(new { message = "Price not found." });
        }

        return Ok(data);
    }

    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        var data = await _priceService.GetLatestPricesAsync();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PriceCreateRequest request)
    {
        var created = await _priceService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PriceUpdateRequest request)
    {
        var updated = await _priceService.UpdateAsync(id, request);
        return Ok(updated);
    }
}
