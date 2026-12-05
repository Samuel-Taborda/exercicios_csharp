using System;
class fat
{
    public static int fatorial(int n)
    {
        int res=n;
        if(res <= 1)
        {
            res=1;
        }
        else
        {
            res=n*fatorial(n-1);
        }
        return res;
    }
}
class Principal
{
    static void Main()
    {
        Console.WriteLine($"{fat.fatorial(5)}");
    }
}