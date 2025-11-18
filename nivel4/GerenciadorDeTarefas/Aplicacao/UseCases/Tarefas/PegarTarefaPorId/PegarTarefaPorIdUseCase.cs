using Comunicacao.Respostas.Erro;
using ContextDb;
using ContextDb.Entidades.EntidadeTarefa;

namespace Aplicacao.UseCases.Tarefas.PegarTarefaPorId;

public class PegarTarefaPorIdUseCase
{
    public EntidadeTarefa Execute(Guid Id)
    {
        var Erro = new Erro().Erros;

        var db = new GerenciadorDeTarefaDbContext();

        var tarefa = db.Tarefas.FirstOrDefault(tarefa => tarefa.Id == Id);

        if(tarefa is null)
        {
            Erro.Add("Nenhuma tarefa encontrada com esse ID");
        }
        if (Erro.Any())
        {
            throw new ErroExcecao(Erro, 404);
        }

        return tarefa;

    }
}
