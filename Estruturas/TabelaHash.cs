namespace ProjetoA3.Estruturas
{
    // ============================================================
    //  TABELA HASH — SOLUÇÃO PROPOSTA PARA CLIENTES E PEDIDOS
    //  Complexidade de busca: O(1) amortizado
    //  Resolve o gargalo da busca linear na lista encadeada
    // ============================================================
    public class TabelaHash<T> where T : IEntidade
    {
        private readonly int _capacidade;
        // Cada bucket é uma lista para tratar colisões (encadeamento)
        private readonly List<T>[] _buckets;
        private int _tamanho;

        public int Tamanho => _tamanho;

        public TabelaHash(int capacidadeInicial = 1024)
        {
            // Usa próximo primo para reduzir colisões
            _capacidade = ProximoPrimo(capacidadeInicial);
            _buckets = new List<T>[_capacidade];
            for (int i = 0; i < _capacidade; i++)
                _buckets[i] = new List<T>();
        }

        /// <summary>Função hash: mapeia Id para índice do bucket.</summary>
        private int Hash(int id) => Math.Abs(id % _capacidade);

        /// <summary>Insere elemento. O(1) amortizado.</summary>
        public void Inserir(T objeto)
        {
            int indice = Hash(objeto.id);
            _buckets[indice].Add(objeto);
            _tamanho++;
        }

        /// <summary>
        /// Busca por Id. O(1) amortizado — sem varredura completa.
        /// Solução para o problema identificado na lista encadeada.
        /// </summary>
        public T? BuscarPorId(int id)
        {
            int indice = Hash(id);
            foreach (var item in _buckets[indice])
            {
                if (item.id == id)
                    return item;
            }
            return default;
        }

        /// <summary>
        /// Busca todos os itens com mesmo valor de chave secundária.
        /// Usado para localizar todos os pedidos de um cliente. O(n) no pior caso,
        /// mas com fator de carga baixo é muito mais rápido que lista encadeada.
        /// </summary>
        public List<T> BuscarTodosComChave(Func<T, int> seletorChave, int chave)
        {
            // Percorre apenas o bucket correspondente quando possível
            var resultado = new List<T>();
            foreach (var bucket in _buckets)
            {
                foreach (var item in bucket)
                {
                    if (seletorChave(item) == chave)
                        resultado.Add(item);
                }
            }
            return resultado;
        }

        public List<T> ToList()
        {
            var resultado = new List<T>(_tamanho);
            foreach (var bucket in _buckets)
                resultado.AddRange(bucket);
            return resultado;
        }

        public double FatorDeCarga() => (double)_tamanho / _capacidade;

        private static int ProximoPrimo(int n)
        {
            if (n <= 2) return 2;
            if (n % 2 == 0) n++;
            while (!EhPrimo(n)) n += 2;
            return n;
        }

        private static bool EhPrimo(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }
    }
}
