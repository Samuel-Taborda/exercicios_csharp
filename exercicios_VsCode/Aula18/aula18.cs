using System;

class Matrizes
{
    static void Main()
    {
        int[,] n= new int[4,4];
        int l,c;
        for (l = 0; l < 4; l++)
        {
            for (c = 0; c < 4; c++)
            {
                n[l,c]=1;
                Console.Write($"{n[l,c]}, \t");
            }
            Console.WriteLine();
        }
    }
}