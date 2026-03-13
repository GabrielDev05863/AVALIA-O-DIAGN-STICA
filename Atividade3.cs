using System;

class Program
{
    static void Main()
    {

        Console.writeLine("Bem-vindo ao programa de maior número!");
        int[] numeros = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Digite um número: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        int maior = numeros[0];

        for (int i = 1; i < 10; i++)
        {
            if (numeros[i] > maior)
            {
                maior = numeros[i];
            }
        }

        Console.WriteLine("Maior número digitado: " + maior);
    }
}