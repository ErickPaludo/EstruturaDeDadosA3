namespace ProjetoA3.Models
{
    public class Cliente : IEntidade
    {
        public int IdCliente { get; set; }
        public string NomeCliente { get; set; } = "";
        public string Email { get; set; } = "";
        public string Cidade { get; set; } = "";

        public int id => IdCliente;
        public string Nome => NomeCliente;

        public override string ToString() =>
            $"ID: {IdCliente} | Nome: {NomeCliente} | Email: {Email} | Cidade: {Cidade}";
    }

    public class Produto : IEntidade
    {
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; } = "";
        public string Categoria { get; set; } = "";
        public double Preco { get; set; }

        public int id => IdProduto;
        public string Nome => NomeProduto;

        public override string ToString() =>
            $"ID: {IdProduto} | Produto: {NomeProduto} | Categoria: {Categoria} | Preço: R$ {Preco:F2}";
    }

    public class Pedido : IEntidade
    {
        public int IdPedido { get; set; }
        public int IdCliente { get; set; }
        public DateTime Data { get; set; }
        public double ValorTotal { get; set; }

        public int id => IdPedido;
        public string Nome => $"Pedido#{IdPedido}";

        public override string ToString() =>
            $"ID Pedido: {IdPedido} | ID Cliente: {IdCliente} | Data: {Data:dd/MM/yyyy} | Total: R$ {ValorTotal:F2}";
    }

    public class ItemPedido : IEntidade
    {
        public int IdItem { get; set; }
        public int IdPedido { get; set; }
        public int IdProduto { get; set; }
        public int Quantidade { get; set; }

        public int id => IdItem;
        public string Nome => $"Item#{IdItem}";

        public override string ToString() =>
            $"ID Pedido: {IdPedido} | ID Produto: {IdProduto} | Qtd: {Quantidade}";
    }
}
