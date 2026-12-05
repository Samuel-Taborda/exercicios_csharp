using System;
using System.ComponentModel;
public class Jogador
{
    private string nome;
    private int energia;
    public string getNome()
    {
        return nome;
    }
    public void setNome(string nome)
    {
        this.nome=nome;
    }
    public int getEnergia()
    {
        return energia;
    }
    public void setEnergia(int energia)
    {
        if (energia < 0)
        {
            if (this.energia+energia<0)
            {
                this.energia=0;    
            }
            else
            {
                this.energia+=energia;
            }
        }
        else
        {
            if (this.energia+energia>100)
            {
                this.energia=100;
            }
            else
            {
                this.energia+=energia;
            }
        }
    }
}
static class Principal
{
    static void Main()
    {
        Jogador j1 = new Jogador();
        j1.setNome("Roger");
        Console.WriteLine($"O nome do jogador 1 é {j1.getNome()}");
        j1.setEnergia(+150);
        Console.WriteLine($"A energia do jogador 1 é {j1.getEnergia()}");
    }
}