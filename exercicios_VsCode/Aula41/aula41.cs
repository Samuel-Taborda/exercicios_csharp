using System;
public class Veiculo
{
    private int velMax;
    public Veiculo()
    {
        velMax=30;
    }
    public int vm
    {
        get
        {
            return velMax;
        }
        set
        {
            if (value < 0)
            {
                velMax=0;
            }
            else if (value > 300)
            {
                velMax=300;
            }
            else
            {
                velMax=value;
            }
        }
    }


}
class Principal
{
    static void Main()
    {
        Veiculo v1=new Veiculo();
        v1.vm=400;
        Console.WriteLine($"A velocidade maxima do veiculo é {v1.vm}");
    }
}