using Aplicacao.UseCases.Tarefas.AtualizarTarefa;
using Aplicacao.UseCases.Tarefas.CriarTarefa;
using Aplicacao.UseCases.Tarefas.DeletarTarefa;
using Aplicacao.UseCases.Tarefas.PegarTarefaPorId;
using Aplicacao.UseCases.Tarefas.PegarTarefas;
using Comunicacao.Requisicoes.Tarefa.CriarTarefa;
using Comunicacao.Respostas.Erro;
using Comunicacao.Respostas.Tarefa.CriarTarefa;
using ContextDb.Entidades.EntidadeTarefa;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefas.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TarefaController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<EntidadeTarefa>), StatusCodes.Status200OK)]
    public IActionResult PegarTarefas()
    {
        var resposta = new PegarTarefas().Execute();
        return Ok(resposta);
    }

    [HttpGet("{Id}")]
    [ProducesResponseType(typeof(EntidadeTarefa), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult PegarTarefaPorId([FromRoute] Guid Id)
    {
        try
        {
            var resposta = new PegarTarefaPorIdUseCase().Execute(Id);
            return Ok(resposta);
        }
        catch(ErroExcecao err)
        {
            return StatusCode(err.TipoErro, new
            {
                erro = err.Erros
            });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(CriarTarefaResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status400BadRequest)]
    public IActionResult CriarTarefa([FromBody] CriarTarefaRequisicao requisicao)
    {
        try
        {
            var resposta = new CriarTarefaUseCase().Execute(requisicao);
            return Created(string.Empty, resposta);
        }
        catch (ErroExcecao err)
        {
            return StatusCode(err.TipoErro, new
            {
                erros = err.Erros
            });
        }
    }

    [HttpPut("{Id}")]
    [ProducesResponseType(typeof(CriarTarefaResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult AtualizarTarefa([FromRoute] Guid Id, [FromBody] CriarTarefaRequisicao requisicao)
    {
        try
        {
            var resposta = new AtualizarTarefaUseCase().Execute(Id, requisicao);

            return Ok(resposta);
        }
        catch(ErroExcecao err)
        {
            return StatusCode(err.TipoErro, new
            {
                erros = err.Erros
            });
        }
    }

    [HttpDelete("{Id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType( typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult DeletarTarefa([FromRoute] Guid Id)
    {
        try
        {
            new DeletarTarefaUseCase().Execute(Id);
            return NoContent();
        }
        catch(ErroExcecao err)
        {
            return NotFound(err.Erros);
        }
    }


}
