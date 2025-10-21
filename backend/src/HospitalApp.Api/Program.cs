using HospitalApp.Infrastructure;
using Microsoft.AspNetCore.Builder;
using MediatR;
using FluentValidation;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add OpenAPI (Swagger)
builder.Services.AddOpenApi();

// Add Infrastructure (EF Core, PostgreSQL, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// Register MediatR (from Application layer)
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(HospitalApp.Application.Patients.Commands.CreatePatient.CreatePatientCommand).Assembly));

// Register FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// ✅ Add Controllers (so we can use [ApiController] endpoints)
builder.Services.AddControllers();

// Add Swagger UI generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure request pipeline
if (app.Environment.IsDevelopment())
{
    // Minimal API OpenAPI
    app.MapOpenApi();

    // ✅ Enable Swagger UI
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// ✅ Map Controllers (for PatientsController, etc.)
app.MapControllers();

// ✅ Health check endpoint
app.MapGet("/health", async (HospitalApp.Infrastructure.Persistence.AppDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    return Results.Ok(new { DatabaseConnected = canConnect });
});

app.Run();
