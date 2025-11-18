using System.Text.Json.Serialization;

namespace Comunicacao.Requisicoes.Tarefa.CriarTarefa;

public class CriarTarefaRequisicao
{
    [JsonIgnore]
    public Guid Id { get; set; }
    public string Nome { get; set; } = default!;
    public string ? Descricao { get; set; }
    public Prioridade Prioridade { get; set; }
    public DateTime DataFim { get; set; }
    public Status Status { get; set; }
}
