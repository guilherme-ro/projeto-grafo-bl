using System.Collections.Generic;
using projeto_grafos_bl.Structures;

namespace projeto_grafos_bl.Services
{
    /// <summary>
    /// Serviço Singleton que mantém o grafo compartilhado na memória do servidor.
    /// </summary>
    public class NetworkGraphService
    {
        private readonly Graph<string> _graph;
        private readonly object _lock = new();

        public NetworkGraphService()
        {
            _graph = new Graph<string>();
            SeedInitialData();
        }

        private void SeedInitialData()
        {
            _graph.AddEdge("Alice", "Bob");
            _graph.AddEdge("Bob", "Carlos");
            _graph.AddEdge("Alice", "Diana");
            _graph.AddEdge("Diana", "Eduardo");
            _graph.AddEdge("Carlos", "Eduardo");
        }

        public bool AddUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            lock (_lock)
            {
                return _graph.AddVertex(name.Trim());
            }
        }

        public bool ConnectUsers(string from, string to)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return false;
            lock (_lock)
            {
                return _graph.AddEdge(from.Trim(), to.Trim());
            }
        }

        public bool RemoveUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            lock (_lock)
            {
                return _graph.RemoveVertex(name.Trim());
            }
        }

        public List<string>? GetShortestPath(string from, string to)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return null;
            lock (_lock)
            {
                return _graph.FindShortestPath(from.Trim(), to.Trim());
            }
        }

        public List<string> GetRecommendations(string user)
        {
            if (string.IsNullOrWhiteSpace(user)) return new List<string>();
            lock (_lock)
            {
                return _graph.RecommendConnections(user.Trim());
            }
        }

        public Dictionary<string, List<string>> GetFullGraph()
        {
            lock (_lock)
            {
                return _graph.GetAdjacencySnapshot();
            }
        }
    }
}
