using System;
class Galinha
{
    private string nomeGalinha;
    private int numeroovo;

    public Galinha(string Galinha)
    {
        nomeGalinha=Galinha;
        numeroovo=0;
    }
    public Ovo botar()
    {
        numeroovo++;
        return new Ovo(this.numeroovo, nomeGalinha);
    }
}
class Ovo
{
    public Ovo(int numovo,string nomeG)
    {
        Console.WriteLine($"A galinha {nomeG} botou o ovo de numero {numovo}");
    }
}
class Principal
{
    static void Main()
    {
        Galinha g1 = new Galinha("Roberta");
        g1.botar();
        g1.botar();
        Galinha g2 = new Galinha("Pedro");
        g2.botar();
    }
}