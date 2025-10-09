using Prova.Models;
using Prova.Repositories;
using Prova.Services;
using Prova.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<List<Projeto>>();
builder.Services.AddSingleton<List<Visita>>();

builder.Services.AddScoped<VisitaRepository>();
builder.Services.AddScoped<ProjetoRepository>();

builder.Services.AddScoped<IProjeto, ProjetoService>();
builder.Services.AddScoped<IVisita, VisitaService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
