namespace Comunicacao.Respostas.Erro;

public class ErroExcecao : Exception
{
    public int TipoErro { get; set; }
    public List<string> Erros { get; set; } = [];
    public ErroExcecao(List<string> erros, int tipoErro) : base("Erro de validação")
    {
        TipoErro = tipoErro;
        Erros = erros;
    }
}
