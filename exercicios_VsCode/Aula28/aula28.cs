using System;

public class Celular
{
    public int bateria;
    public string modelo;
}
class Principal
{
    static void Main()
    {
        Celular c = new Celular();
        Console.WriteLine("Digite o Modelo do celular");
        c.modelo=Console.ReadLine();
        Console.WriteLine("Digite a bateria atual");
        c.bateria=int.Parse(Console.ReadLine());
        Console.WriteLine($"Modelo do celular:\t{c.modelo}");
        Console.WriteLine($"Bateria:\t{c.bateria}%");
    }
}