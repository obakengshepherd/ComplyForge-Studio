using ComplyForge.Application.Commands;
using ComplyForge.Domain.Interfaces;
using ComplyForge.Infrastructure.Data;
using ComplyForge.Infrastructure.Repositories;
using ComplyForge.Infrastructure.RulesEngine;
using ComplyForge.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=complyforge;Username=postgres;Password=postgres";

builder.Services.AddDbContext<ComplyForgeDbContext>(options =>
    options.UseNpgsql(connectionString,
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("ComplyForge.Infrastructure")));

// JWT Authentication configuration
var jwtKey = builder.Configuration["Jwt:Key"] ?? "ComplyForge-Super-Secret-Key-2024-Change-In-Production-Min-32-Chars!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ComplyForgeStudio";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ComplyForgeClients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ComplianceOfficer", policy => policy.RequireRole("ComplianceOfficer", "Admin"));
    options.AddPolicy("Auditor", policy => policy.RequireRole("Auditor", "ComplianceOfficer", "Admin"));
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "http://localhost:5000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Swagger/OpenAPI configuration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ComplyForge Studio API",
        Version = "v1",
        Description = "Enterprise Regulatory Compliance & Reporting Automation Engine",
        Contact = new OpenApiContact
        {
            Name = "ComplyForge Team",
            Email = "compliance@complyforge.com"
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Register repositories
builder.Services.AddScoped<IComplianceRuleRepository, ComplianceRuleRepository>();
builder.Services.AddScoped<IComplianceViolationRepository, ComplianceViolationRepository>();
builder.Services.AddScoped<IRegulatoryReportRepository, RegulatoryReportRepository>();

// Register services
builder.Services.AddScoped<IComplianceRuleEngine, ComplianceRuleEngine>();
builder.Services.AddScoped<IReportGenerationService, ReportGenerationService>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateComplianceRuleCommand).Assembly));

// Health checks
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ComplyForge Studio API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

// Database migration
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ComplyForgeDbContext>();
    dbContext.Database.Migrate();
}

app.Run();
