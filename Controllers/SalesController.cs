using FurnitureSales.Api.Data;
using FurnitureSales.Api.Dtos;
using FurnitureSales.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurnitureSales.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _db;
    public SalesController(AppDbContext db) => _db = db;

    /// <summary>Получить все продажи</summary>
    [HttpGet]
    public async Task<ActionResult<List<SaleDto>>> GetAll()
        => Ok(await _db.Sales
            .Include(s => s.Contract)
            .Include(s => s.Model)
            .Select(s => new SaleDto(
                s.SaleId,
                s.ContractId,
                s.Contract!.Number,
                s.ModelId,
                s.Model!.Name,
                s.Model.Price,
                s.Quantity,
                s.Quantity * s.Model.Price))
            .ToListAsync());

    /// <summary>Создать продажу</summary>
    [HttpPost]
    public async Task<ActionResult<SaleDto>> Create(SaleCreateDto dto)
    {
        if (dto.Quantity <= 0)
            return BadRequest(new { message = "Количество должно быть > 0" });

        if (!await _db.Contracts.AnyAsync(c => c.ContractId == dto.ContractId))
            return BadRequest(new { message = "Договор не найден" });

        if (!await _db.Models.AnyAsync(m => m.ModelId == dto.ModelId))
            return BadRequest(new { message = "Модель не найдена" });

        var s = new Sale
        {
            ContractId = dto.ContractId,
            ModelId = dto.ModelId,
            Quantity = dto.Quantity
        };
        _db.Sales.Add(s);
        await _db.SaveChangesAsync();

        var model = await _db.Models.FindAsync(dto.ModelId);
        return Ok(new SaleDto(s.SaleId, s.ContractId, "",
            s.ModelId, model?.Name ?? "", model?.Price ?? 0,
            s.Quantity, s.Quantity * (model?.Price ?? 0)));
    }

    /// <summary>Удалить продажу</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var s = await _db.Sales.FindAsync(id);
        if (s is null) return NotFound();

        if (!await _db.Sales.AnyAsync(x => x.ContractId == s.ContractId && x.SaleId != id))
            return BadRequest(new { message = "По договору должна остаться хотя бы одна продажа (правило №11)" });

        _db.Sales.Remove(s);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}