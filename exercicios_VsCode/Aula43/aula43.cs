using System;
public interface Veiculo
{
    void ligar();
    void desligar();
    int getvel();
}
class Carro:Veiculo
{
    private bool ligado;
    private int vel;
    public Carro()
    {
        ligado=false;
        vel=0;
    }
    public int getvel()
    {
        return vel;
    }
    public void setvel(int vel)
    {
        this.vel=vel;
    }
    public void ligar()
    {
        ligado=true;
    }
    public void desligar()
    {
        ligado=false;
    }
}
class Principal
{
    static void Main()
    {
        Carro c = new Carro();
        c.setvel(200);
        Console.WriteLine($"O carro está á {c.getvel()} por hora");
    }
}