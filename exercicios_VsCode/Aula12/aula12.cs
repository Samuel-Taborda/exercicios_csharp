using System;

class Se
{
    static void Main()
    {
        int i;
        double[] n= new double [5];
        string[] nome= new string[5];
        for (i=0;i < 5; i++)
        {
            Console.WriteLine($"Digite a {i+1} nota");
            n[i] = double.Parse(Console.ReadLine());
            Console.WriteLine("Qual nome do aluno");
            nome[i]=Console.ReadLine();
        }
        for (i = 0; i < 5; i++)
        {
            if (n[i] > 5)
            {
                Console.WriteLine($"{nome[i]} foi aprovado");
            }
            else
            {
                Console.WriteLine($"{nome[i]} foi reprovado");
            }    
        }
    }
}