using GerenciadorLivraria.Comunicacao.Erro;
using GerenciadorLivraria.Comunicacao.Requisicoes.Livro.CriarLivro;
using GerenciadorLivraria.Entidades;
using GerenciadorLivraria.Infraestrutura;
using GerenciadorLivraria.Modelos.Livro;

namespace GerenciadorLivraria.Validacao.Livro.CriarLivro;

public abstract class CriarLivroValidacao
{
    public static EntidadeLivro Validar(CriarLivroRequisicao requisicao)
    {
        var db = new LivrariaDbContext();
        var erroContext = new Erro().Erros;
        string[] generosLivro = ["ficção", "romance", "mistério", "terror", "aventura"];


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
        if(requisicao.Autor.Length < 3 || requisicao.Autor.Length > 119)
        {
            erroContext.Add("O nome do autor deve ter entre 2 e 120 caractéres");
        }
        if (!generoPermitido)
        {
            erroContext.Add("Gênero inválido, são permitido -> ficção, romance, mistério, terror, aventura");
        }
        if(requisicao.Preco < 0)
        {
            erroContext.Add("O preço informado deve ser maior que 0");
        }
        if(requisicao.Estoque < 0)
        {
            erroContext.Add("A quantidade em estoque informada deve ser maior que 0");
        }
        if (erroContext.Any())
        {
            throw new ErroException(erroContext);
        }

        var livro = new EntidadeLivro
        {
            Titulo = requisicao.Titulo.Trim(),
            Autor = requisicao.Autor.Trim(),
            Genero = requisicao.Genero.Trim().ToLower(),
            Preco = requisicao.Preco,
            Estoque = requisicao.Estoque,
            CriadoEm = DateTime.Now.ToString()
        };

        db.Livros.Add(livro);
        db.SaveChanges();

        return livro;
    }
}
