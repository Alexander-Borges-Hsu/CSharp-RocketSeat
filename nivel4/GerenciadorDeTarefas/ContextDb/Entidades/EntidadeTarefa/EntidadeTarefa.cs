using Comunicacao.Requisicoes.Tarefa.CriarTarefa;

namespace ContextDb.Entidades.EntidadeTarefa;

public class EntidadeTarefa
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = default!;
    public string? Descricao { get; set; }
    public Prioridade Prioridade { get; set; }
    public string DataFim { get; set; } = default!;
    public Status Status { get; set; }
    public string DataInicio { get; set; } = default!;
}
