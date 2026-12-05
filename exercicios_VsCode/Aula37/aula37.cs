using System;
public class Veiculo
{
    public int velmax;
    protected bool ligado;
    public Veiculo(int velmax)
    {
        this.velmax=velmax;
        if (velmax <= 0)
        {
            ligado = false;
        }
        else
        {
            ligado = true;
        }
    }
    public string getLigado()
    {
        return (ligado ? "Sim" : "Nao");
    }
}
public class Carro:Veiculo
{
    public string nome;
    public Carro(string nome, int velmax):base(velmax)
    {
        this.nome=nome;
        ligado=false;
    }
}
class Principal
{
    static void Main()
    {
        Console.WriteLine("Digite o nome do carro");
        string n = Console.ReadLine();
        Console.WriteLine("Digite a velocidade maxima do carro");
        int v =int.Parse(Console.ReadLine());
        Carro c1 = new Carro(n,v);
        Console.WriteLine($"O carro esta ligado?: {c1.getLigado()}");
    }
}