using System;
public abstract class Veiculo
{
    protected int velMax;
    protected int velAtual;
    protected bool ligado;
    public Veiculo(int velMax)
    {
        this.velMax=velMax;
        ligado = false;
    }
    abstract public void aceleracao(int km);
    public int getvelAtual()
    {
        return velAtual;
    }
}
public class Carro:Veiculo
{
    int rodas;
    public Carro(int rodas, int velMax):base(velMax)
    {
        this.rodas=rodas;
    }
    override public void aceleracao(int km)
    {
        velAtual+=km;
    }
}
class Principal
{
    static void Main()
    {
        Carro c1 = new Carro(4, 200);
        c1.aceleracao(90);
        Console.WriteLine(c1.getvelAtual());
    }
}