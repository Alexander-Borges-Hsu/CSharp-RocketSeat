using Comunicacao.Respostas.Erro;
using ContextDb;

namespace Aplicacao.UseCases.Tarefas.DeletarTarefa;

public class DeletarTarefaUseCase
{
    public void Execute(Guid Id)
    {
        var db = new GerenciadorDeTarefaDbContext();

        var Erros = new Erro().Erros;

        var tarefa = db.Tarefas.FirstOrDefault(tarefa => tarefa.Id == Id);

        if(tarefa is null)
        {
            Erros.Add("Tarefa não encontrada");
            throw new ErroExcecao(Erros, 404);
        }

        db.Remove(tarefa);
        db.SaveChanges();

    }
}
