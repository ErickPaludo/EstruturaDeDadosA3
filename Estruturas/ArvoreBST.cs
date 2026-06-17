using System;
using System.Collections.Generic;

namespace ProjetoA3.Estruturas
{
    public class NoArvore<T>
    {
        public T Dados { get; set; }
        public NoArvore<T>? Esquerda { get; set; }
        public NoArvore<T>? Direita { get; set; }
        public NoArvore(T dados) { Dados = dados; }
    }

    public class ArvoreBST<T> where T : IEntidade
    {
        private NoArvore<T>? _raiz;
        private readonly Func<T, IComparable> _seletorChave;

        public ArvoreBST(Func<T, IComparable> seletorChave) { _seletorChave = seletorChave; }

        public void Inserir(T objeto)
        {
            var novoNo = new NoArvore<T>(objeto);
            if (_raiz == null) { _raiz = novoNo; return; }
            IComparable chaveNova = _seletorChave(objeto);
            NoArvore<T> atual = _raiz;
            NoArvore<T> pai = null!;
            while (atual != null)
            {
                pai = atual;
                IComparable chaveAtual = _seletorChave(atual.Dados);
                // Para duplicatas, vamos padronizar: chaves IGUAIS vão para a ESQUERDA
                if (chaveNova.CompareTo(chaveAtual) <= 0) atual = atual.Esquerda!;
                else atual = atual.Direita!;
            }
            IComparable chavePai = _seletorChave(pai.Dados);
            if (chaveNova.CompareTo(chavePai) <= 0) pai.Esquerda = novoNo;
            else pai.Direita = novoNo;
        }

        public T? BuscarPorId(int id)
        {
            if (_raiz == null) return default;
            var pilha = new Stack<NoArvore<T>>();
            pilha.Push(_raiz);
            while (pilha.Count > 0)
            {
                var no = pilha.Pop();
                if (no.Dados.id == id) return no.Dados;
                if (no.Direita != null) pilha.Push(no.Direita);
                if (no.Esquerda != null) pilha.Push(no.Esquerda);
            }
            return default;
        }

        public List<T> BuscarPorFaixa(IComparable minimo, IComparable maximo)
        {
            var resultado = new List<T>();
            if (_raiz == null) return resultado;
            
            // Busca recursiva ou usando pilha para encontrar todos no intervalo [minimo, maximo]
            var pilha = new Stack<NoArvore<T>>();
            pilha.Push(_raiz);
            
            while (pilha.Count > 0)
            {
                var no = pilha.Pop();
                IComparable chave = _seletorChave(no.Dados);
                
                // Se a chave do nó está no intervalo, adicionamos
                if (chave.CompareTo(minimo) >= 0 && chave.CompareTo(maximo) <= 0)
                    resultado.Add(no.Dados);
                
                // Se a chave do nó é maior ou igual ao mínimo, pode haver mais à esquerda
                // (Lembrando que duplicatas de 'minimo' também estão à esquerda na nossa inserção)
                if (chave.CompareTo(minimo) >= 0 && no.Esquerda != null)
                    pilha.Push(no.Esquerda);
                    
                // Se a chave do nó é menor que o máximo, pode haver mais à direita
                if (chave.CompareTo(maximo) < 0 && no.Direita != null)
                    pilha.Push(no.Direita);
            }
            return resultado;
        }

        public int Altura()
        {
            if (_raiz == null) return 0;
            var fila = new Queue<(NoArvore<T> no, int nivel)>();
            fila.Enqueue((_raiz, 1));
            int alturaMax = 0;
            while (fila.Count > 0)
            {
                var (no, nivel) = fila.Dequeue();
                alturaMax = Math.Max(alturaMax, nivel);
                if (no.Esquerda != null) fila.Enqueue((no.Esquerda, nivel + 1));
                if (no.Direita != null) fila.Enqueue((no.Direita, nivel + 1));
            }
            return alturaMax;
        }

        public List<T> EmOrdem()
        {
            var resultado = new List<T>();
            if (_raiz == null) return resultado;
            var pilha = new Stack<NoArvore<T>>();
            var atual = _raiz;
            while (atual != null || pilha.Count > 0)
            {
                while (atual != null) { pilha.Push(atual); atual = atual.Esquerda; }
                atual = pilha.Pop();
                resultado.Add(atual.Dados);
                atual = atual.Direita;
            }
            return resultado;
        }
    }
}
