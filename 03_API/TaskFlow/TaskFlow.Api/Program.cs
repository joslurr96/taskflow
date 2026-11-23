
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Registrar los controladores
builder.Services.AddControllers();

// Configurar OpenAPI

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new Microsoft.OpenApi.OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, Microsoft.OpenApi.IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new Microsoft.OpenApi.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Introduce el token JWT obtenido en /api/auth/login"
            };

        document.Security ??= new List<Microsoft.OpenApi.OpenApiSecurityRequirement>();

        document.Security.Add(
            new Microsoft.OpenApi.OpenApiSecurityRequirement
            {
                [new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                    "Bearer",
                    document)] = new List<string>()
            });

        return Task.CompletedTask;
    });
});

// Configurar Entity Framework Core con SQL Server
builder.Services.AddDbContext<TaskFlowScaffoldDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TaskFlowDB")
    )
);

// Configuración de autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "No se ha configurado la clave JWT.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe tener al menos 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.WebHost.UseUrls(
    "http://0.0.0.0:5126",
    "https://localhost:7023"
);

var app = builder.Build();

// Configurar OpenAPI en desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "TaskFlow API v1"
        );
    });
}

// Redirección HTTPS fuera de desarrollo
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Carpeta privada para fotografías de incidencias.
// Los archivos se entregarán mediante un endpoint protegido con JWT.
var carpetaFotografias = Path.Combine(
    app.Environment.ContentRootPath,
    "FotografiasIncidencias"
);

Directory.CreateDirectory(carpetaFotografias);

// Autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Mapear controladores
app.MapControllers();

app.Run();
