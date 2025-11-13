using GerenciadorLivraria.Comunicacao.Erro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.PegarLivroPorId;
using GerenciadorLivraria.Infraestrutura;

namespace GerenciadorLivraria.Validacao.Livro.DeletarLivro;

public abstract class DeletarLivroValidacao
{
    public static void DeletarLivro(Guid livroId)
    {
        var db = new LivrariaDbContext();
        var erro = new Erro().Erros;

        var livro = db.Livros.FirstOrDefault(livro => livro.livroId == livroId);

        if (livro == null)
        {
            erro.Add("Livro não encontrado");
            throw new ErroException(erro);
        }

        db.Livros.Remove(livro);
        db.SaveChanges();
    }
}
