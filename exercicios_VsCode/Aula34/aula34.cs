using System;
public class Veiculo
{
    public bool ligado;
    public int rodas;
    public Veiculo()
    {
        rodas=4;
        ligado=false;
    }
}
public class Carro:Veiculo
{
    public int velMax;
    public string modelo;
    public Carro(string modelo, int velMax)
    {
        this.velMax=velMax;
        this.modelo=modelo;
        ligado=true;
        rodas=4;
    }
    public void Info()
    {
        Console.WriteLine(velMax);
        Console.WriteLine(modelo);
        Console.WriteLine(ligado);
        Console.WriteLine(rodas);
    }
    
}
public class Carroforte:Carro
{
    public bool blindagem;
    public int municao;
    public Carroforte(bool blindagem, int municao): base("Carro forte", 200)
    {
        this.blindagem=blindagem;
        if (municao<0)
        {
            this.municao=0;
        }
        else
        {
            this.municao=municao;
        }
    }
    public void Infof()
    {
        Console.WriteLine(velMax);
        Console.WriteLine(modelo);
        Console.WriteLine(ligado);
        Console.WriteLine(rodas);
        Console.WriteLine(blindagem);
        Console.WriteLine(municao);
    }
}
class Principal
{
    static void Main()
    {
        Carro c1= new Carro("Pegeut", 140);
        c1.Info();
        Carroforte cf=new Carroforte(true, 200);
        cf.Infof();
    }
}