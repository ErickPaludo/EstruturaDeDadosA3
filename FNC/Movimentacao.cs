using ProjetoA3.Estruturas;
using System.Text;
using System.IO;

namespace ProjetoA3
{
    public class Movimentacao : IEntidade
    {
        public int Id { get; set; }
        public int id => Id;
        public int ContaId { get; set; }
        public decimal Valor { get; set; }
        public string Titulo { get; set; } = "";
    }

    public class EntradaIndiceMov : IEntidade
    {
        public int id { get; set; }
        public long Offset { get; set; }
        public IComparable Chave { get; set; } = null!;
    }

    public static class MovimentacaoEstrutura
    {
        private const int TAMANHO_REGISTRO = 512;
        private const int OFF_ID = 0;
        private const int OFF_CONTA = 4;
        private const int OFF_VALOR = 8;
        private const int OFF_TITULO = 24;
        private const int OFF_ATIVO = 224;

        private static readonly string Arquivo = "movimentacoes.bin";

        // Índices por ID
        private static TabelaHash<EntradaIndiceMov>? _hashId;
        private static ArvoreBST<EntradaIndiceMov>? _bstId;
        private static ArvoreBTree<EntradaIndiceMov>? _btreeId;
        private static ArvoreBTreeMais<EntradaIndiceMov>? _btreeMaisId;

        // Índices por Valor
        private static TabelaHash<EntradaIndiceMov>? _hashValor;
        private static ArvoreBST<EntradaIndiceMov>? _bstValor;
        private static ArvoreBTree<EntradaIndiceMov>? _btreeValor;
        private static ArvoreBTreeMais<EntradaIndiceMov>? _btreeMaisValor;

        public static void Inicializar()
        {
            if (File.Exists(Arquivo)) File.Delete(Arquivo);
        }

        public static void Inserir(Movimentacao m)
        {
            using var fs = new FileStream(Arquivo, FileMode.Append, FileAccess.Write);
            fs.Write(Serializar(m));
        }

        public static void ConstruirIndices()
        {
            int total = ContarRegistros();
            int cap = total > 0 ? total * 2 : 1024;

            _hashId = new TabelaHash<EntradaIndiceMov>(cap);
            _bstId = new ArvoreBST<EntradaIndiceMov>(e => e.id);
            _btreeId = new ArvoreBTree<EntradaIndiceMov>(e => e.id);
            _btreeMaisId = new ArvoreBTreeMais<EntradaIndiceMov>(e => e.id);

            _hashValor = new TabelaHash<EntradaIndiceMov>(cap);
            _bstValor = new ArvoreBST<EntradaIndiceMov>(e => e.Chave);
            _btreeValor = new ArvoreBTree<EntradaIndiceMov>(e => e.Chave);
            _btreeMaisValor = new ArvoreBTreeMais<EntradaIndiceMov>(e => e.Chave);

            if (!File.Exists(Arquivo)) return;

            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            var buf = new byte[TAMANHO_REGISTRO];
            for (long i = 0; i < total; i++)
            {
                fs.ReadExactly(buf);
                Console.SetCursorPosition(3,3);
                Console.WriteLine(i);
                if (buf[OFF_ATIVO] != 1) continue;

                int id = BitConverter.ToInt32(buf, OFF_ID);
                decimal valor = LerDecimal(buf, OFF_VALOR);
                long offset = i * TAMANHO_REGISTRO;

                var eId = new EntradaIndiceMov { id = id, Offset = offset, Chave = id };
                _hashId.Inserir(eId);
                _bstId.Inserir(eId);
                _btreeId.Inserir(eId);
                _btreeMaisId.Inserir(eId);

                var eValor = new EntradaIndiceMov { id = id, Offset = offset, Chave = valor };
                _hashValor.Inserir(eValor);
                _bstValor.Inserir(eValor);
                _btreeValor.Inserir(eValor);
                _btreeMaisValor.Inserir(eValor);
            }
        }

        public static int ContarRegistros() => File.Exists(Arquivo) ? (int)(new FileInfo(Arquivo).Length / TAMANHO_REGISTRO) : 0;

        // --- Buscas LINEARES ---
        public static (int ultimoId, int comparacoes) BuscarUltimoIdLinear()
        {
            if (!File.Exists(Arquivo)) return (0, 0);
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            var buf = new byte[TAMANHO_REGISTRO];
            int maxId = -1, comps = 0;
            while (fs.Read(buf, 0, TAMANHO_REGISTRO) == TAMANHO_REGISTRO)
            {
                comps++;
                if (buf[OFF_ATIVO] != 1) continue;
                int id = BitConverter.ToInt32(buf, OFF_ID);
                if (id > maxId) maxId = id;
            }
            return (maxId, comps);
        }

        public static (decimal maiorValor, int comparacoes) BuscarMaiorValorLinear()
        {
            if (!File.Exists(Arquivo)) return (0, 0);
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            var buf = new byte[TAMANHO_REGISTRO];
            decimal maxValor = -1; int comps = 0;
            while (fs.Read(buf, 0, TAMANHO_REGISTRO) == TAMANHO_REGISTRO)
            {
                comps++;
                if (buf[OFF_ATIVO] != 1) continue;
                decimal v = LerDecimal(buf, OFF_VALOR);
                if (v > maxValor) maxValor = v;
            }
            return (maxValor, comps);
        }

