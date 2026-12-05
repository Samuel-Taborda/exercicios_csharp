using System;

class Param
{
    static void Main()
    {
        Console.WriteLine("Digite dois numeros");
        int n1=int.Parse(Console.ReadLine());
        int n2=int.Parse(Console.ReadLine());
        soma(n2);

    }
    static void soma(params int[]n)
    {
        if (n.Length == 0)
        {
            Console.WriteLine("Não tem como fazer a soma");
            return;
        }
        if (n.Length == 1)
        {
            Console.WriteLine("Não tem como fazer a soma");
        }
        else
        {
            int res=n[0] + n[1];
            Console.WriteLine($"A soma dos valores {n[0]} e {n[1]} resulta em {res}");
        } 
    }
}