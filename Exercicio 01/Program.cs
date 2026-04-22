using System;

class Aluno
{
    public string RA { get; set; }
    public string Nome { get; set; }
    public double NotaProva { get; set; }
    public double NotaTrabalho { get; set; }
    public double NotaFinal { get; private set; }

    public void ReceberDados()
    {
        Console.Write("Digite o RA: ");
        RA = Console.ReadLine();

        Console.Write("Digite o Nome: ");
        Nome = Console.ReadLine();

        Console.Write("Digite a Nota da Prova: ");
        NotaProva = double.Parse(Console.ReadLine());

        Console.Write("Digite a Nota do Trabalho: ");
        NotaTrabalho = double.Parse(Console.ReadLine());
    }

    public void CalcularMedia()
    {
        NotaFinal = (NotaProva + NotaTrabalho) / 2;
    }

    public bool CalcularNotaFinal()
    {
        if (NotaFinal >= 6.0)
        {
            Console.WriteLine("Aluno aprovado!");
            return true;
        }
        else
        {
            double notaNecessaria = 12 - NotaFinal;
            Console.WriteLine($"Aluno em prova final. Necessita de {notaNecessaria:F2} pontos.");
            return false;
        }
    }

    public void ImprimirNotaFinal()
    {
        Console.WriteLine($"Nota Final do aluno {Nome} ({RA}): {NotaFinal:F2}");
    }
}

class Program
{
    static void Main()
    {
        Aluno aluno = new Aluno();
        aluno.ReceberDados();
        aluno.CalcularMedia();
        aluno.ImprimirNotaFinal();
        aluno.CalcularNotaFinal();
    }
}

