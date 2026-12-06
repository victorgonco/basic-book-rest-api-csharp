using BooksRestApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//injetando a configuração feita no appsettings.
builder.Services.AddDbContext<BooksRestApiContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    );

// Build do app como um todo.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


// Middlewares

// Redirecionamento HTTP to HTTPS
app.UseHttpsRedirection();

// Auth commum
app.UseAuthorization();

// Mapeamento das rotas.
app.MapControllers();

app.Run();
