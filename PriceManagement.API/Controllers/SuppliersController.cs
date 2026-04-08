using Microsoft.AspNetCore.Mvc;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;

namespace PriceManagement.API.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] SupplierQueryParameters query)
    {
        var data = await _supplierService.GetListAsync(query);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _supplierService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(new { message = "Supplier not found." });
        }

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupplierCreateRequest request)
    {
        var created = await _supplierService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SupplierUpdateRequest request)
    {
        var updated = await _supplierService.UpdateAsync(id, request);
        return Ok(updated);
    }
}
