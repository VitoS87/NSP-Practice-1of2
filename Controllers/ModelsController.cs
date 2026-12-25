using FurnitureSales.Api.Data;
using FurnitureSales.Api.Dtos;
using FurnitureSales.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurnitureSales.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModelsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ModelsController(AppDbContext db) => _db = db;

    /// <summary>Получить все модели мебели</summary>
    [HttpGet]
    public async Task<ActionResult<List<ModelDto>>> GetAll()
        => Ok(await _db.Models
            .Select(m => new ModelDto(m.ModelId, m.Name, m.Article, m.Characteristics, m.Price))
            .ToListAsync());

    /// <summary>Получить модель по ID</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ModelDto>> Get(long id)
    {
        var m = await _db.Models.FindAsync(id);
        return m is null
            ? NotFound(new { message = $"Модель {id} не найдена" })
            : Ok(new ModelDto(m.ModelId, m.Name, m.Article, m.Characteristics, m.Price));
    }

    /// <summary>Создать модель мебели</summary>
    [HttpPost]
    public async Task<ActionResult<ModelDto>> Create(ModelCreateDto dto)
    {
        if (dto.Price <= 0)
            return BadRequest(new { message = "Стоимость должна быть > 0" });

        if (await _db.Models.AnyAsync(x => x.Article == dto.Article))
            return Conflict(new { message = $"Артикул {dto.Article} уже существует" });

        var m = new FurnitureModel
        {
            Name = dto.Name,
            Article = dto.Article,
            Characteristics = dto.Characteristics,
            Price = dto.Price
        };
        _db.Models.Add(m);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = m.ModelId },
            new ModelDto(m.ModelId, m.Name, m.Article, m.Characteristics, m.Price));
    }

    /// <summary>Обновить модель</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, ModelCreateDto dto)
    {
        var m = await _db.Models.FindAsync(id);
        if (m is null) return NotFound();

        m.Name = dto.Name;
        m.Article = dto.Article;
        m.Characteristics = dto.Characteristics;
        m.Price = dto.Price;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Удалить модель</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var m = await _db.Models.FindAsync(id);
        if (m is null) return NotFound();

        if (await _db.Sales.AnyAsync(s => s.ModelId == id))
            return BadRequest(new { message = "Модель участвует в продажах — удаление запрещено" });

        _db.Models.Remove(m);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}