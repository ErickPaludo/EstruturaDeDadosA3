namespace ProjetoA3.Algoritmos
{
    // ============================================================
    //  ALGORITMOS DE BUSCA
    // ============================================================
    public static class AlgoritmosBusca
    {
        // ----------------------------------------------------------
        //  BUSCA LINEAR — O(n)
        //  Estado atual: percorre toda a lista até encontrar
        // ----------------------------------------------------------
        public static (T? resultado, int comparacoes) BuscaLinear<T>(
            List<T> lista, Func<T, int> seletorId, int idAlvo) where T : class
        {
            int comparacoes = 0;
            foreach (var item in lista)
            {
                comparacoes++;
                if (seletorId(item) == idAlvo)
                    return (item, comparacoes);
            }
            return (null, comparacoes);
        }

        // ----------------------------------------------------------
        //  BUSCA BINÁRIA — O(log n)
        //  Requisito: lista ordenada pelo campo de busca
        //  Solução proposta para substituir varredura completa
        // ----------------------------------------------------------
        public static (T? resultado, int comparacoes) BuscaBinaria<T>(
            List<T> listaOrdenada, Func<T, int> seletorId, int idAlvo) where T : class
        {
            int comparacoes = 0;
            int inicio = 0;
            int fim = listaOrdenada.Count - 1;

            while (inicio <= fim)
            {
                comparacoes++;
                int meio = inicio + (fim - inicio) / 2;
                int chaveAtual = seletorId(listaOrdenada[meio]);

                if (chaveAtual == idAlvo)
                    return (listaOrdenada[meio], comparacoes);
                else if (chaveAtual < idAlvo)
                    inicio = meio + 1;
                else
                    fim = meio - 1;
            }

            return (null, comparacoes);
        }
    }
}