        // --- Buscas por ID ---
        public static Movimentacao? BuscarIdHash(int id) => LerDoDisco(_hashId?.BuscarPorId(id)?.Offset);
        public static Movimentacao? BuscarIdBST(int id) => LerDoDisco(_bstId?.BuscarPorId(id)?.Offset);
        public static Movimentacao? BuscarIdBTree(int id) => LerDoDisco(_btreeId?.Buscar(id)?.Offset);
        public static Movimentacao? BuscarIdBTreeMais(int id) => LerDoDisco(_btreeMaisId?.Buscar(id)?.Offset);

        // --- Buscas por VALOR ---
        public static Movimentacao? BuscarValorHash(decimal v)
        {
            var bucket = _hashValor!.BuscarTodosComChave(e => e.Chave.GetHashCode(), v.GetHashCode());
            foreach (var e in bucket) if ((decimal)e.Chave == v) return LerDoDisco(e.Offset);
            return null;
        }
        public static Movimentacao? BuscarValorBST(decimal v) => LerDoDisco(_bstValor?.BuscarPorFaixa(v, v).FirstOrDefault()?.Offset);
        public static Movimentacao? BuscarValorBTree(decimal v) => LerDoDisco(_btreeValor?.Buscar(v)?.Offset);
        public static Movimentacao? BuscarValorBTreeMais(decimal v) => LerDoDisco(_btreeMaisValor?.Buscar(v)?.Offset);

        // --- Ordenações ---
        public static List<Movimentacao> ObterTodas()
        {
            var lista = new List<Movimentacao>();
            if (!File.Exists(Arquivo)) return lista;
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            var buf = new byte[TAMANHO_REGISTRO];
            while (fs.Read(buf, 0, TAMANHO_REGISTRO) == TAMANHO_REGISTRO)
                if (buf[OFF_ATIVO] == 1) lista.Add(Desserializar(buf));
            return lista;
        }

        public static void BubbleSort(List<Movimentacao> lista)
        {
            int n = lista.Count;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (lista[j].Valor > lista[j + 1].Valor)
                        (lista[j], lista[j + 1]) = (lista[j + 1], lista[j]);
        }

        public static void QuickSort(List<Movimentacao> lista, int baixo, int alto)
        {
            if (baixo < alto)
            {
                int pi = Particionar(lista, baixo, alto);
                QuickSort(lista, baixo, pi - 1);
                QuickSort(lista, pi + 1, alto);
            }
        }

        private static int Particionar(List<Movimentacao> lista, int baixo, int alto)
        {
            decimal pivo = lista[alto].Valor;
            int i = (baixo - 1);
            for (int j = baixo; j < alto; j++)
            {
                if (lista[j].Valor < pivo)
                {
                    i++;
                    (lista[i], lista[j]) = (lista[j], lista[i]);
                }
            }
            (lista[i + 1], lista[alto]) = (lista[alto], lista[i + 1]);
            return i + 1;
        }

        public static void MergeSort(List<Movimentacao> lista, int esq, int dir)
        {
            if (esq < dir)
            {
                int meio = esq + (dir - esq) / 2;
                MergeSort(lista, esq, meio);
                MergeSort(lista, meio + 1, dir);
                Merge(lista, esq, meio, dir);
            }
        }

        private static void Merge(List<Movimentacao> lista, int esq, int meio, int dir)
        {
            int n1 = meio - esq + 1;
            int n2 = dir - meio;
            var L = new List<Movimentacao>(n1);
            var R = new List<Movimentacao>(n2);
            for (int i = 0; i < n1; ++i) L.Add(lista[esq + i]);
            for (int j = 0; j < n2; ++j) R.Add(lista[meio + 1 + j]);
            int iIdx = 0, jIdx = 0, k = esq;
            while (iIdx < n1 && jIdx < n2)
            {
                if (L[iIdx].Valor <= R[jIdx].Valor) lista[k++] = L[iIdx++];
                else lista[k++] = R[jIdx++];
            }
            while (iIdx < n1) lista[k++] = L[iIdx++];
            while (jIdx < n2) lista[k++] = R[jIdx++];
        }

        // --- Helpers ---
        private static Movimentacao? LerDoDisco(long? offset)
        {
            if (offset == null || !File.Exists(Arquivo)) return null;
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            fs.Seek(offset.Value, SeekOrigin.Begin);
            var buf = new byte[TAMANHO_REGISTRO];
            fs.ReadExactly(buf);
            return Desserializar(buf);
        }

        private static byte[] Serializar(Movimentacao m)
        {
            var buf = new byte[TAMANHO_REGISTRO];
            BitConverter.GetBytes(m.Id).CopyTo(buf, OFF_ID);
            BitConverter.GetBytes(m.ContaId).CopyTo(buf, OFF_CONTA);
            EscreverDecimal(buf, OFF_VALOR, m.Valor);
            buf[OFF_ATIVO] = 1;
            return buf;
        }

        private static Movimentacao Desserializar(byte[] buf) => new()
        {
            Id = BitConverter.ToInt32(buf, OFF_ID),
            ContaId = BitConverter.ToInt32(buf, OFF_CONTA),
            Valor = LerDecimal(buf, OFF_VALOR)
        };

        private static void EscreverDecimal(byte[] buf, int pos, decimal v)
        {
            int[] bits = decimal.GetBits(v);
            for (int i = 0; i < 4; i++) BitConverter.GetBytes(bits[i]).CopyTo(buf, pos + i * 4);
        }

        private static decimal LerDecimal(byte[] buf, int pos)
        {
            int[] bits = new int[4];
            for (int i = 0; i < 4; i++) bits[i] = BitConverter.ToInt32(buf, pos + i * 4);
            return new decimal(bits);
        }
    }
}
