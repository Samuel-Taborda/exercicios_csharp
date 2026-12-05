using System;
using System.Collections.Generic;
class Principal
{
    static void Main()
    {
        List<string>carro=new List<string>();
        List<string>carro2=new List<string>();
        carro.Add("Pegeut");
        carro.Add("Honda");
        carro2.AddRange(carro);
        foreach (string n in carro2)
        {
            Console.WriteLine($"Carro: {n}");
        }
        Console.WriteLine($"Carro Pegeut na posiçao {carro.IndexOf("Pegeut")}");


    }
}