using GerenciadroPet.Comunicacao.Requisicoes;
using GerenciadroPet.Comunicacao.Respostas;

namespace GerenciadorPet.aplicacao.UseCases.Pet.CriarPet;

public class CriarPetUseCase
{
    public CriarPetResposta Execute(CriarPetRequisicao requisicao)
    {
        return new CriarPetResposta
        {
            Id = Guid.NewGuid(),
            Nome = requisicao.Nome,
            Aniversario = requisicao.Aniversario,
            TipoPet = requisicao.TipoPet    
        };
    }
}
