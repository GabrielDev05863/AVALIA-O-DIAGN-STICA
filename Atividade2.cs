using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Bem-vindo ao programa de contagem!");

        Console.Write("Digite o número inicial: ");
        int n1 = int.Parse(Console.ReadLine());

        Console.Write("Digite o número final: ");
        int fim = int.Parse(Console.ReadLine());

        if (n1< fim)
        {
            for (int i = n1; i <= fim; i++)
            {
                Console.WriteLine(i);
            }
        }
        else
        {
            Console.WriteLine("Erro: o número inicial deve ser menor que o final.");
        }
    }
}