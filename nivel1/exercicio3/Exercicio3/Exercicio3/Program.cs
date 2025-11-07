namespace Exercicio3;

public class Program
{
    static void Main()
    {
        Console.Write("Insira um primeiro valor: ");
        double valor1 = double.Parse(Console.ReadLine());

        Console.Write("Insira um segundo valor: ");
        double valor2 = double.Parse(Console.ReadLine());

        double[] valores = { valor1, valor2 };

        string print = "";
        double print2 = 0;

        for(int i = 0; i < 5; i++)
        {
            switch (i)
            {
                case 0: 
                    print = "soma"; 
                    print2 = valores[0] + valores[1];
                    break;
                case 1: 
                    print = "subtração";
                    print2 = valores[0] - valores[1];
                    break;
                case 2:
                    print = "multiplicação";
                    print2 = valores[0] * valores[1];
                    break;
                case 3:
                    if (valores[1] == 0)
                    {
                        Console.WriteLine("Divisões por 0 resulta em indefinido");
                        continue;
                    }
                    print = "divisão"; 
                    print2 = valores[0] / valores[1];
                    break;
                case 4:
                    print = "média"; 
                    print2 = (valores[0] + valores[1]) / valores.Length;
                    break;
            }         
            
             Console.WriteLine($"O resultado da {print} desses valores é {print2}");
        }

    }
}
