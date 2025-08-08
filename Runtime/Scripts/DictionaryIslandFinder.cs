using System.Collections.Generic;

namespace NikosAssets.TileJoints
{
public class DictionaryIslandFinder<T>
{
    public List<Dictionary<T, List<T>>> FindConnectionIslands(Dictionary<T, List<T>> connectionMatrix)
    {
        Dictionary<T, T> parent = new Dictionary<T, T>();
        
        // Initialize parent map
        foreach (var key in connectionMatrix.Keys)
        {
            parent[key] = key;
        }

        // Union operation for each connection
        foreach (var (key, neighbors) in connectionMatrix)
        {
            foreach (var neighbor in neighbors)
            {
                if (!parent.ContainsKey(neighbor))
                {
                    parent[neighbor] = neighbor;
                }

                Union(parent, key, neighbor);
            }
        }

        // Group by connected components
        Dictionary<T, List<T>> groups = new Dictionary<T, List<T>>();
        foreach (var key in connectionMatrix.Keys)
        {
            T root = Find(parent, key);
            if (!groups.ContainsKey(root))
            {
                groups[root] = new List<T>();
            }
            groups[root].Add(key);
        }

        // Build the islands
        List<Dictionary<T, List<T>>> islands = new List<Dictionary<T, List<T>>>();
        foreach (var group in groups)
        {
            Dictionary<T, List<T>> island = new Dictionary<T, List<T>>();
            foreach (var key in group.Value)
            {
                island[key] = connectionMatrix.ContainsKey(key)
                    ? new List<T>(connectionMatrix[key])
                    : new List<T>();
            }
            islands.Add(island);
        }

        return islands;
    }

    private T Find(Dictionary<T, T> parent, T node)
    {
        if (!parent[node].Equals(node))
        {
            parent[node] = Find(parent, parent[node]); // Path compression
        }
        return parent[node];
    }

    private void Union(Dictionary<T, T> parent, T node1, T node2)
    {
        T root1 = Find(parent, node1);
        T root2 = Find(parent, node2);

        if (!root1.Equals(root2))
        {
            parent[root2] = root1; // Union the roots
        }
    }
}
}

