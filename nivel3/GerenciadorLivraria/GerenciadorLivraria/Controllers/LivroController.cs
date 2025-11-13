using GerenciadorLivraria.Comunicacao.Erro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.AtualizarLivro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.CriarLivro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.PegarLivroPorId;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.PegarLivros;
using GerenciadorLivraria.Entidades;
using GerenciadorLivraria.Infraestrutura;
using GerenciadorLivraria.Modelos.Livro;
using GerenciadorLivraria.Validacao.Livro.AtualizarLivro;
using GerenciadorLivraria.Validacao.Livro.CriarLivro;
using GerenciadorLivraria.Validacao.Livro.DeletarLivro;
using GerenciadorLivraria.Validacao.Livro.PegarLivroPorId;
using GerenciadorLivraria.Validacao.Livro.PegarLivros;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorLivraria.Controllers;
[Route("api/[controller]")]
[ApiController]
public class LivroController : ControllerBase
{

    [HttpGet("{Id}")]
    [ProducesResponseType(typeof(PegarLivroPorIdResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult PegarLivroPorId([FromRoute] Guid Id)
    {
        try
        {
            PegarLivroPorIdResposta resposta = PegarLivroPorIdValidacao.PegarLivroPorId(Id);
            return Ok(resposta);
        }
        catch(ErroException err)
        {
            return NotFound(new
            {
                erros = err.Erros
            });
        }

    }

    [HttpGet]
    [ProducesResponseType(typeof(PegarLivrosRespostas), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    public IActionResult PegarLivros()
    {

        List<EntidadeLivro> livros = PegarLivrosValidacao.PegarLivros();

        return Ok(new PegarLivrosRespostas().Livros = livros);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CriarLivroResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    public IActionResult Criar([FromBody] CriarLivroRequisicao requisicao)
    {
        try
        {
            var livro = CriarLivroValidacao.Validar(requisicao);
            return Created(string.Empty, new CriarLivroResposta { Id = livro.livroId, Titulo = requisicao.Titulo.Trim(), Estoque = requisicao.Estoque });
        }
        catch(ErroException err)
        {
            return BadRequest(new
            {
                mensagem = err.Message,
                erros = err.Erros
            });
        }
    }

    [HttpPut("{Id}")]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult Atualizar([FromRoute] Guid Id, [FromBody] AtualizarLivroRequisicao requisicao)
    {
        try
        {
            AtualizarLivroValidacao.AtualizarLivro(Id, requisicao);
            return NoContent();
        }
        catch(ErroException err)
        {
            if(err.TipoErro == 400)
            {
                return BadRequest(new
                {
                    mensagem = err.Message,
                    erros = err.Erros
                });
            }

            return NotFound(new
            {
               erros = err.Erros
            });
        }

    }

    [HttpDelete("{Id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Erro), StatusCodes.Status404NotFound)]
    public IActionResult Deletar([FromRoute] Guid Id)
    {
        try
        {
            DeletarLivroValidacao.DeletarLivro(Id);
            return NoContent();
        }
        catch (ErroException err)
        {
            return NotFound(new
            {
                erros = err.Erros
            });
        }
    }   

}
