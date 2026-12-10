using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Service;
using Gestion_Reuniones.Infrastructure.Context;
using Gestion_Reuniones.Infrastructure.Interfaces;
using Gestion_Reuniones.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();