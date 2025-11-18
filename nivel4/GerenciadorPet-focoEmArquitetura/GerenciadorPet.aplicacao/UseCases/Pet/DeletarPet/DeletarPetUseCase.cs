using GerenciadroPet.Comunicacao.Enums;
using GerenciadroPet.Comunicacao.Respostas;

namespace GerenciadorPet.aplicacao.UseCases.Pet.DeletarPet;

public class DeletarPetUseCase
{
    public void Execute(Guid Id)
    {
        List<CriarPetResposta> TodosPets =
            [
                new CriarPetResposta
                {
                    Id =  new Guid("be1e482e-9459-46fb-b867-953c94006487"),
                    Nome = "Thor",
                    Aniversario = new DateTime(2020, 5, 12),
                    TipoPet = TipoPet.Cachorro
                },
                new CriarPetResposta
                {
                    Id = new Guid( "bdf8e8cc-8c29-40b5-9076-8ba4041b5841"),
                    Nome = "Luna",
                    Aniversario = new DateTime(2021, 8, 3),
                    TipoPet = TipoPet.Gato
                },
                new CriarPetResposta
                {
                    Id = new Guid( "6eafe0eb-ecb3-4e74-9db3-1a3fbf402d90"),
                    Nome = "Rex",
                    Aniversario = new DateTime(2019, 11, 27),
                    TipoPet = TipoPet.Cachorro
                }
            ];

        CriarPetResposta achou = TodosPets.FirstOrDefault(pet => pet.Id == Id) ?? default!;

        if (achou is null)
        {
            throw new Exception("Não encontrou");
        }

    }
}
