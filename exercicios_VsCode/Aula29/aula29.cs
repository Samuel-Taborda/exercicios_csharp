using System;

public class Celular
{
    public string modelo;
    public int bateria;
    public Celular(string m)
    {
        modelo=m;
    }
}
class Principal()
{
    static void Main()
    {
        Console.WriteLine("Digite o modelo do celular");
        Celular c = new Celular(Console.ReadLine());
        Console.WriteLine("Digite a bateria do celular");
        c.bateria = int.Parse(Console.ReadLine());
        Console.WriteLine($"Modelo: {c.modelo}");
        Console.WriteLine($"Bateria: {c.bateria}%");        
    }
}