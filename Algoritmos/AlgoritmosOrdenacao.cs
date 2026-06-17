namespace ProjetoA3.Algoritmos
{
    // ============================================================
    //  ALGORITMOS DE ORDENAÇÃO
    //  Contexto: ordenar produtos por preço ou categoria
    // ============================================================
    public static class AlgoritmosOrdenacao
    {
        // ----------------------------------------------------------
        //  BUBBLE SORT — O(n²)
        //  Estado atual: ineficiente para 500+ produtos; ordenação
        //  repetida a cada relatório gera custo desnecessário.
        // ----------------------------------------------------------
        public static (List<T> resultado, long trocas) BubbleSort<T>(
            List<T> lista, Func<T, double> seletor)
        {
            var arr = lista.ToList(); // cópia para não modificar original
            int n = arr.Count;
            long trocas = 0;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (seletor(arr[j]) > seletor(arr[j + 1]))
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        trocas++;
                    }
                }
            }
            return (arr, trocas);
        }

        // ----------------------------------------------------------
        //  MERGE SORT — O(n log n)
        //  Solução estável e eficiente para ordenação de produtos.
        //  Ideal quando a lista precisa ser reordenada frequentemente.
        // ----------------------------------------------------------
        public static (List<T> resultado, long comparacoes) MergeSort<T>(
            List<T> lista, Func<T, double> seletor)
        {
            long comparacoes = 0;
            var arr = lista.ToList();
            MergeSortRecursivo(arr, seletor, ref comparacoes, 0, arr.Count - 1);
            return (arr, comparacoes);
        }

        private static void MergeSortRecursivo<T>(
            List<T> arr, Func<T, double> seletor, ref long comparacoes, int inicio, int fim)
        {
            if (inicio >= fim) return;

            int meio = inicio + (fim - inicio) / 2;
            MergeSortRecursivo(arr, seletor, ref comparacoes, inicio, meio);
            MergeSortRecursivo(arr, seletor, ref comparacoes, meio + 1, fim);
            Merge(arr, seletor, ref comparacoes, inicio, meio, fim);
        }

        private static void Merge<T>(
            List<T> arr, Func<T, double> seletor, ref long comparacoes, int inicio, int meio, int fim)
        {
            var esq = arr.GetRange(inicio, meio - inicio + 1);
            var dir = arr.GetRange(meio + 1, fim - meio);
            int i = 0, j = 0, k = inicio;

            while (i < esq.Count && j < dir.Count)
            {
                comparacoes++;
                if (seletor(esq[i]) <= seletor(dir[j]))
                    arr[k++] = esq[i++];
                else
                    arr[k++] = dir[j++];
            }
            while (i < esq.Count) arr[k++] = esq[i++];
            while (j < dir.Count) arr[k++] = dir[j++];
        }

        // ----------------------------------------------------------
        //  QUICK SORT — O(n log n) médio, O(n²) pior caso
        //  Bom desempenho prático; usado para comparação com Merge Sort
        // ----------------------------------------------------------
        public static (List<T> resultado, long comparacoes) QuickSort<T>(
            List<T> lista, Func<T, double> seletor)
        {
            long comparacoes = 0;
            var arr = lista.ToList();
            QuickSortRecursivo(arr, seletor, ref comparacoes, 0, arr.Count - 1);
            return (arr, comparacoes);
        }

        private static void QuickSortRecursivo<T>(
            List<T> arr, Func<T, double> seletor, ref long comparacoes, int inicio, int fim)
        {
            if (inicio >= fim) return;
            int pivo = Particionar(arr, seletor, ref comparacoes, inicio, fim);
            QuickSortRecursivo(arr, seletor, ref comparacoes, inicio, pivo - 1);
            QuickSortRecursivo(arr, seletor, ref comparacoes, pivo + 1, fim);
        }

        private static int Particionar<T>(
            List<T> arr, Func<T, double> seletor, ref long comparacoes, int inicio, int fim)
        {
            double pivo = seletor(arr[fim]);
            int i = inicio - 1;

            for (int j = inicio; j < fim; j++)
            {
                comparacoes++;
                if (seletor(arr[j]) <= pivo)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }
            (arr[i + 1], arr[fim]) = (arr[fim], arr[i + 1]);
            return i + 1;
        }
    }
}
