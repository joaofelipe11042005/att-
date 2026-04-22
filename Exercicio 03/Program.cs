using System;

class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
    public int Quantidade { get; private set; }

    public Produto(string nome, double preco, int quantidadeInicial)
    {
        Nome = nome;
        Preco = preco;
        Quantidade = quantidadeInicial;
    }

    public void AdicionarEstoque(int quantidade)
    {
        if (quantidade > 0)
        {
            Quantidade += quantidade;
            Console.WriteLine($"{quantidade} unidades adicionadas ao estoque.");
        }
        else
        {
            Console.WriteLine("A quantidade a ser adicionada deve ser positiva.");
        }
    }

    public void RemoverEstoque(int quantidade)
    {
        if (quantidade > 0 && quantidade <= Quantidade)
        {
            Quantidade -= quantidade;
            Console.WriteLine($"{quantidade} unidades removidas do estoque.");
        }
        else
        {
            Console.WriteLine("Quantidade insuficiente no estoque ou valor inválido.");
        }
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Produto: {Nome}\nPreço: R$ {Preco:F2}\nQuantidade em estoque: {Quantidade}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Digite o nome do produto: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o preço do produto: ");
        double preco = double.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade inicial em estoque: ");
        int quantidade = int.Parse(Console.ReadLine());

        Produto produto = new Produto(nome, preco, quantidade);

        int opcao;
        do
        {
            Console.WriteLine("\nEscolha uma opção:");
            Console.WriteLine("1 - Adicionar Estoque");
            Console.WriteLine("2 - Remover Estoque");
            Console.WriteLine("3 - Exibir Detalhes");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite a quantidade a adicionar: ");
                    int addQtd = int.Parse(Console.ReadLine());
                    produto.AdicionarEstoque(addQtd);
                    break;
                case 2:
                    Console.Write("Digite a quantidade a remover: ");
                    int remQtd = int.Parse(Console.ReadLine());
                    produto.RemoverEstoque(remQtd);
                    break;
                case 3:
                    produto.ExibirDetalhes();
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