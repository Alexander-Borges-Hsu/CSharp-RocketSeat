namespace GerenciadorLivraria.Validacao.Livro.PegarLivros;

using GerenciadorLivraria.Entidades;
using GerenciadorLivraria.Infraestrutura;
using GerenciadorLivraria.Modelos.Livro;

public abstract class PegarLivrosValidacao
{
    public static List<EntidadeLivro> PegarLivros()
    {
        var db = new LivrariaDbContext();

        List<EntidadeLivro> livros = db.Livros.ToList();

        return livros;
    }
}
