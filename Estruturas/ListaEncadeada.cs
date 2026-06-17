namespace ProjetoA3.Estruturas
{
    // ============================================================
    //  NÓ DA LISTA ENCADEADA
    // ============================================================
    public class No<T> where T : IEntidade
    {
        public T Dados { get; set; }
        public No<T>? ProximoNo { get; set; }

        public No(T dados)
        {
            Dados = dados;
            ProximoNo = null;
        }
    }

    // ============================================================
    //  LISTA ENCADEADA SIMPLES — ESTADO ATUAL (PROBLEMA)
    //  Complexidade de busca: O(n) — varredura completa
    // ============================================================
    public class ListaEncadeada<T> where T : IEntidade
    {
        private No<T>? _primeiroNo;

        /// <summary>Insere ao final da lista. O(n)</summary>
        public void Inserir(T objeto)
        {
            var novo = new No<T>(objeto);
            if (_primeiroNo == null)
            {
                _primeiroNo = novo;
                return;
            }

            No<T> atual = _primeiroNo;
            while (atual.ProximoNo != null)
                atual = atual.ProximoNo;
            atual.ProximoNo = novo;
        }

        /// <summary>
        /// Busca linear por Id — O(n).
        /// Gargalo identificado: percorre todos os registros.
        /// </summary>
        public T? BuscarPorId(int id)
        {
            No<T>? atual = _primeiroNo;
            while (atual != null)
            {
                if (atual.Dados.id == id)
                    return atual.Dados;
                atual = atual.ProximoNo;
            }
            return default;
        }


        /// <summary>Retorna todos os elementos como lista. O(n)</summary>
        public List<T> ToList()
        {
            var resultado = new List<T>();
            No<T>? atual = _primeiroNo;
            while (atual != null)
            {
                resultado.Add(atual.Dados);
                atual = atual.ProximoNo;
            }
            return resultado;
        }

        public int Quantidade()
        {
            int count = 0;
            No<T>? atual = _primeiroNo;
            while (atual != null) { count++; atual = atual.ProximoNo; }
            return count;
        }
    }
}
