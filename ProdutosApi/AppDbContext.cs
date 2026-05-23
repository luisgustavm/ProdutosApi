using Microsoft.EntityFrameworkCore;
using ProdutosApi.Models;

namespace ProdutosApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Descricao).HasMaxLength(500);
            entity.Property(p => p.Preco).HasColumnType("decimal(10,2)");
        });
    }
}
