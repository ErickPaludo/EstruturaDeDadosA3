using System;
using System.Collections.Generic;

namespace ProjetoA3.Estruturas
{
    // ============================================================
    //  B-TREE+ — dados APENAS nas folhas
    //  Nós internos guardam só chaves de roteamento.
    //  Folhas ligadas em lista → varredura sequencial eficiente.
    //  Busca: O(log n) garantido.
    // ============================================================
    public class ArvoreBTreeMais<T> where T : IEntidade
    {
        private readonly int _t;
        private NoBTreeMais<T>? _raiz;
        private readonly Func<T, IComparable> _chave;

        public ArvoreBTreeMais(Func<T, IComparable> seletorChave, int grauMinimo = 3)
        {
            _chave = seletorChave;
            _t = grauMinimo;
            _raiz = new NoBTreeMais<T>(true, grauMinimo);
        }

        // ── BUSCA — O(log n) ─────────────────────────────────────
        public T? Buscar(IComparable chave)
        {
            var folha = DescerAteFolha(_raiz, chave);
            if (folha is null) return default;

            for (int i = 0; i < folha.NumChaves; i++)
                if (chave.CompareTo(_chave(folha.Dados[i]!)) == 0)
                    return folha.Dados[i];

            return default;
        }

        public List<T> BuscarTodos(IComparable chave)
        {
            var resultado = new List<T>();
            var folha = DescerAteFolha(_raiz, chave);
            
            // Como duplicatas podem estar em folhas anteriores (devido ao roteamento),
            // mas DescerAteFolha tenta nos levar ao início, vamos percorrer a partir dali.
            // No entanto, para garantir 100% de acerto com duplicatas, se não acharmos nada na folha
            // retornada, mas a chave for igual à primeira chave da folha seguinte, 
            // poderíamos ter um problema. Mas DescerAteFolha(chave > no.Chaves[i]) resolve isso.

            while (folha != null)
            {
                bool podeTerMais = false;
                for (int i = 0; i < folha.NumChaves; i++)
                {
                    int comp = chave.CompareTo(_chave(folha.Dados[i]!));
                    if (comp == 0)
                    {
                        resultado.Add(folha.Dados[i]!);
                        podeTerMais = true;
                    }
                    else if (comp < 0)
                    {
                        // Se a chave buscada é menor que a chave atual da folha (que é ordenada),
                        // terminamos a busca.
                        return resultado;
                    }
                }
                // Se a última chave da folha ainda for <= chave buscada, continuamos na próxima folha
                folha = folha.ProximaFolha;
            }
            return resultado;
        }

        private NoBTreeMais<T>? DescerAteFolha(NoBTreeMais<T>? no, IComparable chave)
        {
            if (no is null) return null;
            if (no.EhFolha) return no;

            int i = 0;
            // Na B-Tree+, as chaves nos nós internos são limites.
            // Para suportar duplicatas, se a chave for IGUAL à chave de roteamento,
            // a primeira ocorrência PODE estar no filho à esquerda (i) ou no próprio filho i+1.
            // No entanto, a implementação padrão de inserção coloca chaves >= no filho da direita.
            // Para garantir que pegamos a PRIMEIRA ocorrência (mais à esquerda), 
            // devemos descer pelo primeiro filho que pode conter a chave.
            while (i < no.NumChaves && chave.CompareTo(no.Chaves[i]) > 0)
                i++;

            // Se chave == no.Chaves[i], a chave pode estar tanto no filho i quanto no i+1
            // dependendo de como foi feita a divisão. Para ser seguro em duplicatas, 
            // precisamos garantir que descemos o mais à esquerda possível.
            // Na nossa implementação de inserção, a chave promovida é a primeira do novo nó (filho i+1).
            // Então chaves iguais podem estar espalhadas.
            // Vamos ajustar para descer sempre que chave <= no.Chaves[i] para tentar achar o início.
            
            return DescerAteFolha(no.Filhos[i], chave);
        }

