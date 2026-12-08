using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Data;
using trabajo_Final_turnero;
using AutoMapper;
using trabajo_Final_turnero.Repositorios;
using trabajo_Final_turnero.Service;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IMapper>(serviceProvider =>
    MapperConfig.RegisterMaps(serviceProvider.GetRequiredService<ILoggerFactory>()).CreateMapper());

// Módulo de Turnos
builder.Services.AddScoped<ITurnoRepositorio, TurnoRepositorio>();
builder.Services.AddScoped<ITurnoService, TurnoService>();

// Módulos de médicos y pacientes
builder.Services.AddScoped<IMedicorepositorio, Medicorepositorio>();
builder.Services.AddScoped<IPacienterepositorio, Pacienterepositorio>();
builder.Services.AddScoped<IMedicoService, MedicoService>();
builder.Services.AddScoped<IPacienteService, PacienteService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
