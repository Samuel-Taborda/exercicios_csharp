using System;

class Soma
{
    static void Main()
    {
        Console.WriteLine("Digite dois valores");
        int n1 = int.Parse(Console.ReadLine());
        int n2 = int.Parse(Console.ReadLine());
        Console.WriteLine($"A soma de {n1} e {n2} resulta em {soma(n1,n2)}");
    }
    static int soma(int n1,int n2)
    {
        return (n1 + n2);
    }
}