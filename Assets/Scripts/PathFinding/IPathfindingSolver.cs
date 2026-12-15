using ED262C;
using System;
using UnityEngine;
namespace ED262C
{
    public interface IPathfindingSolver<T>
    {
        public ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> GetAllShortestPaths(GraphNode<T> origin, IGraph<GraphNode<T>> graph);
        public ISimpleList<GraphNode<T>> GetShortestPath(GraphNode<T> origin, GraphNode<T> destination, IGraph<GraphNode<T>> graph);
    }
}
