using FurnitureSales.Api.Data;
using FurnitureSales.Api.Dtos;
using FurnitureSales.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurnitureSales.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    public CustomersController(AppDbContext db) => _db = db;

    /// <summary>Получить всех покупателей</summary>
    [HttpGet]
    public async Task<ActionResult<List<CustomerDto>>> GetAll()
        => Ok(await _db.Customers
            .Select(c => new CustomerDto(c.CustomerId, c.Code, c.Name, c.Address, c.Phone))
            .ToListAsync());

    /// <summary>Получить покупателя по ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> Get(long id)
    {
        var c = await _db.Customers.FindAsync(id);
        return c is null
            ? NotFound(new { message = $"Покупатель {id} не найден" })
            : Ok(new CustomerDto(c.CustomerId, c.Code, c.Name, c.Address, c.Phone));
    }

    /// <summary>Создать покупателя</summary>
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerCreateDto dto)
    {
        if (await _db.Customers.AnyAsync(x => x.Code == dto.Code))
            return Conflict(new { message = $"Код {dto.Code} уже существует" });

        var c = new Customer
        {
            Code = dto.Code,
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone
        };
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = c.CustomerId },
            new CustomerDto(c.CustomerId, c.Code, c.Name, c.Address, c.Phone));
    }

    /// <summary>Обновить покупателя</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, CustomerCreateDto dto)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        c.Code = dto.Code;
        c.Name = dto.Name;
        c.Address = dto.Address;
        c.Phone = dto.Phone;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Удалить покупателя</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        if (await _db.Contracts.AnyAsync(x => x.CustomerId == id))
            return BadRequest(new { message = "У покупателя есть договоры — удаление запрещено" });

        _db.Customers.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}