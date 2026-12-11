using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence;
using Repit.Infrastructure.Repositories;
using Repit.Presentation.Common;
using Repit.Presentation.Middleware;
using Repit.Presentation.Swagger;
using Repit.Presentation.Validators;

var builder = WebApplication.CreateBuilder(args);

// Конфигурация
builder.Services.Configure<AppSettingsOptions>(
    builder.Configuration.GetSection(AppSettingsOptions.SectionName));

// Контроллеры + JSON (camelCase и enum'ы строками)
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Единый формат ошибок автовалидации [ApiController]
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(kvp => kvp.Value?.Errors.Count > 0)
            .SelectMany(kvp => kvp.Value!.Errors.Select(e =>
                string.IsNullOrWhiteSpace(e.ErrorMessage)
                    ? e.Exception?.Message ?? "Ошибка"
                    : e.ErrorMessage))
            .ToList();

        var message = errors.Count > 0
            ? "Ошибка валидации: " + string.Join("; ", errors)
            : "Ошибка валидации.";

        return new BadRequestObjectResult(ApiResponse<object>.Fail(message));
    };
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Repit API",
        Version = "v1",
        Description = "API приложения фитнес-трекинга repit (Лабораторная работа №3)."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.SchemaFilter<EnumSchemaFilter>();
});

// CORS для Angular-фронтенда
var frontendUrl = builder.Configuration["AppSettings:FrontendUrl"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(frontendUrl)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Dependency Injection
builder.Services.AddSingleton<InMemoryDataStore>();

builder.Services.AddScoped<IUserRepository, MockUserRepository>();
builder.Services.AddScoped<IProductRepository, MockProductRepository>();
builder.Services.AddScoped<IExerciseRepository, MockExerciseRepository>();

builder.Services.AddScoped<IUserDomainService, UserDomainService>();
builder.Services.AddScoped<IExerciseDomainService, ExerciseDomainService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserDtoValidator>();

var app = builder.Build();

// Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Repit API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("Frontend");
app.MapControllers();

app.Run();