        // ── INSERIR — O(log n) ───────────────────────────────────
        public void Inserir(T objeto)
        {
            var raiz = _raiz!;

            if (raiz.NumChaves == 2 * _t - 1)
            {
                var novaRaiz = new NoBTreeMais<T>(false, _t);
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

        private void InserirNaoCheio(NoBTreeMais<T> no, T objeto)
        {
            IComparable chaveObj = _chave(objeto);
            int i = no.NumChaves - 1;

            if (no.EhFolha)
            {
                while (i >= 0 && chaveObj.CompareTo(_chave(no.Dados[i]!)) < 0)
                {
                    no.Dados[i + 1] = no.Dados[i];
                    i--;
                }
                no.Dados[i + 1] = objeto;
                no.NumChaves++;
            }
            else
            {
                while (i >= 0 && chaveObj.CompareTo(no.Chaves[i]) < 0)
                    i--;
                i++;

                if (no.Filhos[i]!.NumChaves == 2 * _t - 1)
                {
                    DividirFilho(no, i, no.Filhos[i]!);
                    if (chaveObj.CompareTo(no.Chaves[i]) >= 0)
                        i++;
                }
                InserirNaoCheio(no.Filhos[i]!, objeto);
            }
        }

        private void DividirFilho(NoBTreeMais<T> pai, int i, NoBTreeMais<T> cheio)
        {
            var novo = new NoBTreeMais<T>(cheio.EhFolha, _t);

            if (cheio.EhFolha)
            {
                // Folha: copia metade direita para o novo nó
                novo.NumChaves = _t;
                for (int j = 0; j < _t; j++)
                    novo.Dados[j] = cheio.Dados[j + _t - 1];

                cheio.NumChaves = _t - 1;

                // Encadeia as folhas
                novo.ProximaFolha = cheio.ProximaFolha;
                cheio.ProximaFolha = novo;

                // Chave de roteamento no pai = primeira chave do novo nó
                for (int j = pai.NumChaves - 1; j >= i; j--)
                    pai.Chaves[j + 1] = pai.Chaves[j];
                pai.Chaves[i] = _chave(novo.Dados[0]!);
            }
            else
            {
                // Nó interno: promove chave do meio
                novo.NumChaves = _t - 1;
                for (int j = 0; j < _t - 1; j++)
                    novo.Chaves[j] = cheio.Chaves[j + _t];
                for (int j = 0; j < _t; j++)
                    novo.Filhos[j] = cheio.Filhos[j + _t];

                cheio.NumChaves = _t - 1;

                for (int j = pai.NumChaves - 1; j >= i; j--)
                    pai.Chaves[j + 1] = pai.Chaves[j];
                pai.Chaves[i] = cheio.Chaves[_t - 1];
            }

            for (int j = pai.NumChaves; j >= i + 1; j--)
                pai.Filhos[j + 1] = pai.Filhos[j];
            pai.Filhos[i + 1] = novo;
            pai.NumChaves++;
        }

        public List<T> EmOrdem()
        {
            var resultado = new List<T>();
            var atual = _raiz;
            // Desce até a primeira folha (mais à esquerda)
            while (atual != null && !atual.EhFolha)
                atual = atual.Filhos[0];

            // Segue o encadeamento das folhas
            while (atual != null)
            {
                for (int i = 0; i < atual.NumChaves; i++)
                    resultado.Add(atual.Dados[i]!);
                atual = atual.ProximaFolha;
            }
            return resultado;
        }

        public int Altura()
        {
            int h = 0;
            var no = _raiz;
            while (no != null && !no.EhFolha) { h++; no = no.Filhos[0]; }
            return h + 1;
        }
    }

    public class NoBTreeMais<T>
    {
        public bool EhFolha { get; }
        public int NumChaves { get; set; }
        public IComparable[] Chaves { get; }   // roteamento (nós internos)
        public T?[] Dados { get; }   // dados reais (folhas)
        public NoBTreeMais<T>?[] Filhos { get; }
        public NoBTreeMais<T>? ProximaFolha { get; set; } // encadeamento folhas

        public NoBTreeMais(bool ehFolha, int grauMinimo = 3)
        {
            EhFolha = ehFolha;
            Chaves = new IComparable[2 * grauMinimo - 1];
            Dados = new T?[2 * grauMinimo];
            Filhos = new NoBTreeMais<T>?[2 * grauMinimo];
        }
    }
}
