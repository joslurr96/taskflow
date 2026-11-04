using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Generated.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Registrar los controladores
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Configurar OpenAPI
builder.Services.AddOpenApi();

// Configurar Entity Framework Core con SQL Server
builder.Services.AddDbContext<TaskFlowScaffoldDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("TaskFlowDB")
    )
);


var app = builder.Build();


// Configure the HTTP request pipeline.
// Configuración de la API
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
