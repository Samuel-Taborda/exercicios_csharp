using System;

class typescaste
{
    static void Main()
    {
        Console.WriteLine("Digite um numero");
        float num=(float)Console.ReadLine();
        if (num % 2 == 0)
        {
            Console.WriteLine("O numero digitado é par");
        }
        else
        {
            Console.WriteLine("O numero digitado e impar");
        }

    }
}