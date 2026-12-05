using System;
using System.Runtime.InteropServices;
delegate int Op (params int[]n);
class Mat
{
    public static int soma(params int []n)
    {
        int res=0;
        for (int i=0;i<n.Length;i++)
        {
            res+=n[i];
        }
        return res;   
    }
    public static int multiplicacao(params int[]n)
    {
        int res=1;
        for (int i=0;i < n.Length;i++)
        {
            res *= n[i];
        }
        return res;
    }
}
class Principal
{
    static void Main()
    {
        Op d=new Op(Mat.soma);
        Console.WriteLine(d(1,2,3));
        d=new Op(Mat.multiplicacao);
        Console.WriteLine(d(3,4,5));
        
    }
}