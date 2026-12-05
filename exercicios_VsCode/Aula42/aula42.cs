using System;
public class Veiculo
{
    private int[] velMax= new int [5] {10,20,30,40,50};
    public int this[int i]
    {
        get
        {
            return velMax[i];
        }
        set
        {
            if (value < 0)
            {
                velMax[i]=0;
            }
            else if (value > 300)
            {
                velMax[i]=300;
            }
            else
            {
                velMax[i]=value;
            }
        }
    }


}
class Principal
{
    static void Main()
    {
        Veiculo v1=new Veiculo();
        v1[0]=400;
        Console.WriteLine($"A velocidade maxima do veiculo é {v1[2]}");
    }
}