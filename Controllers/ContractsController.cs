using FurnitureSales.Api.Data;
using FurnitureSales.Api.Dtos;
using FurnitureSales.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// Явный псевдоним — исключает конфликт с System.Diagnostics.Contracts.Contract
using Contract = FurnitureSales.Api.Models.Contract;

namespace FurnitureSales.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ContractsController(AppDbContext db) => _db = db;

    /// <summary>Получить договоры (с фильтрами по дате и покупателю)</summary>
    [HttpGet]
    public async Task<ActionResult<List<ContractDto>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] long? customerId)
    {
        var q = _db.Contracts.Include(c => c.Customer).AsQueryable();

        if (from.HasValue) q = q.Where(c => c.SignedDate >= from.Value);
        if (to.HasValue) q = q.Where(c => c.SignedDate <= to.Value);
        if (customerId.HasValue) q = q.Where(c => c.CustomerId == customerId.Value);

        var list = await q.OrderBy(c => c.SignedDate)
            .Select(c => new ContractDto(
                c.ContractId,
                c.Number,
                c.CustomerId,
                c.Customer!.Name,
                c.SignedDate,
                c.ExecutionDate,
                c.Status,
                _db.Sales.Where(s => s.ContractId == c.ContractId)
                         .Sum(s => (decimal?)(s.Quantity * s.Model!.Price)) ?? 0))
            .ToListAsync();

        return Ok(list);
    }

    /// <summary>Создать договор</summary>
    [HttpPost]
    public async Task<ActionResult<ContractDto>> Create(ContractCreateDto dto)
    {
        if (dto.SignedDate > dto.ExecutionDate)
            return BadRequest(new { message = "Дата оформления не может быть позже даты исполнения" });

        if (!await _db.Customers.AnyAsync(c => c.CustomerId == dto.CustomerId))
            return BadRequest(new { message = "Покупатель не найден" });

        if (await _db.Contracts.AnyAsync(c => c.Number == dto.Number))
            return Conflict(new { message = $"Договор {dto.Number} уже существует" });

        var ct = new Contract
        {
            Number = dto.Number,
            CustomerId = dto.CustomerId,
            SignedDate = dto.SignedDate,
            ExecutionDate = dto.ExecutionDate,
            Status = dto.Status
        };
        _db.Contracts.Add(ct);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = ct.ContractId }, dto);
    }

    /// <summary>Удалить договор</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var ct = await _db.Contracts.FindAsync(id);
        if (ct is null) return NotFound();

        if (!await _db.Contracts.AnyAsync(c => c.CustomerId == ct.CustomerId && c.ContractId != id))
            return BadRequest(new { message = "У покупателя должен остаться хотя бы один договор (правило №7)" });

        _db.Contracts.Remove(ct);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}