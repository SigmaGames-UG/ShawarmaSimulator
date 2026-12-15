using UnityEngine;

public class ClientePathMovement : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float speed = 10f;

    private Transform[] path;
    private int nextWaypoint;
    private System.Action onArrival;
    private IGraph<Transform> pendingGraph;
    private Transform pendingDestination;
    public Transform CurrentNode { get; private set; }
    public bool IsMoving => path != null;
    public void InitializeAt(Transform node) => CurrentNode = node;


    public bool TryMoveTo(
        IGraph<Transform> graph, Transform start, Transform destination, System.Action onArrival = null)
    {
        // Finish the current edge before changing route; do not cut through walls.
        Transform origin = IsMoving ? path[nextWaypoint] : CurrentNode != null ? CurrentNode : start;
        if (origin == null || destination == null || !Dijkstra.TryFindPath(graph, origin, destination, out Transform[] route))
            return false;

        this.onArrival = onArrival;
        if (IsMoving)
        {
            pendingGraph = graph;
            pendingDestination = destination;
        }
        else
        {
            CurrentNode = origin;
            path = route;
            nextWaypoint = 0;
        }
        return true;
    }

    private void Update()
    {
        if (path == null || nextWaypoint >= path.Length)
            return;

        Vector3 target = path[nextWaypoint].position;
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        transform.position = Vector3.MoveTowards(
            transform.position, target, speed * Time.deltaTime);

        if ((transform.position - target).sqrMagnitude <= 0.0001f)
        {
            CurrentNode = path[nextWaypoint];
            if (pendingDestination != null)
            {
                Transform destination = pendingDestination;
                pendingDestination = null;
                if (!Dijkstra.TryFindPath(pendingGraph, CurrentNode, destination, out path))
                {
                    path = null;
                    onArrival = null;
                    Debug.LogError("Route no longer available.", this);
                    return;
                }
                nextWaypoint = 0;
                return;
            }
            nextWaypoint++;

            if (nextWaypoint == path.Length)
            {
                path = null;
                System.Action callback = onArrival;
                onArrival = null;
                callback?.Invoke();
            }
        }
    }

    private void OnDisable()
    {
        path = null;
        onArrival = null;
        CurrentNode = null;
        pendingDestination = null;
        pendingGraph = null;
    }
}
