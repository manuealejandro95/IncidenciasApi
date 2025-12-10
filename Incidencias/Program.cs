using ClasesGenerales;
using Incidencias.Datos;
using Incidencias.Datos.Incidentes;
using Incidencias.Log;
using Incidencias.Log.IncidentesRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Servicios ---

// Configuración de clave JWT (En prod usar User-Secrets o Vault)
var jwtKey = "[;-Z0NnXi!E,){%u}0ay5+PQfe*uRNd%";
builder.Configuration["Jwt:Key"] = jwtKey;

// 1.1 Base de Datos en Memoria
builder.Services.AddDbContext<ContextDb>(opt => opt.UseInMemoryDatabase("IncidentDb"));

// 1.2 Inyección de Dependencias
builder.Services.AddScoped<IIncidenteRepository, IncidenteRepository>();
builder.Services.AddScoped<IIncidenteQuery, IncidenteQuery>();

// 1.3 Autenticación JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// 1.4 API Controllers
builder.Services.AddControllers();


// 1.5 Swagger con soporte JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Manejo de Incidentes API", Version = "v1" });

    // Configuración del botón "Authorize" en Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token.\r\n\r\nEjemplo: \"Bearer eyJhbGciOiJIUzI1Ni...\""
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// 2. Pipeline de Peticiones HTTP ---

// 2.1 Middleware Global de Excepciones (Debe ir primero para capturar todo)
app.UseMiddleware<GlobalExceptions>();

// 2.2 Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 2.3 Seguridad (AuthN y AuthZ)
app.UseAuthentication();
app.UseAuthorization();

// 2.4 Mapeo de Endpoints
app.MapControllers();

app.Run();
