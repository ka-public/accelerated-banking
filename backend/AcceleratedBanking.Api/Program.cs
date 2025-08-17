using AcceleratedBanking.Services;
using AcceleratedBanking.Services.Interfaces;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI for services
builder.Services.AddScoped<IMortgageCalculatorService, MortgageCalculatorService>();
builder.Services.AddScoped<IOverdraftCalculatorService, OverdraftCalculatorService>();
builder.Services.AddScoped<ISimulationService, SimulationService>();

// CORS (allow Angular dev container)
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("frontend", p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("frontend");
app.MapControllers();
app.Run();