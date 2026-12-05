using System;
using System.Collections.Generic;
class Principal
{
    static void Main()
    {
        Queue<string> v=new Queue<string>();
        v.Enqueue("Moto");
        v.Enqueue("Carro");
        //v.Contain() fala se um item existe na lista
        //v.Clear() limpa a lista
        //v.Dequeue() devolve o primeiro item da fila e tira ele depois
        //v.Enqueue() Adiciona um item ao primeiro lugar da fila
        //v.Count Devolve A quantidade de iten que tem na fila
        while (v.Count > 0)
        {
            Console.WriteLine(v.Dequeue);
        }
    }
}