using System;
using System.Collections.Generic;

namespace ProjetoA3.Estruturas
{
    // ============================================================
    //  B-TREE — ordem t (mínimo t-1 chaves, máximo 2t-1 por nó)
    //  Dados ficam em todos os nós (interno e folha).
    //  Busca: O(log n) garantido — nunca degenera.
    // ============================================================
    public class ArvoreBTree<T> where T : IEntidade
    {
        private readonly int _t;   // grau mínimo
        private NoBTree<T>? _raiz;
        private readonly Func<T, IComparable> _chave;

        public ArvoreBTree(Func<T, IComparable> seletorChave, int grauMinimo = 3)
        {
            _chave = seletorChave;
            _t = grauMinimo;
            _raiz = new NoBTree<T>(true, _t);
        }

        // ── BUSCA — O(log n) ─────────────────────────────────────
        public T? Buscar(IComparable chave)
        {
            return BuscarNo(_raiz, chave);
        }

        private T? BuscarNo(NoBTree<T>? no, IComparable chave)
        {
            if (no is null) return default;

            int i = 0;
            while (i < no.NumChaves && chave.CompareTo(_chave(no.Chaves[i]!)) > 0)
                i++;

            if (i < no.NumChaves && chave.CompareTo(_chave(no.Chaves[i]!)) == 0)
                return no.Chaves[i];

            if (no.EhFolha) return default;

            return BuscarNo(no.Filhos[i], chave);
        }

        public List<T> BuscarTodos(IComparable chave)
        {
            var resultado = new List<T>();
            BuscarTodosNo(_raiz, chave, resultado);
            return resultado;
        }

        private void BuscarTodosNo(NoBTree<T>? no, IComparable chave, List<T> resultado)
        {
            if (no is null) return;

            int i = 0;
            // Percorre as chaves do nó atual
            while (i < no.NumChaves)
            {
                int comp = chave.CompareTo(_chave(no.Chaves[i]!));
                
                if (comp < 0)
                {
                    // Chave buscada é menor que a chave atual, pode estar no filho à esquerda
                    if (!no.EhFolha) BuscarTodosNo(no.Filhos[i], chave, resultado);
                    // Como as chaves estão ordenadas, não precisamos olhar as próximas chaves deste nó
                    return;
                }
                else if (comp == 0)
                {
                    // Achamos uma duplicata no próprio nó.
                    // Em uma B-Tree, duplicatas podem estar no filho à esquerda também.
                    if (!no.EhFolha) BuscarTodosNo(no.Filhos[i], chave, resultado);
                    
                    resultado.Add(no.Chaves[i]!);
                    
                    // Continuamos para a próxima chave do nó, pois ela também pode ser igual
                    i++;
                }
                else
                {
                    // Chave buscada é maior que a chave atual, passamos para a próxima
                    i++;
                }
            }

            // Se chegamos aqui, a chave buscada é maior que todas as chaves do nó,
            // ou todas as chaves eram iguais. Em ambos os casos, precisamos checar o último filho.
            if (!no.EhFolha) BuscarTodosNo(no.Filhos[i], chave, resultado);
        }

        // ── INSERIR — O(log n) ───────────────────────────────────
        public void Inserir(T objeto)
        {
            var raiz = _raiz!;

            if (raiz.NumChaves == 2 * _t - 1)
            {
                var novaRaiz = new NoBTree<T>(false, _t);
                novaRaiz.Filhos[0] = raiz;
                DividirFilho(novaRaiz, 0, raiz);
                _raiz = novaRaiz;
                InserirNaoCheio(novaRaiz, objeto);
            }
            else
            {
                InserirNaoCheio(raiz, objeto);
            }
        }

        private void InserirNaoCheio(NoBTree<T> no, T objeto)
        {
            int i = no.NumChaves - 1;
            IComparable chaveObj = _chave(objeto);

            if (no.EhFolha)
            {
                while (i >= 0 && chaveObj.CompareTo(_chave(no.Chaves[i]!)) < 0)
                {
                    no.Chaves[i + 1] = no.Chaves[i];
                    i--;
                }
                no.Chaves[i + 1] = objeto;
                no.NumChaves++;
            }
            else
            {
                while (i >= 0 && chaveObj.CompareTo(_chave(no.Chaves[i]!)) < 0)
                    i--;
                i++;

                if (no.Filhos[i]!.NumChaves == 2 * _t - 1)
                {
                    DividirFilho(no, i, no.Filhos[i]!);
                    if (chaveObj.CompareTo(_chave(no.Chaves[i]!)) > 0)
                        i++;
                }
                InserirNaoCheio(no.Filhos[i]!, objeto);
            }
        }

        private void DividirFilho(NoBTree<T> pai, int i, NoBTree<T> cheio)
        {
            var novo = new NoBTree<T>(cheio.EhFolha, _t);
            novo.NumChaves = _t - 1;

            for (int j = 0; j < _t - 1; j++)
                novo.Chaves[j] = cheio.Chaves[j + _t];

            if (!cheio.EhFolha)
                for (int j = 0; j < _t; j++)
                    novo.Filhos[j] = cheio.Filhos[j + _t];

            cheio.NumChaves = _t - 1;

            for (int j = pai.NumChaves; j >= i + 1; j--)
                pai.Filhos[j + 1] = pai.Filhos[j];

            pai.Filhos[i + 1] = novo;

            for (int j = pai.NumChaves - 1; j >= i; j--)
                pai.Chaves[j + 1] = pai.Chaves[j];

            pai.Chaves[i] = cheio.Chaves[_t - 1];
            pai.NumChaves++;
        }

        public List<T> EmOrdem()
        {
            var resultado = new List<T>();
            EmOrdemRecursivo(_raiz, resultado);
            return resultado;
        }

        private void EmOrdemRecursivo(NoBTree<T>? no, List<T> resultado)
        {
            if (no == null) return;
            for (int i = 0; i < no.NumChaves; i++)
            {
                if (!no.EhFolha) EmOrdemRecursivo(no.Filhos[i], resultado);
                resultado.Add(no.Chaves[i]!);
            }
            if (!no.EhFolha) EmOrdemRecursivo(no.Filhos[no.NumChaves], resultado);
        }

        public int Altura()
        {
            int h = 0;
            var no = _raiz;
            while (no != null && !no.EhFolha) { h++; no = no.Filhos[0]; }
            return h + 1;
        }
    }

    public class NoBTree<T>
    {
        public bool EhFolha { get; }
        public int NumChaves { get; set; }
        public T?[] Chaves { get; }
        public NoBTree<T>?[] Filhos { get; }

        public NoBTree(bool ehFolha, int grauMinimo = 3)
        {
            EhFolha = ehFolha;
            Chaves = new T?[2 * grauMinimo - 1];
            Filhos = new NoBTree<T>?[2 * grauMinimo];
        }
    }
}
