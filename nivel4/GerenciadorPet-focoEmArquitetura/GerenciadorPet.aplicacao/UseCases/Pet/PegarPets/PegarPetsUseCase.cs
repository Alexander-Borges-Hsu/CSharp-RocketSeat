using GerenciadroPet.Comunicacao.Enums;
using GerenciadroPet.Comunicacao.Requisicoes;
using GerenciadroPet.Comunicacao.Respostas;

namespace GerenciadorPet.aplicacao.UseCases.Pet.PegarPets;

public class PegarPetsUseCase
{
    public PegarPetsResposta Execute()
    {
        return new PegarPetsResposta
        {
            TodosPets =
            [
                new CriarPetResposta
                {
                    Id = Guid.NewGuid(),
                    Nome = "Thor",
                    Aniversario = new DateTime(2020, 5, 12),
                    TipoPet = TipoPet.Cachorro
                },
                new CriarPetResposta
                {
                    Id = Guid.NewGuid(),
                    Nome = "Luna",
                    Aniversario = new DateTime(2021, 8, 3),
                    TipoPet = TipoPet.Gato
                },
                new CriarPetResposta
                {
                    Id = Guid.NewGuid(),
                    Nome = "Rex",
                    Aniversario = new DateTime(2019, 11, 27),
                    TipoPet = TipoPet.Cachorro
                }
            ]
        };
    }
}
