using System;
struct Veiculo
{
    public string cor;
    public int roda;
    public void Info()
    {
        Console.WriteLine($"Seu carro é {this.cor}");
        Console.WriteLine($"Seu veiculo tem {this.roda} rodas");
    }
}
class Principal
{
    static void Main()
    {
        Veiculo[] v = new Veiculo[3];
        v[0].cor="Amarelo";
        v[0].roda=2;
        v[1].cor="azul";
        v[1].roda=4;
        v[2].cor="Vermelho";
        v[2].roda=4;
        for (int i=0;i < v.Length;i++)
        {
            v[i].Info();
        }
    }
}