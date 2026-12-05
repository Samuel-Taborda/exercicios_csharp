using System;
using System.Runtime.CompilerServices;
class Calc
{
    public int soma(params int[]n)
    {
        int s=0;
        for(int i=0;i<n.Length;i++)
        {
            s+=n[i];
        }
        return s;
    }
    public double soma(params double[]n)
    {
        double s=0;
        for (int i=0;i<n.Length;i++)
        {
           s+=n[i]; 
        }
        return s;
    }
}
class Principal
{
    static void Main()
    {
        Calc c = new Calc();
        Console.WriteLine($"{c.soma(20.3,90,40.5)}");
    }
}