using System;
using System.Runtime.Intrinsics;
public class Calculos
{
    public double v1, v2;
    public Calculos(double v1, double v2)
    {
        this.v1=v1;
        this.v2=v2;
    }
    public double Soma()
    {
        return v1+v2;
    }
    public double Subtraçao()
    {
        return v1-v2;
    }
    public double Multiplicaçao()
    {
        return v1*v2;
    }
    public double Divisao()
    {
        return v1/v2;
    }
    public double Exponenciaçao()
    {
        return Math.Pow(v1, v2);
    }
    public double Radiciaçao()
    {
        return Math.Pow(v1,1.0/v2);
    }
}
class Praincipal
{
    static void Main()
    {
        string resp1;   
        do
        {
            Console.Clear();
            Console.WriteLine("Digite os dois valores");
            double n1=Double.Parse(Console.ReadLine());
            double n2=Double.Parse(Console.ReadLine());
            Calculos c= new Calculos(n1, n2);
            Console.WriteLine("Qual operaçao quer fazer?");
            Console.WriteLine("[1]  Soma");
            Console.WriteLine("[2]  Subtração");
            Console.WriteLine("[3]  Multiplicação");
            Console.WriteLine("[4]  Divisão");
            Console.WriteLine("[5]  Exponenciação");
            Console.WriteLine("[6]  Radiciação");
            string resp= Console.ReadLine();
            switch (resp)
            {
                case "1":
                {
                    Console.WriteLine($"A soma entre os dois valores dá {c.Soma()}");
                    break;
                }
                case "2":
                {
                    Console.WriteLine($"A subtração entra os dois valores dá {c.Subtraçao()}");
                    break;
                }
                case "3":
                {
                    Console.WriteLine($"A multiplicaçao entre os dois valores dá {c.Multiplicaçao()}");
                    break;        
                }
                case "4":
                {
                    Console.WriteLine($"A divisão entre os dois valores dá {c.Divisao()}");
                    break;        
                }
                case "5":
                {
                    Console.WriteLine($"A exponenciação entre os dois valores dá {c.Exponenciaçao()}");
                    break;
                }
                case "6":
                {
                    Console.WriteLine($"A radiciação entre os dois valores dá {c.Radiciaçao()}");
                    break;        
                }

            }
            Console.WriteLine("Você quer continuar? S/N");
            resp1 = Console.ReadLine();
        }   
        while ((resp1=="S") || (resp1=="s"));
    }
}