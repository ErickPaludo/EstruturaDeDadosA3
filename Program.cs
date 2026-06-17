using ProjetoA3;
using ProjetoA3.Estruturas;
using System.Diagnostics;

// ============================================================
//  PROJETO: ANÁLISE DE ESTRUTURAS DE DADOS
//  Escopo: MOVIMENTAÇÕES (Linear, Ordenação e Buscas)
// ============================================================

MovimentacaoEstrutura.Inicializar();

int qtdMov = 300000; // Quantidade ajustada para que o Bubble Sort não demore demais
List<Movimentacao> listaBase = new();

Console.WriteLine("=== ANÁLISE DE ESTRUTURAS: MOVIMENTAÇÕES ===");
Console.WriteLine($"Gerando {qtdMov:N0} registros...");

for (int i = 1; i <= qtdMov; i++)
{
    var m = new Movimentacao { Id = i, Valor = (decimal)(Random.Shared.NextDouble() * 10000) };
    listaBase.Add(m);
    MovimentacaoEstrutura.Inserir(m);
}

Console.WriteLine("Construindo índices (Hash, BST, B-Tree, B-Tree+)...");
MovimentacaoEstrutura.ConstruirIndices();

decimal valorAlvo = listaBase[^1].Valor;
int idAlvo = listaBase[^1].Id;

// 1. BUSCAS LINEARES
Console.WriteLine("\n--- 1. BUSCAS LINEARES (Problematização) ---");
var (ultId, c1) = MovimentacaoEstrutura.BuscarUltimoIdLinear();
Console.WriteLine($"Último ID Linear: {ultId} | Comparações: {c1}");

var (maiorV, c2) = MovimentacaoEstrutura.BuscarMaiorValorLinear();
Console.WriteLine($"Maior Valor Linear: {maiorV:C} | Comparações: {c2}");

// 2. ORDENAÇÃO E BUSCA DO MAIOR VALOR
Console.WriteLine("\n--- 2. ORDENAÇÕES (Busca do Maior Valor via Ordenação) ---");

MedirOrdenacao("Bubble Sort", () => {
    var lista = MovimentacaoEstrutura.ObterTodas();
    MovimentacaoEstrutura.BubbleSort(lista);
    return lista[^1].Valor;
});

MedirOrdenacao("Merge Sort", () => {
    var lista = MovimentacaoEstrutura.ObterTodas();
    MovimentacaoEstrutura.MergeSort(lista, 0, lista.Count - 1);
    return lista[^1].Valor;
});

MedirOrdenacao("Quick Sort", () => {
    var lista = MovimentacaoEstrutura.ObterTodas();
    MovimentacaoEstrutura.QuickSort(lista, 0, lista.Count - 1);
    return lista[^1].Valor;
});

// 3. BUSCAS POR ID
Console.WriteLine("\n--- 3. BUSCAS POR ID (Soluções) ---");
MedirBusca("Hash por ID", () => MovimentacaoEstrutura.BuscarIdHash(idAlvo));
MedirBusca("BST por ID", () => MovimentacaoEstrutura.BuscarIdBST(idAlvo));
MedirBusca("B-Tree por ID", () => MovimentacaoEstrutura.BuscarIdBTree(idAlvo));
MedirBusca("B-Tree+ por ID", () => MovimentacaoEstrutura.BuscarIdBTreeMais(idAlvo));

// 4. BUSCAS POR VALOR
Console.WriteLine("\n--- 4. BUSCAS POR VALOR (Soluções) ---");
MedirBusca("Hash por Valor", () => MovimentacaoEstrutura.BuscarValorHash(valorAlvo));
MedirBusca("BST por Valor", () => MovimentacaoEstrutura.BuscarValorBST(valorAlvo));
MedirBusca("B-Tree por Valor", () => MovimentacaoEstrutura.BuscarValorBTree(valorAlvo));
MedirBusca("B-Tree+ por Valor", () => MovimentacaoEstrutura.BuscarValorBTreeMais(valorAlvo));

Console.WriteLine("\nAnálise concluída.");

// HELPERS
static void MedirOrdenacao(string rotulo, Func<decimal> acao)
{
    var sw = Stopwatch.StartNew();
    decimal maior = acao();
    sw.Stop();
    Console.WriteLine($"{rotulo,-15} | Tempo: {sw.Elapsed.TotalMilliseconds:F2} ms | Maior Valor: {maior:C}");
}

static void MedirBusca(string rotulo, Func<Movimentacao?> acao)
{
    var sw = Stopwatch.StartNew();
    var res = acao();
    sw.Stop();
    Console.WriteLine($"{rotulo,-15} | Tempo: {sw.Elapsed.TotalMilliseconds:F4} ms | Encontrado: {(res != null ? "Sim" : "Não")}");
}
