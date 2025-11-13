using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GerenciadorLivraria.Comunicacao.Erro;

public class ErroException : Exception
{
    public int? TipoErro {  get; set; }
    public List<string> Erros { get; set; } = [];
    public ErroException(List<string> erros, int? tipoErro = null) : base("Erro de validação")
    {
        TipoErro = tipoErro;
        Erros = erros;
    }
}
