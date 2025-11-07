namespace Exercicio6;

public class Program
{
    static void Main()
    {
        string opcao = "0";
        string[] opcoes = ["1", "2", "3", "4"];

        object exibicao = null;
        string complemento = "";

        while(!opcoes.Contains(opcao))
        {
            Console.Write("Escolha uma opção para mostrar a data ou horário atual. \n1 para Formato completo.\n2 para data no formado dd/mm/aaaa.\n3 para a hora no formato de 24 horas.\n4 para data com mês por extenso.\nInsira uma opção: ");
            opcao = Console.ReadLine();
            
            if(!opcoes.Contains(opcao))
            {
                Console.WriteLine("\nERRO: INSIRA UMA OPÇÃO VÁLIDA.\n");
            }
        }

        switch (opcao)
        {
            case "1":
                complemento = DateTime.Now.DayOfWeek.ToString();
                exibicao = DateTime.Now;
                break;
            case "2":
                exibicao = DateTime.Now.ToString("dd/MM/yyyy");
                break;
            case "3":
                exibicao = DateTime.Now.TimeOfDay;
                break;
            case "4":
                exibicao = DateTime.Now.ToString("dd/MMMM/yyyy");
                break;
        }



        Console.WriteLine($"\n{complemento} {exibicao}");

    }
}
