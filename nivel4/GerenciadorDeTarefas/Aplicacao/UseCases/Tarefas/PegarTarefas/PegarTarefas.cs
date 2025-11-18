using ContextDb;
using ContextDb.Entidades.EntidadeTarefa;

namespace Aplicacao.UseCases.Tarefas.PegarTarefas;

public class PegarTarefas
{
    public List<EntidadeTarefa> Execute()
    {
        var db = new GerenciadorDeTarefaDbContext();

        List<EntidadeTarefa> tarefas= db.Tarefas.ToList();

        return tarefas;
    }
}
