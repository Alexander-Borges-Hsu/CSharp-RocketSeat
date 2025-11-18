using Comunicacao.Requisicoes.Tarefa.CriarTarefa;
using Comunicacao.Respostas.Erro;
using Comunicacao.Respostas.Tarefa.CriarTarefa;
using ContextDb;
using ContextDb.Entidades.EntidadeTarefa;

namespace Aplicacao.UseCases.Tarefas.AtualizarTarefa;

public class AtualizarTarefaUseCase
{
    public CriarTarefaResposta Execute(Guid Id, CriarTarefaRequisicao requisicao)
    {
        var db = new GerenciadorDeTarefaDbContext();
        var Erros = new Erro().Erros;

        var tarefa = db.Tarefas.FirstOrDefault(tarefa => tarefa.Id == Id);

        if(tarefa is null)
        {
            Erros.Add("Tarefa não encontrada");
            throw new ErroExcecao(Erros, 404);
        }

        if (requisicao.Nome.Length > 100 || requisicao.Nome.Length < 1)
        {
            Erros.Add("O nome não pode ter mais de 100 caractéres ou menos de 1 caractér");
        }
        if (requisicao.Descricao != null && requisicao.Descricao.Length > 500)
        {
            Erros.Add("A descrição não pode ter mais de 500 caractéres");
        }
        if (!Enum.IsDefined(typeof(Prioridade), requisicao.Prioridade))
        {
            Erros.Add("O tipo de prioridade deve ser 0, 1 ou 2");
        }
        if (requisicao.DataFim < DateTime.Now)
        {
            Erros.Add("A data de término não pode estar no passado");
        }
        if (!Enum.IsDefined(typeof(Status), requisicao.Status))
        {
            Erros.Add("O tipo de status deve ser 0, 1 ou 2");
        }

        if (Erros.Any())
        {
            throw new ErroExcecao(Erros, 400);
        }

        tarefa.Nome = requisicao.Nome;
        tarefa.Descricao = requisicao.Descricao;
        tarefa.DataFim = requisicao.DataFim.ToString();
        tarefa.DataInicio = tarefa.DataInicio;
        tarefa.Prioridade = requisicao.Prioridade;
        tarefa.Status = requisicao.Status;

        db.SaveChanges();

        return new CriarTarefaResposta
        {
            Id = Id,
            Nome = tarefa.Nome,
        };

    }
}
