class Pedido : IPagavel
{
    public Usuario Cliente { get; set; }
    public List<Produto> Produtos { get; set; }

    public Pedido(Usuario cliente)
    {
        Cliente = cliente;
        Produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        Produtos.Add(produto);
    }

    public decimal CalcularTotal()
    {
        decimal total = 0;

        foreach (Produto produto in Produtos)
        {
            total += produto.Preco;
        }

        return total;
    }

    public void Exibir()
    {
        Console.WriteLine($"--- Pedido de {Cliente.Nome} ---");

        foreach (Produto produto in Produtos)
        {
            Console.WriteLine($"  - {produto.Nome}: R$ {produto.Preco}");
        }

        Console.WriteLine($"Total: R$ {CalcularTotal()}");
    }
}