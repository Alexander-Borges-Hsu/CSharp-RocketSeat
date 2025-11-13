using GerenciadorLivraria.Comunicacao.Erro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.AtualizarLivro;
using GerenciadorLivraria.Entidades;
using GerenciadorLivraria.Infraestrutura;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GerenciadorLivraria.Validacao.Livro.AtualizarLivro;

public abstract class AtualizarLivroValidacao
{
    public static void AtualizarLivro(Guid livroId, AtualizarLivroRequisicao requisicao)
    {
        var db = new LivrariaDbContext();
        var erroContext = new Erro().Erros;
        string[] generosLivro = ["ficção", "romance", "mistério", "terror", "aventura"];

        var livroEncontrado = db.Livros.FirstOrDefault(livro => livro.livroId == livroId);

        if (livroEncontrado == null)
        {
            erroContext.Add("Livro não encontrado");
            throw new ErroException(erroContext, 404);
        }

        bool tituloEmUso = db.Livros.Any(livro => livro.Titulo.Trim().ToLower() == requisicao.Titulo.Trim().ToLower());
        bool autorEmUso = db.Livros.Any(livro => livro.Autor.Trim().ToLower() == requisicao.Autor.Trim().ToLower());
        bool generoPermitido = generosLivro.Contains(requisicao.Genero.Trim().ToLower());

        if (tituloEmUso)
        {
            erroContext.Add("Título já inserido");
        }
        if (requisicao.Titulo.Length < 3 || requisicao.Titulo.Length > 119)
        {
            erroContext.Add("O titulo deve ter entre 2 e 120 caractéres");
        }
        if (autorEmUso)
        {
            erroContext.Add("Autor já inserido");
        }
        if (requisicao.Autor.Length < 3 || requisicao.Autor.Length > 119)
        {
            erroContext.Add("O nome do autor deve ter entre 2 e 120 caractéres");
        }
        if (!generoPermitido)
        {
            erroContext.Add("Gênero inválido, são permitido -> ficção, romance, mistério, terror, aventura");
        }
        if (requisicao.Preco < 0)
        {
            erroContext.Add("O preço informado deve ser maior que 0");
        }
        if (requisicao.Estoque < 0)
        {
            erroContext.Add("A quantidade em estoque informada deve ser maior que 0");
        }
        if (erroContext.Any())
        {
            throw new ErroException(erroContext, 400);
        }


        livroEncontrado.Titulo = requisicao.Titulo.Trim();
        livroEncontrado.Autor = requisicao.Autor.Trim();
        livroEncontrado.Genero = requisicao.Genero.Trim().ToLower();
        livroEncontrado.Preco = requisicao.Preco;
        livroEncontrado.Estoque = requisicao.Estoque;
        livroEncontrado.CriadoEm = requisicao.CriadoEm;
        livroEncontrado.AtualizadoEm = DateTime.Now.ToString();

        db.SaveChanges();

    }
}
