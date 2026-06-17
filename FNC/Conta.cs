using ProjetoA3.Estruturas;
using System.Text;
using System.IO;

namespace ProjetoA3
{
    public class Conta : IEntidade
    {
        public int Id { get; set; }
        public int id => Id;
        public string Titulo { get; set; } = "";
        public decimal Saldo { get; set; }
    }

    // Classes de entrada de índice para RAM — Idêntico ao padrão de Movimentação
    public class EntradaIndiceConta : IEntidade
    {
        public int id { get; set; }
        public long Offset { get; set; }
        public IComparable Chave { get; set; } = null!;
    }

    // ============================================================
    //  ESTRUTURA DE CONTAS
    // ============================================================
    public static class ContaEstrutura
    {
        private const int TITULO_MAX_CHARS = 100;
        private const int TAMANHO_REGISTRO = 512;
        private const int OFF_ID = 0;
        private const int OFF_TITULO = 4;
        private const int OFF_SALDO = 204;
        private const int OFF_ATIVO = 220;

        private static readonly string Arquivo = "contas.bin";

        // Índices para ordenação/busca por Saldo
        private static TabelaHash<EntradaIndiceConta>? _hashSaldo;
        private static ArvoreBST<EntradaIndiceConta>? _bstSaldo;
        private static ArvoreBTree<EntradaIndiceConta>? _btreeSaldo;
        private static ArvoreBTreeMais<EntradaIndiceConta>? _btreeMaisSaldo;

        // Índices para ordenação/busca por Título
        private static TabelaHash<EntradaIndiceConta>? _hashTitulo;
        private static ArvoreBST<EntradaIndiceConta>? _bstTitulo;
        private static ArvoreBTree<EntradaIndiceConta>? _btreeTitulo;
        private static ArvoreBTreeMais<EntradaIndiceConta>? _btreeMaisTitulo;

        // Índices para busca por ID
        private static TabelaHash<EntradaIndiceConta>? _hashId;
        private static ArvoreBST<EntradaIndiceConta>? _bstId;
        private static ArvoreBTree<EntradaIndiceConta>? _btreeId;
        private static ArvoreBTreeMais<EntradaIndiceConta>? _btreeMaisId;

        public static void Inicializar()
        {
            if (File.Exists(Arquivo)) File.Delete(Arquivo);
        }

        public static void Inserir(Conta c)
        {
            using var fs = new FileStream(Arquivo, FileMode.Append, FileAccess.Write);
            fs.Write(Serializar(c));
        }

        public static void ConstruirIndices()
        {
            int totalCount = ContarRegistros();
            int cap = totalCount > 0 ? totalCount * 2 : 1024;

            // REATIVADO BST E HASH
            _hashSaldo = new TabelaHash<EntradaIndiceConta>(cap);
            _bstSaldo = new ArvoreBST<EntradaIndiceConta>(e => e.Chave);
            _btreeSaldo = new ArvoreBTree<EntradaIndiceConta>(e => e.Chave);
            _btreeMaisSaldo = new ArvoreBTreeMais<EntradaIndiceConta>(e => e.Chave);

            _hashTitulo = new TabelaHash<EntradaIndiceConta>(cap);
            _bstTitulo = new ArvoreBST<EntradaIndiceConta>(e => e.Chave);
            _btreeTitulo = new ArvoreBTree<EntradaIndiceConta>(e => e.Chave);
            _btreeMaisTitulo = new ArvoreBTreeMais<EntradaIndiceConta>(e => e.Chave);

            _hashId = new TabelaHash<EntradaIndiceConta>(cap);
            _bstId = new ArvoreBST<EntradaIndiceConta>(e => e.id);
            _btreeId = new ArvoreBTree<EntradaIndiceConta>(e => e.id);
            _btreeMaisId = new ArvoreBTreeMais<EntradaIndiceConta>(e => e.id);

            if (!File.Exists(Arquivo)) return;

            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            long total = fs.Length / TAMANHO_REGISTRO;
            var buf = new byte[TAMANHO_REGISTRO];

            for (long i = 0; i < total; i++)
            {
                fs.ReadExactly(buf);
                if (buf[OFF_ATIVO] != 1) continue;

                int id = BitConverter.ToInt32(buf, OFF_ID);
                string titulo = LerString(buf, OFF_TITULO, TITULO_MAX_CHARS);
                decimal saldo = LerDecimal(buf, OFF_SALDO);
                long offset = i * TAMANHO_REGISTRO;

                // Criar entradas separadas para cada índice para evitar ArgumentException de tipos diferentes
                var eSaldo = new EntradaIndiceConta { id = id, Offset = offset, Chave = saldo };
                _hashSaldo.Inserir(eSaldo);
                _bstSaldo.Inserir(eSaldo);
                _btreeSaldo.Inserir(eSaldo);
                _btreeMaisSaldo.Inserir(eSaldo);

                var eTitulo = new EntradaIndiceConta { id = id, Offset = offset, Chave = titulo };
                _hashTitulo.Inserir(eTitulo);
                _bstTitulo.Inserir(eTitulo);
                _btreeTitulo.Inserir(eTitulo);
                _btreeMaisTitulo.Inserir(eTitulo);

                var eId = new EntradaIndiceConta { id = id, Offset = offset, Chave = id };
                _hashId.Inserir(eId);
                _bstId.Inserir(eId);
                _btreeId.Inserir(eId);
                _btreeMaisId.Inserir(eId);
            }
        }

        public static int ContarRegistros() => File.Exists(Arquivo) ? (int)(new FileInfo(Arquivo).Length / TAMANHO_REGISTRO) : 0;

