using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using devprod.Data;
using devprod.Services;
using devprod.Config;
using devprod.Middleware;
using devprod.Core;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Конфигурация: JSON → ENV → CLI
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

// 🔹 Чтение настроек
var settings = builder.Configuration
    .GetSection("AppSettings")
    .Get<AppSettings>();

// 🔹 Валидация
SettingsValidator.Validate(settings);

// 🔹 Режим
if (settings.Mode == "Study")
{
    Console.WriteLine("Запуск в учебном режиме");
}
else
{
    Console.WriteLine("Запуск в боевом режиме");
}

// 🔹 DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

// 🔹 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 Controllers
builder.Services.AddControllers();

// 🔹 Services
builder.Services.AddScoped<IUserService, UserService>();

// 🔹 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowTrusted", policy =>
    {
        policy.WithOrigins(settings.AllowedOrigins.ToArray())
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//  Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429; 

    options.AddFixedWindowLimiter("read", opt =>
    {
        opt.PermitLimit = settings.Mode == "Study" ? 5 : 3; 
        opt.Window = TimeSpan.FromSeconds(10);
    });

    options.AddFixedWindowLimiter("write", opt =>
    {
        opt.PermitLimit = settings.Mode == "Study" ? 3 : 2;
        opt.Window = TimeSpan.FromSeconds(10);
    });
});

var app = builder.Build();

// 🔹 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔹 Middleware (ПОРЯДОК ВАЖЕН)
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseCors("AllowTrusted");
app.UseRateLimiter();

app.MapControllers();

app.Run();