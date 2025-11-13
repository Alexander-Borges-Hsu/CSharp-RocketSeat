using GerenciadorLivraria.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorLivraria.Infraestrutura;

public sealed class LivrariaDbContext : DbContext
{
    public DbSet<EntidadeLivro> Livros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=C:\\CSharp-RocketSeat\\nivel3\\GerenciadorLivraria\\GerenciadorLivrariaDb.db");
    }
}
