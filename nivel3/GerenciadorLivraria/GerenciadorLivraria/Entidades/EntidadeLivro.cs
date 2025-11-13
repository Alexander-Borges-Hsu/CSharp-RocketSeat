using GerenciadorLivraria.Modelos.Livro;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorLivraria.Entidades;

public class EntidadeLivro : Livro
{
    [Key]
    public Guid? livroId { get; set; } = Guid.NewGuid();
    public string? CriadoEm {  get; set; } = string.Empty;
    public string? AtualizadoEm {  get; set; } = DateTime.Now.ToString();
}
