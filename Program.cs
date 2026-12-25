using FurnitureSales.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Контроллеры + Swagger (без ручной OpenApiInfo — работает из коробки) ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- База данных SQLite ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=furniture.db"));

// --- CORS для Avalonia-клиента ---
builder.Services.AddCors(options => options.AddPolicy("AllowAll", policy =>
    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// --- Авто-создание БД + тестовые данные ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

// --- Swagger ---
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Furniture Sales API v1");
    options.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");
app.MapControllers();
app.Run();