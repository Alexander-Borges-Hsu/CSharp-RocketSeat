using Microsoft.AspNetCore.Mvc;
using MinhaApi.Comunicacao.Requisicoes.Usuario.AtualizarUsuario;
using MinhaApi.Comunicacao.Requisicoes.Usuario.CriarUsuario;
using MinhaApi.Comunicacao.Resposta.Usuario.AtualizarUsuario;
using MinhaApi.Comunicacao.Resposta.Usuario.CriarUsuario;
using MinhaApi.Comunicacao.Resposta.Usuario.PegarUsuarioPorId;
using MinhaApi.Comunicacao.Resposta.Usuario.PegarUsuarios;

namespace MinhaApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PegarUsuariosResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    public IActionResult PegarUsuarios()
    {
        return Ok(new PegarUsuariosResposta { });
    }

    [HttpGet]
    [Route("{Id}")]
    [ProducesResponseType(typeof(PegarUsuarioPorIdResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(String), StatusCodes.Status404NotFound)]
    public IActionResult PegarUsuarioPorId([FromRoute] int Id)
    {
        return Ok();
    }

    [HttpPost]
    [ProducesResponseType(typeof(CriarUsuarioResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(String), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    public IActionResult Criar([FromBody] CriarUsuarioRequisicao usuario)
    {
        return Created(string.Empty, new CriarUsuarioResposta { Nome = usuario.Nome, Email = usuario.Email });
    }

    [HttpPut]
    [Route("{Id}")]
    [ProducesResponseType(typeof(AtualizarUsuarioResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(String), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(String), StatusCodes.Status404NotFound)]
    public IActionResult Atualizar([FromRoute] int Id ,[FromBody] AtualizarUsuarioRequisicao usuario)
    {

        return Ok(new AtualizarUsuarioResposta { Id = Id, Nome = usuario.Nome, Email= usuario.Email });
    }

    [HttpDelete]
    [Route("{Id}")]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(void), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(String), StatusCodes.Status404NotFound)]
    public IActionResult Deletar([FromRoute] int Id)
    {
        return NoContent();
    }
}
