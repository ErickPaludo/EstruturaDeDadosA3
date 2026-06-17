using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoCategorias
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Titulo { get; set; }

        public Categoria(int id, string titulo)
        {
            Id = id;
            Titulo = titulo;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Título: {Titulo}";
        }
    }

    public static class Algoritmos
    {
        // --- BUSCA LINEAR ---
        public static Categoria BuscaLinear(List<Categoria> categorias, string titulo)
        {
            foreach (var cat in categorias)
            {
                if (cat.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                    return cat;
            }
            return null;
        }

        // --- ORDENAÇÃO ---

        // Bubble Sort
        public static void BubbleSort(List<Categoria> list)
        {
            int n = list.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(list[j].Titulo, list[j + 1].Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        var temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        // Merge Sort
        public static void MergeSort(List<Categoria> list)
        {
            if (list.Count <= 1) return;

            int mid = list.Count / 2;
            List<Categoria> left = new List<Categoria>(list.GetRange(0, mid));
            List<Categoria> right = new List<Categoria>(list.GetRange(mid, list.Count - mid));

            MergeSort(left);
            MergeSort(right);

            Merge(list, left, right);
        }

        private static void Merge(List<Categoria> list, List<Categoria> left, List<Categoria> right)
        {
            int i = 0, j = 0, k = 0;
            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].Titulo, right[j].Titulo, StringComparison.OrdinalIgnoreCase) <= 0)
                    list[k++] = left[i++];
                else
                    list[k++] = right[j++];
            }
            while (i < left.Count) list[k++] = left[i++];
            while (j < right.Count) list[k++] = right[j++];
        }

        // Quick Sort
        public static void QuickSort(List<Categoria> list, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(list, low, high);
                QuickSort(list, low, pi - 1);
                QuickSort(list, pi + 1, high);
            }
        }

        private static int Partition(List<Categoria> list, int low, int high)
        {
            string pivot = list[high].Titulo;
            int i = (low - 1);
            for (int j = low; j < high; j++)
            {
                if (string.Compare(list[j].Titulo, pivot, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    i++;
                    var temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }
            var temp2 = list[i + 1];
            list[i + 1] = list[high];
            list[high] = temp2;
            return i + 1;
        }
    }

    // --- ESTRUTURAS DE DADOS INDEXADAS (Implementação Manual) ---

    // Hash Table (com tratamento de colisão por encadeamento)
    public class HashTableSearch
    {
        private LinkedList<Categoria>[] _table;
        private int _capacity;

        public HashTableSearch(int capacity, List<Categoria> data)
        {
            _capacity = capacity;
            _table = new LinkedList<Categoria>[_capacity];
            for (int i = 0; i < _capacity; i++)
            {
                _table[i] = new LinkedList<Categoria>();
            }

            foreach (var item in data)
            {
                Insert(item);
            }
        }

        private int GetHash(string key)
        {
            return Math.Abs(key.ToLower().GetHashCode() % _capacity);
        }

        public void Insert(Categoria item)
        {
            int hash = GetHash(item.Titulo);
            // Evita duplicatas, embora o foco seja busca
            if (!_table[hash].Any(c => c.Titulo.Equals(item.Titulo, StringComparison.OrdinalIgnoreCase)))
            {
                _table[hash].AddLast(item);
            }
        }

        public Categoria? Search(string titulo)
        {
            int hash = GetHash(titulo);
            foreach (var cat in _table[hash])
            {
                if (cat.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                    return cat;
            }
            return null;
        }
    }

    // Binary Search Tree (BST) - Implementação manual
    public class BSTSearch
    {
        private class Node
        {
            public Categoria? Data;
            public Node? Left, Right;
            public Node(Categoria data) { Data = data; Left = null; Right = null; }
        }
        private Node? root;

        public BSTSearch(List<Categoria> data)
        {
            root = null;
            foreach (var item in data) Insert(item);
        }

        public void Insert(Categoria data)
        {
            root = InsertRec(root, data);
        }

        private Node InsertRec(Node node, Categoria data)
        {
            if (node == null) return new Node(data);
            int cmp = string.Compare(data.Titulo, node.Data.Titulo, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0) node.Left = InsertRec(node.Left, data);
            else if (cmp > 0) node.Right = InsertRec(node.Right, data);
            // Se cmp == 0, a categoria já existe (ou é tratada como duplicata, ignorada aqui)
            return node;
        }

        public Categoria? Search(string titulo)
        {
            return SearchRec(root, titulo);
        }

        private Categoria? SearchRec(Node? node, string titulo)
        {
            if (node == null) return null;
            int cmp = string.Compare(titulo, node.Data.Titulo, StringComparison.OrdinalIgnoreCase);
            if (cmp == 0) return node.Data;
            return cmp < 0 ? SearchRec(node.Left, titulo) : SearchRec(node.Right, titulo);
        }
    }

    // B-Tree (Simplificada para fins de demonstração e busca)
    // Uma implementação completa de B-Tree é complexa e exige múltiplos arquivos e lógica de balanceamento.
    // Esta versão simula a busca em uma estrutura de árvore balanceada com nós contendo múltiplos elementos.
    public class BTreeSearch
    {
        private class BTreeNode
        {
            public List<string> Keys { get; set; } // Títulos das categorias
            public List<Categoria> Values { get; set; } // Categorias associadas aos títulos
            public List<BTreeNode> Children { get; set; } // Ponteiros para nós filhos
            public bool IsLeaf { get; set; }

            public BTreeNode(bool isLeaf)
            {
                Keys = new List<string>();
                Values = new List<Categoria>();
                Children = new List<BTreeNode>();
                IsLeaf = isLeaf;
            }
        }

        private BTreeNode? root;
        private int _t; // Grau mínimo (ordem da árvore é 2t-1 ou 2t)

        public BTreeSearch(int t, List<Categoria> data)
        {
            _t = t;
            root = new BTreeNode(true);
            // Para simplificar, vamos apenas inserir os dados na árvore de forma "ordenada" para busca
            // Uma inserção real em B-Tree envolve split e merge de nós.
            // Aqui, vamos apenas popular os nós de forma que a busca funcione.
            // Para uma implementação acadêmica completa, a inserção seria muito mais complexa.
            foreach (var item in data.OrderBy(c => c.Titulo, StringComparer.OrdinalIgnoreCase))
            {
                InsertSimplified(item);
            }
        }

        // Inserção simplificada para fins de busca, não uma inserção real de B-Tree com balanceamento.
        private void InsertSimplified(Categoria item)
        {
            // Encontra o nó folha onde o item deveria estar
            BTreeNode current = root;
            while (!current.IsLeaf)
            {
                int i = 0;
                while (i < current.Keys.Count && string.Compare(item.Titulo, current.Keys[i], StringComparison.OrdinalIgnoreCase) > 0)
                {
                    i++;
                }
                current = current.Children[i];
            }

            // Insere no nó folha (sem split/merge)
            int insertIndex = 0;
            while (insertIndex < current.Keys.Count && string.Compare(item.Titulo, current.Keys[insertIndex], StringComparison.OrdinalIgnoreCase) > 0)
            {
                insertIndex++;
            }
            if (!current.Keys.Contains(item.Titulo, OrdinalIgnoreCaseComparer.Instance))
            {
                current.Keys.Insert(insertIndex, item.Titulo);
                current.Values.Insert(insertIndex, item);
            }
        }

        public Categoria? Search(string titulo)
        {
            return SearchRec(root, titulo);
        }

        private Categoria? SearchRec(BTreeNode node, string titulo)
        {
            int i = 0;
            while (i < node.Keys.Count && string.Compare(titulo, node.Keys[i], StringComparison.OrdinalIgnoreCase) > 0)
            {
                i++;
            }

            if (i < node.Keys.Count && string.Compare(titulo, node.Keys[i], StringComparison.OrdinalIgnoreCase) == 0)
            {
                return node.Values[i];
            }

            if (node.IsLeaf)
            {
                return null;
            }
            else
            {
                return SearchRec(node.Children[i], titulo);
            }
        }
    }

    // Helper para StringComparer em Contains
    public class OrdinalIgnoreCaseComparer : IEqualityComparer<string>
    {
        public static readonly OrdinalIgnoreCaseComparer Instance = new OrdinalIgnoreCaseComparer();
        public bool Equals(string x, string y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode(string obj) => obj.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }

    // B-Tree+ (Simplificada para fins de demonstração e busca)
    // Similar à B-Tree, mas com todos os dados nas folhas e ponteiros entre folhas.
    // Esta versão simula a busca e a estrutura de folhas encadeadas.
    public class BTreePlusSearch
    {
        private class BPlusTreeNode
        {
            public List<string> Keys { get; set; }
            public List<Categoria> Values { get; set; } // Apenas em nós folha
            public List<BPlusTreeNode> Children { get; set; }
            public BPlusTreeNode? NextLeaf { get; set; } // Ponteiro para a próxima folha
            public bool IsLeaf { get; set; }

            public BPlusTreeNode(bool isLeaf)
            {
                Keys = new List<string>();
                Values = new List<Categoria>();
                Children = new List<BPlusTreeNode>();
                IsLeaf = isLeaf;
                NextLeaf = null;
            }
        }

        private BPlusTreeNode? root;
        private int _t; // Grau mínimo

        public BTreePlusSearch(int t, List<Categoria> data)
        {
            _t = t;
            root = new BPlusTreeNode(true);
            // Para simplificar, vamos apenas inserir os dados nas folhas de forma "ordenada" para busca
            // Uma inserção real em B+Tree envolve split e merge de nós e folhas, e atualização de índices.
            // Aqui, vamos apenas popular os nós de forma que a busca funcione e as folhas estejam encadeadas.
            var sortedData = data.OrderBy(c => c.Titulo, StringComparer.OrdinalIgnoreCase).ToList();

            // Cria as folhas e as encadeia
            BPlusTreeNode currentLeaf = null;
            foreach (var item in sortedData)
            {
                if (currentLeaf == null || currentLeaf.Keys.Count >= (2 * _t - 1)) // Capacidade do nó folha
                {
                    var newLeaf = new BPlusTreeNode(true);
                    if (currentLeaf != null) currentLeaf.NextLeaf = newLeaf;
                    else root = newLeaf; // Primeira folha é a raiz inicial (se só tiver uma camada)
                    currentLeaf = newLeaf;
                }
                currentLeaf.Keys.Add(item.Titulo);
                currentLeaf.Values.Add(item);
            }

            // Se houver muitas folhas, criar nós internos para indexar (simplificado)
            if (sortedData.Count > (2 * _t - 1))
            {
                // Esta parte é altamente simplificada e não representa uma construção de B+Tree real.
                // Apenas para ter um nó raiz não-folha apontando para as folhas.
                BPlusTreeNode newRoot = new BPlusTreeNode(false);
                BPlusTreeNode tempLeaf = root;
                while (tempLeaf != null)
                {
                    newRoot.Keys.Add(tempLeaf.Keys.First()); // Promove a primeira chave de cada folha
                    newRoot.Children.Add(tempLeaf);
                    tempLeaf = tempLeaf.NextLeaf;
                }
                root = newRoot;
            }
        }

        public Categoria? Search(string titulo)
        {
            return SearchRec(root, titulo);
        }

        private Categoria? SearchRec(BPlusTreeNode node, string titulo)
        {
            if (node.IsLeaf)
            {
                int i = 0;
                while (i < node.Keys.Count && string.Compare(titulo, node.Keys[i], StringComparison.OrdinalIgnoreCase) > 0)
                {
                    i++;
                }
                if (i < node.Keys.Count && string.Compare(titulo, node.Keys[i], StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return node.Values[i];
                }
                return null;
            }
            else // Nó interno
            {
                int i = 0;
                while (i < node.Keys.Count && string.Compare(titulo, node.Keys[i], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    i++;
                }
                return SearchRec(node.Children[i], titulo);
            }
        }
    }
}
