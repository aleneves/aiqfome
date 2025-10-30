using aiqfome.Application.Interfaces;
using aiqfome.Application.Services;
using aiqfome.Domain.Repositories.Interfaces;
using aiqfome.Domain.Services;
using aiqfome.DomainServices.Services;
using aiqfome.Infra.Data;
using aiqfome.Infra.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IClienteAppService, ClienteAppService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();    
builder.Services.AddScoped<IClienteService, ClienteService>();

builder.Services.AddDbContext<Context>(options => options.UseSqlite
    (builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "aiqfome API",
        Version = "v1",
        Description = "API de produtos favoritos de cliente .NET 9"
    });
});

var app = builder.Build();

// Habilita Swagger e UI 
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "aiqfome API v1");
    options.RoutePrefix = "swagger";
});

// Habilita o Scalar
app.MapScalarApiReference(
    endpointPrefix: "scalar",
    options =>
    {
        // Define o endpoint da sua OpenAPI (gerado pelo Swagger)
        options.WithOpenApiRoutePattern("/swagger/v1/swagger.json");
        // Define o título da UI
        options.WithTitle("aiqfome API");
    }
);


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
