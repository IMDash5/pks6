using BlazorServer.Data;
using BlazorServer.Dtos;
using BlazorServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(AppDbContext db) : ControllerBase
{
    // GET /api/products
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll(CancellationToken ct)
    {
        var items = await db.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        return Ok(items);
    }

    // POST /api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] ProductCreateUpdateDto dto, CancellationToken ct)
    {
        var entity = new Product
        {
            Name = dto.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Price = dto.Price,
            Stock = dto.Stock
        };

        db.Products.Add(entity);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, entity);
    }

    // PUT /api/products?id=123
    [HttpPut]
    public async Task<ActionResult<Product>> Update([FromQuery] int id, [FromBody] ProductCreateUpdateDto dto, CancellationToken ct)
    {
        var entity = await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
            return NotFound();

        entity.Name = dto.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        entity.Price = dto.Price;
        entity.Stock = dto.Stock;

        await db.SaveChangesAsync(ct);
        return Ok(entity);
    }

    // DELETE /api/products?id=123
    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] int id, CancellationToken ct)
    {
        var entity = await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
            return NotFound();

        db.Products.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}

