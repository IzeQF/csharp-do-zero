class Produto
{
    public string Nome { get; set; }
    public decimal Preco { get; private set; }

    public Produto(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }

    public void AplicarDesconto(decimal percentual)
    {
        Preco = Preco - (Preco * percentual / 100);
    }
}