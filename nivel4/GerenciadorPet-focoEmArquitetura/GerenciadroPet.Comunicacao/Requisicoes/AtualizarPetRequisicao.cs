using GerenciadroPet.Comunicacao.Enums;

namespace GerenciadroPet.Comunicacao.Requisicoes;

public class AtualizarPetRequisicao
{
    public string Nome { get; set; } = default!;
    public DateTime Aniversario { get; set; }
    public TipoPet TipoPet { get; set; }
}
