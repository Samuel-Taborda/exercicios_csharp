using System;

class Principal
{
    static void Main()
    {
        string produto="Merda";
        double valorcompra=6.00;
        float lucro=0.1f;
        double valordevenda;
        valordevenda = valorcompra + (valorcompra*lucro);
        Console.WriteLine($"Produto..........{produto,15}");
        Console.WriteLine($"Valor de compra..{valorcompra,15:c}");
        Console.WriteLine($"Lucro que quer...{lucro,15:p}");
        Console.WriteLine($"Valor vendido...{valordevenda,15:c}");
    }
}