namespace Exercicio4;

public class Program
{
    static void Main()
    {
        List<string> palavras = [];
        int somaTudo = 0;
        int somaUtil = 0;
        int somaInutil = 0;


        for (int i = 0; i < 1000; i++)
        {
            Console.Write("Insira uma palavra. (insira 0 para encerrar o programa): ");
            string conteudo = Console.ReadLine();

            if(conteudo == "0")
            {
                break;
            }

            palavras.Add(conteudo);
            somaTudo += conteudo.Length;

            somaUtil += conteudo.Trim().Length;
        }


        somaInutil = somaTudo - somaUtil;

        Console.WriteLine($"A quantidade caractéres totais inseridos é {somaTudo}");
        Console.WriteLine($"A quantidade de caractéres totais inseridos sem contar os espaços antes ou depois é {somaUtil}");
        Console.WriteLine($"A quantidade de espaços em brancos inseridos antes ou depois é {somaInutil}");

    }
}
