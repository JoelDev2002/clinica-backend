using ClinicaAPI.Data;
using ClinicaAPI.Data.Impl;
using ClinicaAPI.Middlewares;
using ClinicaAPI.Services;
using ClinicaAPI.Services.Impl;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<ICitaBd, CitaBd>();
builder.Services.AddSingleton<IMedicoBd, MedicoBd>();
builder.Services.AddSingleton<IPacienteBd, PacienteBd>();

builder.Services.AddSingleton<ICitaService, CitaService>();
builder.Services.AddSingleton<IMedicoService, MedicoService>();
builder.Services.AddSingleton<IPacienteService, PacienteService>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Clinica API",
        Version = "v1",
        Description = "API para gestionar citas, pacientes y médicos"
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Genera el JSON de Swagger
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
