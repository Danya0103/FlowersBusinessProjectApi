using Microsoft.EntityFrameworkCore;
using FlowersBusinessProjectApi.Data;
using FlowersBusinessProjectApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Підключаємо ShopDbContext — рядок береться з appsettings.json
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Реєструємо сервіс:
// Кожен раз коли хтось просить IFlowersService — отримує FlowersService.
// Scoped = один об'єкт на весь HTTP-запит, потім знищується.
builder.Services.AddScoped<IFlowersService, FlowersService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();