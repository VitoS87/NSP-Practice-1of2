using FurnitureSales.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurnitureSales.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    /// <summary>Отчёт 1: сводка по покупателям</summary>
    [HttpGet("customers-summary")]
    public async Task<IActionResult> CustomersSummary() => Ok(await _db.Customers
        .Select(c => new
        {
            Customer = c.Name,
            Contracts = _db.Contracts.Count(x => x.CustomerId == c.CustomerId),
            Units = _db.Sales
                .Where(s => _db.Contracts.Any(x => x.ContractId == s.ContractId && x.CustomerId == c.CustomerId))
                .Sum(s => (int?)s.Quantity) ?? 0,
            Revenue = _db.Sales
                .Where(s => _db.Contracts.Any(x => x.ContractId == s.ContractId && x.CustomerId == c.CustomerId))
                .Sum(s => (decimal?)(s.Quantity * s.Model!.Price)) ?? 0
        })
        .ToListAsync());

    /// <summary>Отчёт 2: сводка по моделям</summary>
    [HttpGet("models-summary")]
    public async Task<IActionResult> ModelsSummary() => Ok(await _db.Models
        .Select(m => new
        {
            Model = m.Name + " (" + m.Article + ")",
            m.Price,
            UnitsSold = _db.Sales.Where(s => s.ModelId == m.ModelId).Sum(s => (int?)s.Quantity) ?? 0,
            Revenue = _db.Sales.Where(s => s.ModelId == m.ModelId)
                               .Sum(s => (decimal?)(s.Quantity * m.Price)) ?? 0
        })
        .ToListAsync());

    /// <summary>Отчёт 3: непроданные модели</summary>
    [HttpGet("unsold-models")]
    public async Task<IActionResult> UnsoldModels() => Ok(await _db.Models
        .Where(m => !_db.Sales.Any(s => s.ModelId == m.ModelId))
        .Select(m => new { m.Name, m.Article, m.Price })
        .ToListAsync());

    /// <summary>Отчёт 4: исполнение договоров</summary>
    [HttpGet("contracts-execution")]
    public async Task<IActionResult> ContractsExecution() => Ok(await _db.Contracts
        .Include(c => c.Customer)
        .Select(c => new
        {
            c.Number,
            Customer = c.Customer!.Name,
            c.SignedDate,
            c.ExecutionDate,
            c.Status,
            Total = _db.Sales
                .Where(s => s.ContractId == c.ContractId)
                .Sum(s => (decimal?)(s.Quantity * s.Model!.Price)) ?? 0
        })
        .ToListAsync());

    /// <summary>Отчёт 5: топ-5 моделей по выручке</summary>
    [HttpGet("top5")]
    public async Task<IActionResult> Top5()
    {
        var all = await _db.Sales
            .Include(s => s.Model)
            .GroupBy(s => s.ModelId)
            .Select(g => new
            {
                Model = g.First()!.Model!.Name + " (" + g.First()!.Model!.Article + ")",
                Revenue = g.Sum(s => s.Quantity * s.Model!.Price)
            })
            .OrderByDescending(x => x.Revenue)
            .Take(5)
            .ToListAsync();

        decimal totalRevenue = all.Sum(x => x.Revenue);
        var result = all.Select(x => new
        {
            x.Model,
            x.Revenue,
            Share = totalRevenue == 0 ? 0 : Math.Round(x.Revenue / totalRevenue * 100, 2)
        });

        return Ok(result);
    }
}