using SistemaCursos.API.Services;

var builder = WebApplication.CreateBuilder(args);

// === REGISTRA TU SERVICIO AQUÍ ===
builder.Services.AddSingleton<CursoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Mantenemos la configuración por defecto de tu proyecto para evitar fallos
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
