using System;
struct Soma
{
    public int n1;
    public int n2;
    public Soma(int n1, int n2)
    {
        this.n1=n1;
        this.n2=n2;
    }
    public int Somar()
    {
        return n1+n2;
    }
}
class Principal
{
    static void Main()
    {
        Console.WriteLine("Digite um valor");
        int n1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite outro valor");
        int n2 = int.Parse(Console.ReadLine());
        Soma s = new Soma(n1,n2);
        Console.WriteLine($"A soma dos dois valores dá {s.Somar()}");
    }

}