        // --- Métodos de Retorno de Dados Ordenados (apenas IDs/Offsets para a Program buscar) ---
        public static List<EntradaIndiceConta> OrdenarSaldoBST() => _bstSaldo!.EmOrdem();
        public static List<EntradaIndiceConta> OrdenarSaldoBTree() => _btreeSaldo!.EmOrdem();
        public static List<EntradaIndiceConta> OrdenarSaldoBTreeMais() => _btreeMaisSaldo!.EmOrdem();

        public static List<EntradaIndiceConta> OrdenarTituloBST() => _bstTitulo!.EmOrdem();
        public static List<EntradaIndiceConta> OrdenarTituloBTree() => _btreeTitulo!.EmOrdem();
        public static List<EntradaIndiceConta> OrdenarTituloBTreeMais() => _btreeMaisTitulo!.EmOrdem();

        public static Conta? BuscarIdSequencial(int id)
        {
            if (!File.Exists(Arquivo)) return null;
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, (FileOptions)0x20000000);
            var buf = new byte[TAMANHO_REGISTRO];
            while (fs.Read(buf, 0, TAMANHO_REGISTRO) == TAMANHO_REGISTRO)
            {
                if (buf[OFF_ATIVO] != 1) continue;
                if (BitConverter.ToInt32(buf, OFF_ID) == id) return Desserializar(buf);
            }
            return null;
        }

        public static (int ultimoId, int comparacoes) BuscarUltimoIdLinear()
        {
            if (!File.Exists(Arquivo)) return (0, 0);
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, (FileOptions)0x20000000);
            var buf = new byte[TAMANHO_REGISTRO];
            int maxId = -1;
            int comparacoes = 0;
            while (fs.Read(buf, 0, TAMANHO_REGISTRO) == TAMANHO_REGISTRO)
            {
                comparacoes++;
                if (buf[OFF_ATIVO] != 1) continue;
                int idAtual = BitConverter.ToInt32(buf, OFF_ID);
                if (idAtual > maxId) maxId = idAtual;
            }
            return (maxId, comparacoes);
        }

        public static Conta? BuscarIdHash(int id)
        {
            var e = _hashId?.BuscarPorId(id);
            return e != null ? LerDoDisco(e.Offset) : null;
        }

        public static Conta? BuscarSaldoHash(decimal saldo)
        {
            // Busca por valor exato no hash
            var bucket = _hashSaldo!.BuscarTodosComChave(e => e.Chave.GetHashCode(), saldo.GetHashCode());
            foreach (var e in bucket) if ((decimal)e.Chave == saldo) return LerDoDisco(e.Offset);
            return null;
        }

        public static Conta? BuscarTituloHash(string titulo)
        {
            var bucket = _hashTitulo!.BuscarTodosComChave(e => e.Chave.GetHashCode(), titulo.GetHashCode());
            foreach (var e in bucket) if ((string)e.Chave == titulo) return LerDoDisco(e.Offset);
            return null;
        }

        public static Conta? BuscarIdBST(int id)
        {
            var e = _bstId?.BuscarPorId(id);
            return e != null ? LerDoDisco(e.Offset) : null;
        }

        public static Conta? BuscarIdBTree(int id)
        {
            var e = _btreeId?.Buscar(id);
            return e != null ? LerDoDisco(e.Offset) : null;
        }

        public static Conta? BuscarIdBTreeMais(int id)
        {
            var e = _btreeMaisId?.Buscar(id);
            return e != null ? LerDoDisco(e.Offset) : null;
        }

        // --- Helpers de Serialização ---
        public static Conta? LerDoDisco(long offset)
        {
            if (!File.Exists(Arquivo)) return null;
            var buf = new byte[TAMANHO_REGISTRO];
            using var fs = new FileStream(Arquivo, FileMode.Open, FileAccess.Read);
            fs.Seek(offset, SeekOrigin.Begin);
            fs.ReadExactly(buf);
            return buf[OFF_ATIVO] == 1 ? Desserializar(buf) : null;
        }

        // --- Helpers Privados ---
        private static byte[] Serializar(Conta c)
        {
            var buf = new byte[TAMANHO_REGISTRO];
            BitConverter.GetBytes(c.Id).CopyTo(buf, OFF_ID);
            EscreverString(buf, OFF_TITULO, c.Titulo, TITULO_MAX_CHARS);
            EscreverDecimal(buf, OFF_SALDO, c.Saldo);
            buf[OFF_ATIVO] = 1;
            return buf;
        }

        private static Conta Desserializar(byte[] buf) => new()
        {
            Id = BitConverter.ToInt32(buf, OFF_ID),
            Titulo = LerString(buf, OFF_TITULO, TITULO_MAX_CHARS),
            Saldo = LerDecimal(buf, OFF_SALDO)
        };

        private static void EscreverDecimal(byte[] buf, int pos, decimal v)
        {
            int[] bits = decimal.GetBits(v);
            for (int i = 0; i < 4; i++)
                BitConverter.GetBytes(bits[i]).CopyTo(buf, pos + i * 4);
        }

        private static decimal LerDecimal(byte[] buf, int pos)
        {
            int[] bits = new int[4];
            for (int i = 0; i < 4; i++)
                bits[i] = BitConverter.ToInt32(buf, pos + i * 4);
            return new decimal(bits);
        }

        private static void EscreverString(byte[] buf, int pos, string t, int max)
        {
            var c = t.Length > max ? t[..max] : t.PadRight(max, '\0');
            Encoding.Unicode.GetBytes(c).CopyTo(buf, pos);
        }

        private static string LerString(byte[] buf, int pos, int max)
        {
            string r = Encoding.Unicode.GetString(buf, pos, max * 2);
            int f = r.IndexOf('\0');
            return f >= 0 ? r[..f] : r;
        }
    }
}
