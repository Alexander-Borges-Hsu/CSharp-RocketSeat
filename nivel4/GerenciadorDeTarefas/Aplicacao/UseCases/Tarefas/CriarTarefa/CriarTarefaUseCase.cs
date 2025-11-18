using Comunicacao.Requisicoes.Tarefa.CriarTarefa;
using Comunicacao.Respostas.Erro;
using Comunicacao.Respostas.Tarefa.CriarTarefa;
using ContextDb;
using ContextDb.Entidades.EntidadeTarefa;

namespace Aplicacao.UseCases.Tarefas.CriarTarefa;

public class CriarTarefaUseCase
{
    public CriarTarefaResposta Execute(CriarTarefaRequisicao requisicao)
    {
        var Erros = new Erro().Erros;

        if(requisicao.Nome.Length > 100 || requisicao.Nome.Length < 1)
        {
            Erros.Add("O nome não pode ter mais de 100 caractéres ou menos de 1 caractér");
        }
        if(requisicao.Descricao != null && requisicao.Descricao.Length > 500)
        {
            Erros.Add("A descrição não pode ter mais de 500 caractéres");
        }
        if(!Enum.IsDefined(typeof(Prioridade), requisicao.Prioridade))
        {
            Erros.Add("O tipo de prioridade deve ser 0, 1 ou 2");
        }
        if(requisicao.DataFim < DateTime.Now)
        {
            Erros.Add("A data de término não pode estar no passado");
        }
        if(!Enum.IsDefined(typeof(Status), requisicao.Status))
        {
            Erros.Add("O tipo de status deve ser 0, 1 ou 2");
        }

        if (Erros.Any())
        {
            throw new ErroExcecao(Erros, 400);
        }

        var dbContext = new GerenciadorDeTarefaDbContext();

        var objetoCriarTarefaResposta = new EntidadeTarefa
        {
            Id = Guid.NewGuid(),
            Nome = requisicao.Nome.Trim(),
            Descricao = requisicao.Descricao?.Trim(),
            Prioridade = requisicao.Prioridade,
            Status = requisicao.Status,
            DataFim = requisicao.DataFim.ToString(),
            DataInicio = DateTime.Now.ToString(),

        };

        dbContext.Tarefas.Add(objetoCriarTarefaResposta);
        dbContext.SaveChanges();

        return new CriarTarefaResposta
        {
            Id = objetoCriarTarefaResposta.Id,
            Nome = objetoCriarTarefaResposta.Nome
        };

    }
}
