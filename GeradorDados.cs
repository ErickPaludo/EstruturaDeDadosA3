using ProjetoA3.Models;

namespace ProjetoA3
{
    /// <summary>
    /// Gera dados sintéticos simulando o banco de dados do e-commerce.
    /// Substitui o DataSeeder com SQLite para rodar sem dependências externas.
    /// </summary>
    public static class GeradorDados
    {
        private static readonly Random Rng = new(42); // seed fixo para reprodutibilidade

        private static readonly string[] Cidades =
            { "Joinville", "Curitiba", "Florianópolis", "Blumenau", "São Paulo",
              "Porto Alegre", "Belo Horizonte", "Campinas", "Maringá", "Londrina" };

        private static readonly string[] Categorias =
            { "Eletrônicos", "Informática", "Casa", "Esporte", "Livros", "Acessórios" };

        private static readonly string[] Marcas =
            { "Marca X", "Marca Y", "Marca Z", "Premium Tech", "Alpha", "Nova Linha" };

        public static List<Cliente> GerarClientes(int qtd)
        {
            var lista = new List<Cliente>(qtd);
            for (int i = 1; i <= qtd; i++)
            {
                lista.Add(new Cliente
                {
                    IdCliente = i,
                    NomeCliente = i % 2 == 0 ? $"Cliente {i}" : $"Empresa {i}",
                    Email = $"contato{i}@email.com",
                    Cidade = Cidades[Rng.Next(Cidades.Length)]
                });
            }
            return lista;
        }

        public static List<Produto> GerarProdutos(int qtd)
        {
            var lista = new List<Produto>(qtd);
            for (int i = 1; i <= qtd; i++)
            {
                lista.Add(new Produto
                {
                    IdProduto = i,
                    NomeProduto = $"Produto {i}",
                    Categoria = Categorias[Rng.Next(Categorias.Length)],
                    Preco = Math.Round(Rng.NextDouble() * 1490 + 10, 2)
                });
            }
            return lista;
        }

        public static List<Pedido> GerarPedidos(List<Cliente> clientes, int qtdPedidos)
        {
            var lista = new List<Pedido>(qtdPedidos);
            for (int i = 0; i < qtdPedidos; i++)
            {
                // Seleciona um cliente aleatório para o pedido
                Cliente clienteAleatorio = clientes[Rng.Next(clientes.Count)];
                lista.Add(new Pedido
                {
                    IdPedido = i + 1,
                    IdCliente = clienteAleatorio.IdCliente,
                    Data = DateTime.Now.AddDays(-Rng.Next(0, 365)),
                    ValorTotal = Math.Round(Rng.NextDouble() * 2000 + 50, 2)
                });
            }
            return lista;
        }

        public static List<ItemPedido> GerarItens(List<Pedido> pedidos, List<Produto> produtos, int qtdItens)
        {
            var lista = new List<ItemPedido>(qtdItens);
            for (int i = 0; i < qtdItens; i++)
            {
                // Seleciona um pedido e um produto aleatórios para o item
                Pedido pedidoAleatorio = pedidos[Rng.Next(pedidos.Count)];
                Produto produtoAleatorio = produtos[Rng.Next(produtos.Count)];

                lista.Add(new ItemPedido
                {
                    IdItem = i + 1,
                    IdPedido = pedidoAleatorio.IdPedido,
                    IdProduto = produtoAleatorio.IdProduto,
                    Quantidade = Rng.Next(1, 6)
                });
            }
            return lista;
        }
    }
}
