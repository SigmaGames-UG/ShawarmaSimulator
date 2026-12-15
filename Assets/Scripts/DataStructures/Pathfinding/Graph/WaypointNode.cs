using System;
using UnityEngine;

public class WaypointNode : MonoBehaviour
{
    [Serializable]
    public class Connection
    {
        public WaypointNode destination;
        [Min(0)] public int weight = 1;
        public bool bidirectional = true;
    }
    public Connection[] connections = new Connection[0];

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 1f);
        foreach (Connection connection in connections)
            if (connection.destination != null)
                Gizmos.DrawLine(transform.position, connection.destination.transform.position);
    }
}
