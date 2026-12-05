using System;

static public class Jogador
{
    static public bool vivo;
    static public int energia;
    static public string nome;
    static public void inicio(string n)
    {
        nome=n;
        energia=100;
        vivo=true;
    }
    static public void info()
    {
        Console.WriteLine(nome);
        Console.WriteLine(energia);
        Console.WriteLine(vivo);
    }
}
public class Inimigo
{
    public string nome;
    static bool dificil;
    public Inimigo(string n)
    {
        nome=n;
        dificil=false;

    }
    public void info()
    {
        Console.WriteLine(nome);
        Console.WriteLine($"Dificuldade: {dificil}");
    }
    class Principal
    {
        static void Main()
        {
         Console.WriteLine("Digite o nome do jogador");
         Jogador.inicio(Console.ReadLine());
         Jogador.info();
         Console.WriteLine("Digite o nome do inimigo");
         Inimigo i1= new Inimigo(Console.ReadLine());
         Inimigo i2= new Inimigo("Roger");
         i1.info();
         i2.info();
         Inimigo.dificil=true;
         i1.info();
         i2.info();
        }
    }
}