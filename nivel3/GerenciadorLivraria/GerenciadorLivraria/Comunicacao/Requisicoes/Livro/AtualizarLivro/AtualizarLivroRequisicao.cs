namespace GerenciadorLivraria.Comunicacao.Requisicoes.Livro.AtualizarLivro;

using GerenciadorLivraria.Modelos.Livro;
using System.Text.Json.Serialization;

public class AtualizarLivroRequisicao : Livro
{
    public string? CriadoEm { get; set; } = string.Empty;

    [JsonIgnore]
    public string? AtualizadoEm { get; set; } = DateTime.Now.ToString();
}
