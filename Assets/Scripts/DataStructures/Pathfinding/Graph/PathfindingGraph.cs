using ED262C;
using UnityEngine;

public class PathfindingGraph : MonoBehaviour
{
    public Graph<Transform> Graph { get; private set; }
    [SerializeField] private Transform entrance;
    [Tooltip("Index 0 is the counter, followed by waiting positions.")]
    [SerializeField] private Transform[] queuePositions = new Transform[0];
    [SerializeField] private Transform[] chairs = new Transform[0];
    public Transform Spawn => entrance;
    public Transform Order => queuePositions.Length > 0 ? queuePositions[0] : null;
    public Transform[] QueuePositions => queuePositions;
    public Transform[] Chairs => chairs;

    private void Awake()
    {
        Graph = new Graph<Transform>(
            new SimpleLinkedDictionary<Transform, ISimpleList<Edge<Transform>>>(),
            () => new SimpleLinkedList<Edge<Transform>>());

        WaypointNode[] nodes = GetComponentsInChildren<WaypointNode>();
        foreach (WaypointNode node in nodes) Graph.AddVertex(node.transform);
        foreach (WaypointNode node in nodes)
            foreach (WaypointNode.Connection connection in node.connections)
            {
                if (connection.destination == null || !Graph.ContainsVertex(connection.destination.transform)) continue;
                int weight = Mathf.Max(0, connection.weight);
                Graph.AddEdge(node.transform, connection.destination.transform, weight);
                if (connection.bidirectional)
                    Graph.AddEdge(connection.destination.transform, node.transform, weight);
            }
        
    }
}
