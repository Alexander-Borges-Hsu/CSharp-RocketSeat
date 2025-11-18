using GerenciadorPet.aplicacao.UseCases.Pet.AtualizarPet;
using GerenciadorPet.aplicacao.UseCases.Pet.CriarPet;
using GerenciadorPet.aplicacao.UseCases.Pet.DeletarPet;
using GerenciadorPet.aplicacao.UseCases.Pet.PegarPetPorId;
using GerenciadorPet.aplicacao.UseCases.Pet.PegarPets;
using GerenciadroPet.Comunicacao.Requisicoes;
using GerenciadroPet.Comunicacao.Respostas;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorPet.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class PetController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PegarPetsResposta), StatusCodes.Status200OK)]
    public IActionResult PegarPets()
    {
        var resposta = new PegarPetsUseCase().Execute();
        return Ok(resposta);
    }

    [HttpGet("{Id}")]
    [ProducesResponseType(typeof(CriarPetResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaErros), StatusCodes.Status404NotFound)]
    public IActionResult PegarPetPorId([FromRoute] Guid Id)
    {
        var resposta = new PegarPetPorIdUseCase().Execute(Id);

        if(resposta is null)
        {
            return NotFound();
        }

        return Ok(resposta);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CriarPetResposta), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespostaErros), StatusCodes.Status400BadRequest)]
    public IActionResult CriarPet([FromBody] CriarPetRequisicao requisicao)
    {
        var resposta = new CriarPetUseCase().Execute(requisicao);
        return Created(string.Empty, resposta);
    }

    [HttpPut("{Id}")]
    [ProducesResponseType(typeof(AtualizarPetResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaErros), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaErros), StatusCodes.Status404NotFound)]
    public IActionResult AtualizarPet([FromRoute] Guid Id, [FromBody] AtualizarPetRequisicao requisicao)
    {
        var resposta = new AtualizarPetUseCase().Execute(Id, requisicao);

        return Ok(resposta);
    }

    [HttpDelete("{Id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeletarPet([FromRoute] Guid Id)
    {
        new DeletarPetUseCase().Execute(Id);

        return NoContent();
    }

}
