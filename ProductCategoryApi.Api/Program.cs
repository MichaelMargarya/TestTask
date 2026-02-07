using Microsoft.EntityFrameworkCore;
using ProductCategoryApi.Infrastructure.Data;
using ProductCategoryApi.Infrastructure.Repositories;
using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Application.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using ProductCategoryApi.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

// Подключение DbContext (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("ProductCategoryApi.Infrastructure")
    ));


// Репозиторий
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

// Сервисы
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Контроллеры + FluentValidation
builder.Services.AddControllers()
    .AddFluentValidation(fv =>
    {
        fv.RegisterValidatorsFromAssemblyContaining<ProductValidator>();
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
