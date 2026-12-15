using ED262C;
using System;
using UnityEngine;

public class DijkstraSolver<T> : IPathfindingSolver<T>
{

    public ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> GetAllShortestPaths(GraphNode<T> origin, IGraph<GraphNode<T>> graph)
    {
        ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> result = new SimpleArrayDictionary<GraphNode<T>, Edge<GraphNode<T>>>();

        //PriorityQueue para guardar los proximos a visitar y set para los visitados
        SimpleArrayPriorityQueue<GraphNode<T>> unvisited = new SimpleArrayPriorityQueue<GraphNode<T>>();
        SimpleArraySet<GraphNode<T>> visited = new SimpleArraySet<GraphNode<T>>();

        //Inicializamos la tabla
        GraphNode<T>[] vertices = graph.Vertices.ToArray();

        //Inicializamos la tabla con previo = null y costo infinito
        for(int i = 0; i< vertices.Length; i++)
        {
            result.Add(vertices[i], new Edge<GraphNode<T>>(null, int.MaxValue));
        }
        //El primer nodo no tiene costo
        result[origin].weight = 0;
        //Encolamos al primero con su peso
        unvisited.Enqueue(origin, result[origin].weight);


        //Mientras haya nodos por visitar, se sigue iterando
        while(!unvisited.IsEmpty)
        {
            //Primer nodo de la queue
            GraphNode<T> current = unvisited.Dequeue();

            //Si ya fue visitados, sigue de largo
            if (visited.Contains(current))
                continue;
            //Guardamos los vecinos del nodo
            ISimpleList<Edge<GraphNode<T>>> neighbors = graph.GetNeighbors(current);

            //REcorremos la lista de vecinos
            for (int i = 0;i< neighbors.Count;i++)
            {
                //Sumamos el costo total hasta el nodo actual, mas el costo de ese al vecino
                int totalWeight = result[current].weight + neighbors[i].weight;

                if(totalWeight < result[neighbors[i].to].weight)
                {
                    result[neighbors[i].to].weight = totalWeight;
                    result[neighbors[i].to].to = current;

                    unvisited.Enqueue(neighbors[i].to, totalWeight);
                }

            }
            visited.Add(current);
        }

        return result;
    }
    //Devuelve una lista y corta si encuentra destination
    public ISimpleList<GraphNode<T>> GetShortestPath(GraphNode<T> origin, GraphNode<T> destination ,IGraph<GraphNode<T>> graph)
    {

        ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table = new SimpleArrayDictionary<GraphNode<T>, Edge<GraphNode<T>>>();

        //PriorityQueue para guardar los proximos a visitar y set para los visitados
        SimpleArrayPriorityQueue<GraphNode<T>> unvisited = new SimpleArrayPriorityQueue<GraphNode<T>>();
        SimpleArraySet<GraphNode<T>> visited = new SimpleArraySet<GraphNode<T>>();

        //Inicializamos la tabla
        GraphNode<T>[] vertices = graph.Vertices.ToArray();

        //Inicializamos la tabla con previo = null y costo infinito
        for (int i = 0; i < vertices.Length; i++)
        {
            table.Add(vertices[i], new Edge<GraphNode<T>>(null, int.MaxValue));
        }

        //El primer nodo no tiene costo
        table[origin].weight = 0;
        //Encolamos al primero con su peso
        unvisited.Enqueue(origin, table[origin].weight);


        //Mientras haya nodos por visitar, se sigue iterando
        while (!unvisited.IsEmpty)
        {
            //Primer nodo de la queue
            GraphNode<T> current = unvisited.Dequeue();
            

            //Si ya fue visitados, sigue de largo
            if (visited.Contains(current))
                continue;


            if (current == destination)
            {
                break;
            }

            //Guardamos los vecinos del nodo
            ISimpleList<Edge<GraphNode<T>>> neighbors = graph.GetNeighbors(current);

            //REcorremos la lista de vecinos
            for (int i = 0; i < neighbors.Count; i++)
            {

                if (!table.ContainsKey(neighbors[i].to))
                {
                    Debug.LogError("Vecino inexistente: " + neighbors[i].to.Value);
                    return null;
                }
                //Sumamos el costo total hasta el nodo actual, mas el costo de ese al vecino
                int totalWeight = table[current].weight + neighbors[i].weight;

                if (totalWeight < table[neighbors[i].to].weight)
                {
                    table[neighbors[i].to].weight = totalWeight;
                    table[neighbors[i].to].to = current;

                    unvisited.Enqueue(neighbors[i].to, totalWeight);
                }

            }
            
            visited.Add(current);
        }

        return table[destination].weight == int.MaxValue? null : GeneratePath(destination, table);

    }
    private ISimpleList<GraphNode<T>> GeneratePath(GraphNode<T> destination, ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table)
    {
        ISimpleStack<GraphNode<T>> reversePath = new SimpleLinkedStack<GraphNode<T>>();
        GraphNode<T> current = destination;

        while (current != null)
        {
            reversePath.Push(current);
            current = table[current].to;
        }

        ISimpleList<GraphNode<T>> path = new SimpleArrayList<GraphNode<T>>(reversePath.Count);

        while (!reversePath.IsEmpty)
            path.Add(reversePath.Pop());

        return path;
    }


}
