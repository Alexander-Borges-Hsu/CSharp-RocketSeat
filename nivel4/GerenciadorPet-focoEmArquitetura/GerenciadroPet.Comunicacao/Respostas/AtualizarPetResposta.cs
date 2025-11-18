using GerenciadroPet.Comunicacao.Enums;

namespace GerenciadroPet.Comunicacao.Respostas;

public class AtualizarPetResposta
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = default!;
    public DateTime Aniversario { get; set; }
    public TipoPet TipoPet { get; set; }
}
