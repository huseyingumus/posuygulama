using Microsoft.EntityFrameworkCore;
using Pos.Api;
using Pos.Application.Interfaces;
using Pos.Application.Services;
using Pos.Data;
using Pos.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<PosDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("PosDb"));
});


// ...
builder.Services.AddScoped<ICatalogService, CatalogService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
await app.EnsureSeedAsync();
app.Run();