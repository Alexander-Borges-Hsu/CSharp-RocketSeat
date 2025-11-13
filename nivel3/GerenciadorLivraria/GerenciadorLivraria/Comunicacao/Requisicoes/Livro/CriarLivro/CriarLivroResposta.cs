namespace GerenciadorLivraria.Comunicacao.Requisicoes.Livro.CriarLivro;

public sealed class CriarLivroResposta
{
    public Guid? Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int Estoque { get; set; }
}
