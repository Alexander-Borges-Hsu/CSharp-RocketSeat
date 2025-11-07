namespace Exercicio5;

public class Prograam
{
    static void Main()
    {
        char[] letras = { 'a', 'b',  'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                            'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
                        };

        char[] numeros = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        Console.Write("Insira a placa de um carro: ");
        string placa = Console.ReadLine();

        if (placa.Trim().Length != 7)
        {
            Console.WriteLine("Placa INVÁLIDA");
        }
        else
        {
            char caracter1 = placa[0];
            char caracter2 = placa[1];
            char caracter3 = placa[2];

            if(letras.Contains(caracter1) && letras.Contains(caracter2) && letras.Contains(caracter3))
            {
                char caracter4 = placa[3];
                char caracter5 = placa[4];
                char caracter6 = placa[5];
                char caracter7 = placa[6];
                if (numeros.Contains(caracter4) && numeros.Contains(caracter5) && numeros.Contains(caracter6) && numeros.Contains(caracter7))
                {
                    Console.WriteLine("Placa VÁLIDA");
                }
                else
                {
                    Console.WriteLine("Placa INVÁLIDA");
                }
            }
            else
            {
                Console.WriteLine("Placa INVÁLIDA");
            }
        }

    }
}
