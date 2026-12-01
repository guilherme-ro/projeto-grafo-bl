using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_grafos_bl.Structures
{
    /// <summary>
    /// Implementação de um Grafo Não-Direcionado utilizando Lista de Adjacência.
    /// Usamos Generics (<T>) para permitir vértices de qualquer tipo não-nulo (string, int, etc.).
    /// </summary>
    public class Graph<T> where T : notnull
    {
        // Dictionary armazena cada vértice como chave e um HashSet (sem duplicatas) com seus vizinhos.
        private readonly Dictionary<T, HashSet<T>> _adjacencyList;

        public Graph()
        {
            _adjacencyList = new Dictionary<T, HashSet<T>>();
        }

        /// <summary>
        /// Adiciona um novo vértice (usuário/nó) ao grafo.
        /// </summary>
        public bool AddVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
            {
                _adjacencyList[vertex] = new HashSet<T>();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Cria uma aresta (conexão bidirecional) entre dois vértices.
        /// </summary>
        public bool AddEdge(T vertex1, T vertex2)
        {
            if (EqualityComparer<T>.Default.Equals(vertex1, vertex2))
                return false;

            if (!_adjacencyList.ContainsKey(vertex1)) AddVertex(vertex1);
            if (!_adjacencyList.ContainsKey(vertex2)) AddVertex(vertex2);

            _adjacencyList[vertex1].Add(vertex2);
            _adjacencyList[vertex2].Add(vertex1);
            return true;
        }

        /// <summary>
        /// Remove um vértice e limpa todas as arestas conectadas a ele nos outros nós.
        /// </summary>
        public bool RemoveVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
                return false;

            foreach (var neighbor in _adjacencyList[vertex])
            {
                _adjacencyList[neighbor].Remove(vertex);
            }

            _adjacencyList.Remove(vertex);
            return true;
        }

        /// <summary>
        /// Algoritmo BFS (Breadth-First Search / Busca em Largura).
        /// Encontra o menor caminho (menor número de saltos/graus de separação) entre dois vértices.
        /// </summary>
        public List<T>? FindShortestPath(T start, T target)
        {
            if (!_adjacencyList.ContainsKey(start) || !_adjacencyList.ContainsKey(target))
                return null;

            var queue = new Queue<T>();
            queue.Enqueue(start);

            var visited = new HashSet<T> { start };
            var predecessors = new Dictionary<T, T?>
            {
                [start] = default
            };

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (EqualityComparer<T>.Default.Equals(current, target))
                {
                    var path = new List<T>();
                    T? step = target;

                    while (step != null && !EqualityComparer<T>.Default.Equals(step, default))
                    {
                        path.Add(step);
                        predecessors.TryGetValue(step, out step);
                    }

                    path.Reverse();
                    return path;
                }

                foreach (var neighbor in _adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        predecessors[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Sugere conexões de 2º grau ("Amigos de amigos" que ainda não são amigos diretos).
        /// </summary>
        public List<T> RecommendConnections(T vertex)
        {
            var recommendations = new HashSet<T>();

            if (!_adjacencyList.TryGetValue(vertex, out var directFriends))
                return new List<T>();

            foreach (var friend in directFriends)
            {
                foreach (var friendOfFriend in _adjacencyList[friend])
                {
                    if (!EqualityComparer<T>.Default.Equals(friendOfFriend, vertex) &&
                        !directFriends.Contains(friendOfFriend))
                    {
                        recommendations.Add(friendOfFriend);
                    }
                }
            }

            return recommendations.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Retorna uma cópia segura da Lista de Adjacência atual.
        /// </summary>
        public Dictionary<T, List<T>> GetAdjacencySnapshot()
        {
            return _adjacencyList.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.OrderBy(x => x).ToList()
            );
        }
    }
}
