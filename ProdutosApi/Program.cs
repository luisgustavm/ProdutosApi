using Microsoft.EntityFrameworkCore;
using ProdutosApi;
using ProdutosApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configurando Swagger para testes
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "🐳 Produtos API", Version = "v1", Description = "API de catálogo containerizada" });
});

// Configurando conexão PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Produtos API v1");
    c.RoutePrefix = string.Empty;
});

app.UseCors();

// Endpoint de Health Check (Crucial para o Render.com!)
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// Endpoints de Produtos
app.MapGet("/produtos", async (AppDbContext db) => await db.Produtos.ToListAsync());

app.MapGet("/produtos/{id:int}", async (int id, AppDbContext db) =>
    await db.Produtos.FindAsync(id) is Produto p ? Results.Ok(p) : Results.NotFound());

app.MapPost("/produtos", async (Produto produto, AppDbContext db) =>
{
    produto.CriadoEm = DateTime.UtcNow;
    db.Produtos.Add(produto);
    await db.SaveChangesAsync();
    return Results.Created($"/produtos/{produto.Id}", produto);
});

// Executa a criação do banco automaticamente ao iniciar a API
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.EnsureCreated();
    }
    catch { }
}

app.Run();