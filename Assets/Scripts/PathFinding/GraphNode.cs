using UnityEngine;
namespace ED262C
{
    public class GraphNode<T>
    {
        public T Value;
        public GraphNode(T value) => this.Value = value;
    }
}
