using System;

class enumerador
{
    enum contagem1a5{zero,primeiro,segundo,terceiro,quarto,quinto};
    static void Main()
    {
        int prim = (int)contagem1a5.terceiro;
        Console.WriteLine(prim);

    }
}