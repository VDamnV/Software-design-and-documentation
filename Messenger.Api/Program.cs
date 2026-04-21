using Messenger.Api.Services;
using Messenger.Api.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Додаємо контролери для обробки API-запитів
builder.Services.AddControllers();

// Налаштовуємо підключення до SQLite (файл messenger.db буде створено в корені проєкту)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=messenger.db"));

// Реєструємо наші сервіси для Dependency Injection
builder.Services.AddScoped<MessageService>();

var app = builder.Build();

// Налаштовуємо маршрутизацію контролерів
app.MapControllers();

// Запускаємо застосунок
app.Run();