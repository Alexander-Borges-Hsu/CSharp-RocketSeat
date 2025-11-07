namespace Exercicio2;

public class Program
{
    static void Main()
    {
        Console.Write("Insira seu primeiro nome: ");
        string nome = Console.ReadLine();

        Console.Write("Insira seu sobrenome: ");
        string sobreNome = Console.ReadLine();

        string resultado = $"{nome} {sobreNome}";

        Console.WriteLine(resultado);
    }
}
