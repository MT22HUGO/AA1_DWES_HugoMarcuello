using AA1_DWES_HugoMarcuello.Repositories;
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
builder.Services.AddScoped<IRecetaRepository, RecetaRepository>(provider =>
    new RecetaRepository(connectionString)
);
builder.Services.AddScoped<IIngredienteRepository, IngredienteRepository>(provider =>
    new IngredienteRepository(connectionString)
);
builder.Services.AddScoped<IPasoRepository, PasoRepository>(provider =>
    new PasoRepository(connectionString)
);
builder.Services.AddScoped<IValoracionRepository, ValoracionRepository>(provider =>
    new ValoracionRepository(connectionString)
);
builder.Services.AddScoped<IRecetaIngredienteRepository, RecetaIngredienteRepository>(provider =>
    new RecetaIngredienteRepository(connectionString)
);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

