using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RhSys.API.Middlewares;
using RhSys.Application;
using RhSys.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ── Capas de Clean Architecture ──────────────────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ── Autenticacion JWT ─────────────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── Configurar CORS ──────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
        policy.WithOrigins("http://localhost:5242", "https://localhost:7198", "http://localhost:5102") // Puertos permitidos para Blazor
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// ── Poblado Inicial de la Base de Datos (Seed) ───────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RhSys.Infrastructure.Persistence.ApplicationDbContext>();
    context.Database.EnsureCreated();
    
    if (!context.Empleados.Any())
    {
        var authService = scope.ServiceProvider.GetRequiredService<RhSys.Application.Interfaces.IAuthService>();
        context.Empleados.Add(new RhSys.Domain.Entities.Empleado
        {
            Id = Guid.NewGuid(),
            Nombre = "Admin",
            Apellido = "System",
            Email = "admin@rhsys.com",
            PasswordHash = authService.HashearPassword("admin123"),
            Salario = 5000,
            FechaIngreso = DateTime.UtcNow,
            EstadoContrato = RhSys.Domain.Enums.EstadoContrato.Activo,
            TipoContrato = RhSys.Domain.Enums.TipoContrato.Permanente
        });
        context.SaveChanges();
    }
}

// ── Middleware pipeline (el orden importa) ────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();

// Habilitar CORS
app.UseCors("AllowBlazor");

// Intercepta todas las excepciones antes de que lleguen al cliente
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseAuthentication(); // ← primero Authentication
app.UseAuthorization();  // ← luego Authorization

app.MapControllers();
app.Run();
