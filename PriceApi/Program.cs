using PriceApi.Repositories;
using PriceApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<PriceService>();
builder.Services.AddScoped<EvolucaoContratoRepository>();

var app = builder.Build();

app.MapControllers();

await app.RunAsync();