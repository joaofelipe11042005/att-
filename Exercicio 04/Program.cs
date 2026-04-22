using System;

class Lampada
{
    private bool Ligada;

    public void Ligar()
    {
        Ligada = true;
        Console.WriteLine("A lâmpada está ligada.");
    }

    public void Desligar()
    {
        Ligada = false;
        Console.WriteLine("A lâmpada está desligada.");
    }

    public void MostrarEstado()
    {
        string estado = Ligada ? "ligada" : "desligada";
        Console.WriteLine($"A lâmpada está {estado}.");
    }
}

class Program
{
    static void Main()
    {
        Lampada lampada = new Lampada();
        int opcao;

        do
        {
            Console.WriteLine("\nEscolha uma opção:");
            Console.WriteLine("1 - Ligar Lâmpada");
            Console.WriteLine("2 - Desligar Lâmpada");
            Console.WriteLine("3 - Mostrar Estado");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    lampada.Ligar();
                    break;
                case 2:
                    lampada.Desligar();
                    break;
                case 3:
                    lampada.MostrarEstado();
                    break;
                case 0:
                    Console.WriteLine("Saindo do sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        } while (opcao != 0);
    }
}