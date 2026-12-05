using System;
class Area
{
    public static double Quad(double bas, double alt)
    {
        if (bas==0 || alt==0)
        {
            throw new Exception("Base ou altura nao podem ser igual a zero");
        }
        return bas*alt;
    }
}
class Principal
{
    static void Main()
    {
        string resp;
        do
        {
            double area=0;
            try
            {  
                Console.WriteLine("Digite o valor da base e da altura do quadrado:");
                double b =double.Parse(Console.ReadLine());
                double a =double.Parse(Console.ReadLine());
                area=Area.Quad(b,a);
                Console.WriteLine($"A area do quadrado é {area}");
            }
                catch(Exception e)
            {
                Console.WriteLine($"ERRO: {e.Message}");
            }
            finally
            {
                Console.WriteLine("Quer tentar denovo?");
                resp=Console.ReadLine();
            }
        }while(resp=="s" || resp=="S");
    }
}