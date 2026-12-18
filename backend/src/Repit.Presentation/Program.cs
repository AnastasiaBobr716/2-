using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence;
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

// Swagger (с поддержкой JWT)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Repit API",
        Version = "v1",
        Description = "API приложения фитнес-трекинга repit (Лабораторная работа №5 — авторизация)."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.SchemaFilter<EnumSchemaFilter>();

    // Swagger: кнопка Authorize для JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT-токен. В реальной работе передаётся через HttpOnly-cookie 'access_token'."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// CORS для Angular-фронтенда (с credentials для cookie)
var frontendUrl = builder.Configuration["AppSettings:FrontendUrl"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(frontendUrl)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());   // ← обязательно для cookie
});

// === Persistence + Auth ===
builder.Services.AddRepitStorage(builder.Configuration);

// === JWT аутентификация ===
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Jwt секция не задана.");
var tokenService = new JwtTokenService(Microsoft.Extensions.Options.Options.Create(jwtSettings));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = tokenService.GetValidationParameters();
        // Чтение JWT из HttpOnly-cookie 'access_token'
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Cookies["access_token"];
                if (!string.IsNullOrEmpty(token))
                {
                    ctx.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Доменные сервисы
builder.Services.AddScoped<IUserDomainService, UserDomainService>();
builder.Services.AddScoped<IExerciseDomainService, ExerciseDomainService>();

// Валидация DTO
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserDtoValidator>();

var app = builder.Build();

// Pipeline (порядок важен!)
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
// аутентификация ДО авторизации и ДО MapControllers
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
