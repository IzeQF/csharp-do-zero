Usuario usuario = new Usuario("Izequias", "iz@email.com");
usuario.Apresentar();
Console.WriteLine();

Produto teclado = new Produto("Teclado", 350.00m);
Produto mouse = new Produto("Mouse", 120.00m);
Produto monitor = new Produto("Monitor", 890.00m);

monitor.AplicarDesconto(15);

Pedido pedido = new Pedido(usuario);
pedido.AdicionarProduto(teclado);
pedido.AdicionarProduto(mouse);
pedido.AdicionarProduto(monitor);

pedido.Exibir();