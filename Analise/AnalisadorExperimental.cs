using System.Diagnostics;

namespace ProjetoA3.Analise
{
    // ============================================================
    //  RESULTADO DE UMA MEDIÇÃO
    // ============================================================
    public record ResultadoMedicao(
        string Descricao,
        long TempoMs,
        long Operacoes,
        string Complexidade
    );

    // ============================================================
    //  MOTOR DE ANÁLISE EXPERIMENTAL
    //  Coleta tempo (ms) e número de operações de cada algoritmo
    // ============================================================
    public static class AnalisadorExperimental
    {
        /// <summary>Executa uma ação e retorna o tempo em ms.</summary>
        public static void MedirTempo(Action acao)
        {
            var sw = Stopwatch.StartNew();
            acao();
            sw.Stop();
            double ms = (double)sw.ElapsedTicks / Stopwatch.Frequency * 1_000;
            double micros = (double)sw.ElapsedTicks / Stopwatch.Frequency * 1_000_000;
            double logMs = ms > 0 ? Math.Log10(ms) : double.NegativeInfinity;
            Console.WriteLine($"Ticks: {sw.ElapsedTicks} | Ms: {ms:F4} | Micros: {micros:F4} | Log10(ms): {logMs:F4}");
        }

        /// <summary>Executa N vezes e retorna a média em ms para maior precisão.</summary>
        public static double MedirTempoMedio(Action acao, int repeticoes = 5)
        {
            long total = 0;
            for (int i = 0; i < repeticoes; i++)
            {
                var sw = Stopwatch.StartNew();
                acao();
                sw.Stop();
                total += sw.ElapsedMilliseconds;
            }
            return (double)total / repeticoes;
        }

        /// <summary>Imprime tabela comparativa no console.</summary>
        public static void ImprimirTabela(
            string titulo,
            List<ResultadoMedicao> resultados)
        {
            Console.WriteLine();
            Console.WriteLine(new string('═', 70));
            Console.WriteLine($"  {titulo}");
            Console.WriteLine(new string('═', 70));
            Console.WriteLine($"{"Estrutura/Algoritmo",-30} {"Tempo (ms)",10} {"Operações",12} {"Big-O",10}");
            Console.WriteLine(new string('─', 70));

            foreach (var r in resultados)
            {
                Console.WriteLine(
                    $"{r.Descricao,-30} {r.TempoMs,10} {r.Operacoes,12} {r.Complexidade,10}");
            }
            Console.WriteLine(new string('═', 70));
        }

        /// <summary>Calcula ganho percentual entre estado atual e proposta.</summary>
        public static void ImprimirGanho(ResultadoMedicao atual, ResultadoMedicao proposta)
        {
            if (atual.TempoMs == 0)
            {
                Console.WriteLine($"  Ganho de operações: {CalcularGanho(atual.Operacoes, proposta.Operacoes):F1}×");
                return;
            }
            double ganhoTempo = atual.TempoMs > 0
                ? (double)atual.TempoMs / Math.Max(proposta.TempoMs, 1)
                : 1;
            double ganhoOps = atual.Operacoes > 0
                ? (double)atual.Operacoes / Math.Max(proposta.Operacoes, 1)
                : 1;

            Console.WriteLine($"  ✓ Ganho de tempo:     {ganhoTempo:F1}× mais rápido");
            Console.WriteLine($"  ✓ Ganho de operações: {ganhoOps:F1}× menos comparações");
        }

        private static double CalcularGanho(long a, long b) =>
            b == 0 ? a : (double)a / b;
    }
}
