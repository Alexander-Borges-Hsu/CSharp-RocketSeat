using ContextDb.Entidades.EntidadeTarefa;
using Microsoft.EntityFrameworkCore;

namespace ContextDb;

public class GerenciadorDeTarefaDbContext : DbContext
{
    public  DbSet<EntidadeTarefa> Tarefas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=C:\\CSharp-RocketSeat\\nivel4\\GerenciadorDeTarefas\\gerenciadorDeTarefasdb.db");
    }
}
