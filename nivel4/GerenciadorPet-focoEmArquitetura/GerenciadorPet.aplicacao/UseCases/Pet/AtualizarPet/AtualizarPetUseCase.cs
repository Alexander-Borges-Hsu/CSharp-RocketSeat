using GerenciadroPet.Comunicacao.Requisicoes;
using GerenciadroPet.Comunicacao.Respostas;

namespace GerenciadorPet.aplicacao.UseCases.Pet.AtualizarPet;

public class AtualizarPetUseCase
{
    public AtualizarPetResposta Execute(Guid Id, AtualizarPetRequisicao requisicao)
    {
        return new AtualizarPetResposta
        {
            Id = Id,
            Nome = requisicao.Nome,
            Aniversario = requisicao.Aniversario,
            TipoPet = requisicao.TipoPet
        };
    }
}
