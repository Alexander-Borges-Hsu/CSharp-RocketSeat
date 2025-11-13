using GerenciadorLivraria.Comunicacao.Erro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.PegarLivroPorId;
using GerenciadorLivraria.Infraestrutura;

namespace GerenciadorLivraria.Validacao.Livro.PegarLivroPorId;

public abstract class PegarLivroPorIdValidacao
{
    public static PegarLivroPorIdResposta PegarLivroPorId(Guid livroId)
    {
        var db =  new LivrariaDbContext();
        var erro = new Erro().Erros;

        var livro = db.Livros.FirstOrDefault(livro => livro.livroId == livroId);

        if (livro == null)
        {
            erro.Add("Livro não encontrado");
            throw new ErroException(erro);
        }

        PegarLivroPorIdResposta livroResposta = new PegarLivroPorIdResposta
        {
            livroId = livroId,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            Genero = livro.Genero,
            Preco = livro.Preco,
            Estoque = livro.Estoque,
            AtualizadoEm = livro.AtualizadoEm,
            CriadoEm = livro.CriadoEm
        };

        return livroResposta;
    }
}
