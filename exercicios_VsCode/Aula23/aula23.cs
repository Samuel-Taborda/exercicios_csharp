using System;

class Arrays
{
     static void Main()
    {
        // Jeito de achar o indice do valor procurado, o vetor precisa estar em ordem crescente
        int[] n= new int [3]{33,44,55};
        int [] n1= new int[3];
        int[] n2= new int[4]{0,0,0,0};
        int procurado= 44;
        int achado = Array.BinarySearch(n,procurado);
        Console.WriteLine($"O numero {procurado} está no indice {achado}");
        Console.WriteLine("---------------------------------------------------");

        // Copiar uma Array/Vetor e passar para outro
        Array.Copy(n,n1,n.Length);
        foreach (int c in n1)
        {
            Console.WriteLine($"{c}");
        }
        Console.WriteLine("---------------------------------------------------");

        // Copiar de um ponto especifico, cuidado pois a variavel que vai receber precisa 
        //ter o numero que voce quer começar mais a quantidade de variaveis que tem o outro vetor.
        n.CopyTo(n2,1);
        foreach (int c in n2)
        {
            Console.WriteLine($"{c}");
        }
        Console.WriteLine("---------------------------------------------------");

        //Conseguir a quantidade de indices igual o length sozinho, so que server pra quando os numeros sao enormes
        long qtdeElementosVetor = n.GetLongLength(0);
        Console.WriteLine($"Quantidade de elementos no vetor é {qtdeElementosVetor}");
        Console.WriteLine("---------------------------------------------------");

        //Conseguir o menor indice do vetor
        int MenorIndiceseforVetor= n.GetLowerBound(0);
        //  int MenorIndiceseforMatriz=n.GetLowerBound(1);
        Console.WriteLine($"O menor indice do vetor n é {MenorIndiceseforVetor}");

        //Conseguir o maior indice do vetor
        int MaiorIndiceseforVetor= n.GetUpperBound(0);
        //  int MaiorIndiceseforMatriz= n.GetUpperBound(1);
        Console.WriteLine($"O maior indice do vetor n é {MaiorIndiceseforVetor}");
        Console.WriteLine("---------------------------------------------------");

        //Conseguir o valor de um numero no vetor a partir do indice
        int num=Convert.ToInt32(n.GetValue(2));
        // se for matriz:  int numM=int.Parse(n.GetValue(1,1));
        Console.WriteLine($"O valor que está no indice 2 do vetor n é {num}");
        Console.WriteLine("---------------------------------------------------");

        //Conseguir o indice do valor que voce quer dentro do vetor ele informa o primeiro indice que o numero for encontrado,
        //ele é mais lento que o BinarySearch
        // mais pode ser feito mesmo o vetor estando desorganizado
        int pos=Array.IndexOf(n,33);
        Console.WriteLine($"A Primeira vez que o numero 33 aparece no vetor n é na posiçao {pos}");
        Console.WriteLine("---------------------------------------------------");

        //Mesma coisa do IndexOf só que esse fala o ultimo indice do numero desejado encontrado
        int posi = Array.LastIndexOf(n,33);
        Console.WriteLine($"A ultima vez que o numero 33 aparece no vetor n é na posiçao {posi}");
        Console.WriteLine("---------------------------------------------------");

        //Inverte a ordem dos elementos dentro do vetor
        Array.Reverse(n);
        foreach (int c in n)
        {
            Console.WriteLine(c);
        }
        Array.Reverse(n);
        Console.WriteLine("---------------------------------------------------");

        //Jeito de voce colocar um valor dentro do vator, primeiro voce indica o numero e depois o idice
        n.SetValue(33,1);
        Console.WriteLine($"o valor na posiçao 1 é {n[1]}");
        n.SetValue(44,1);
        Console.WriteLine("---------------------------------------------------");

        //Ordenar o vetor em ordem crescente
        Array.Sort(n);
        Console.WriteLine("---------------------------------------------------");

        //Conseguir o vetor em ordem descrecente 
        Array.Sort(n);
        Array.Reverse(n);

        //Conseguir Numeros Aleatorios com o Ra,dom
        Random cont= new Random();
        int i = cont.Next(10);
        Console.WriteLine(i);
    }
}