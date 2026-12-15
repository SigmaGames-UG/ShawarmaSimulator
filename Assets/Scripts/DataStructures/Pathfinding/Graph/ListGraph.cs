using ED262C;
using UnityEngine;

public class ListGraph<T> : IGraph<T>
{
    SimpleArrayDictionary<T, SimpleArrayList<Edge<T>>> adjacencyList;




    public ListGraph()
    {
        adjacencyList = new SimpleArrayDictionary<T, SimpleArrayList<Edge<T>>>();

    }

    public ISimpleList<T> Vertices => GetVertices();

    private ISimpleList<T> GetVertices()
    {
        ISimpleList<T> vertices = new SimpleArrayList<T>(adjacencyList.Keys());
        return vertices;
    }


    public bool AddEdge(T from, T to, int weight)
    {
        AddVertex(from);
        AddVertex(to);

        Edge<T> edge = GetEdge(from, to);
        if (edge == null)
        {
            adjacencyList[from].Add(new Edge<T>(to, weight));
            return true;
        }
        if (edge.weight != weight)
        {
            edge.weight = weight;
            return true;
        }
        return false;
    }

    public bool AddVertex(T vertex)
    {
        return adjacencyList.TryAdd(vertex, new SimpleArrayList<Edge<T>>());
    }

    public bool ContainsEdge(T from, T to) => GetEdge(from, to) != null;

    public bool ContainsVertex(T vertex) => adjacencyList.ContainsKey(vertex);

    public ISimpleList<Edge<T>> GetNeighbors(T vertex)
    {
        if (!ContainsVertex(vertex)) return null;
        return adjacencyList[vertex];
    }

    public int GetWeight(T from, T to)
    {
        Edge<T> edge = GetEdge(from, to);
        return edge == null ? -1 : edge.weight;
    }

    public bool RemoveEdge(T from, T to)
    {
        //Si no esta el nodo origen, no se puede remover
        if (!ContainsVertex(from)) return false;

        //Se busca el nodo a remover
        Edge<T> edge = GetEdge(from, to);
        if (edge == null) return false;

        //Si estan ambos, lo removemos y devolvemos true
        adjacencyList[from].Remove(edge);
        return true;
    }

    public bool RemoveVertex(T vertex)
    {
        if (!ContainsVertex(vertex)) return false;

        for (int i = 0; i < Vertices.Count; i++)
        {
            if (Vertices[i].Equals(vertex)) continue;
            RemoveEdge(Vertices[i], vertex);
        }
        return adjacencyList.Remove(vertex);
    }

    Edge<T> GetEdge(T from, T to)
    {
        if (!adjacencyList.ContainsKey(from)) return null;

        SimpleArrayList<Edge<T>> neighborsEdges = adjacencyList[from];

        for (int i = 0; i < neighborsEdges.Count; i++)
        {
            if (neighborsEdges[i].to.Equals(to)) return neighborsEdges[i];
        }
        return null;
    }
}
