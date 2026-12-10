using Gestion_Reuniones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexión a SQL Server
builder.Services.AddDbContext<GestionReunionesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Habilitar CORS para el Frontend (Vite en puerto 5173)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 1. Habilitar CORS para Arquitectura Distribuida (Frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// 2. DbContext
builder.Services.AddDbContext<GestionReunionesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Repositorios (Infrastructure)
builder.Services.AddScoped<IResidenteRepository, ResidenteRepository>();
builder.Services.AddScoped<IReunionRepository, ReunionRepository>();
builder.Services.AddScoped<IAcuerdoRepository, AcuerdoRepository>();
builder.Services.AddScoped<IAsistenciaRepository, AsistenciaRepository>();

// 4. Servicios de Negocio (Application)
builder.Services.AddScoped<IResidenteService, ResidenteService>();
builder.Services.AddScoped<IReunionService, ReunionService>();
builder.Services.AddScoped<IAcuerdoService, AcuerdoService>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();

var app = builder.Build();

// 3. Aplicar CORS ANTES de Authorization y MapControllers
app.UseCors("AllowFrontend");

app.UseAuthorization();
app.MapControllers();

app.Run();