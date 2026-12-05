using System;

class leia
{
    static void Main()
    {
        Console.WriteLine("Digite seu nome");
        string nome = Console.ReadLine();
        Console.WriteLine("Digite sua idade");
        int num = int.Parse(Console.ReadLine());
        if (num % 2 == 0)
        {
            Console.Write($"{nome},a sua idade é par.");
        }
        else
        {
            Console.Write($"{nome},a sua idade é ímpar.");
        }
        if (num >= 18)
        {
            Console.WriteLine(" Você é maior de idade");
        }
        else
        {
            Console.WriteLine(" Você é menor de idade");
        }
    }
}