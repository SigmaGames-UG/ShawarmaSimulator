using ED262C;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class ClienteQueue : MonoBehaviour
{
    public static ClienteQueue Instancia;

    [Header("Lista de Prefabs de Clientes")]
    [Tooltip("Arrastra aquí varios prefabs de personajes diferentes.")]
    [SerializeField] private Cliente[] listaPrefabsClientes = new Cliente[0];

    [SerializeField] private PathfindingGraph pathfinding;
    private readonly HashSet<Transform> sillasReservadas = new();

    [SerializeField] private Transform spawnPoint;

    DayObserver dayObserver = new DayObserver();
    HandObserver handObserver = new HandObserver();
    XPObserver xpObserver = new XPObserver();

    [Header("Configuración de Rotación del Modelo")]
    [SerializeField] private Vector3 rotacionExtraOffset = new Vector3(0f, 0f, 90f);

    [Header("Configuración de la Fila y Spawn")]
    public int maxClientesEnCola = 8;
    public float intervaloSpawn = 10f;
    [Range(0f, 1f)] public float probabilidadCompra = 0.7f;
    public float tiempoEsperaComprador = 30f;
    public float tiempoEsperaNoComprador = 5f;

    private float temporizadorSpawn = 0f;

    private float intervaloSpawnBase;
    private int maxClientesEnColaBase;
    private bool bonusBaileUsadoHoy = false;

    private ISimpleQueue<Cliente> clientQueue = new SimpleLinkedQueue<Cliente>();
    private ISimpleList<Cliente> listaClientesEnEspera = new SimpleArrayList<Cliente>();

    [Header("Interfaz de Usuario")]
    public TextMeshProUGUI textoPedidosUI;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);

        intervaloSpawnBase = intervaloSpawn;
        maxClientesEnColaBase = maxClientesEnCola;
    }

    private void Start() => ClientePool.Instancia?.Preparar(listaPrefabsClientes);

    private void Update()
    {
        if (EsLocalAbierto())
        {
            if (pathfinding != null && listaClientesEnEspera.Count < Mathf.Min(maxClientesEnCola, pathfinding.QueuePositions.Length))
            {
                temporizadorSpawn += Time.deltaTime;
                if (temporizadorSpawn >= intervaloSpawn)
                {
                    temporizadorSpawn = 0f;
                    CreateClientAutomatico();
                }
            }
        }

        ActualizarPantallaPedidos();
    }

    public bool TryEnviarASilla(Cliente cliente, out Transform sillaReservada)
    {
        sillaReservada = null;

        if (pathfinding == null || pathfinding.Graph == null
            || !cliente.TryGetComponent(out ClientePathMovement movement))
            return false;

        Transform origen = movement.CurrentNode != null ? movement.CurrentNode : pathfinding.Order;
        Transform mejorSilla = null;
        long menorCosto = long.MaxValue;

        foreach (Transform silla in pathfinding.Chairs)
        {
            if (silla == null || sillasReservadas.Contains(silla))
                continue;

            if (!Dijkstra.TryFindPath(pathfinding.Graph, origen, silla, out Transform[] ruta))
                continue;

            long costoTotal = 0;
            for (int i = 0; i < ruta.Length - 1; i++)
                costoTotal += pathfinding.Graph.GetWeight(ruta[i], ruta[i + 1]);

            if (costoTotal < menorCosto)
            {
                menorCosto = costoTotal;
                mejorSilla = silla;
            }
        }

        if (mejorSilla == null) return false;

        sillasReservadas.Add(mejorSilla);
        if (!movement.TryMoveTo(pathfinding.Graph, origen, mejorSilla, cliente.AlLlegarASilla))
        {
            sillasReservadas.Remove(mejorSilla);
            return false;
        }

        sillaReservada = mejorSilla;
        RemoverClienteDeCola(cliente);
        Debug.Log($"Silla elegida: {mejorSilla.name}. Costo total: {menorCosto}", cliente);
        return true;
    }

    public void LiberarSilla(Transform silla)
    {
        sillasReservadas.Remove(silla);
    }

    bool EsLocalAbierto()
    {
        if (DayManager.Instancia != null)
        {
            return DayManager.Instancia.EstaAbierto;
        }
        return true;
    }

    public void CreateClientAutomatico()
    {
        if (pathfinding == null || pathfinding.Graph == null || pathfinding.Spawn == null
            || ClientePool.Instancia == null || listaClientesEnEspera.Count >= Mathf.Min(maxClientesEnCola, pathfinding.QueuePositions.Length)) return;
        if (listaPrefabsClientes == null || listaPrefabsClientes.Length == 0 || spawnPoint == null) return;

        Cliente prefabAleatorio = listaPrefabsClientes[Random.Range(0, listaPrefabsClientes.Length)];
        if (prefabAleatorio == null) return;

        int indexEnFila = listaClientesEnEspera.Count;

        Transform destino = pathfinding.QueuePositions[indexEnFila];
        if (destino == null || !Dijkstra.TryFindPath(pathfinding.Graph, pathfinding.Spawn, destino, out _)) return;
        Vector3 posicionEnFila = pathfinding.Spawn.position;

        Quaternion rotacionFinal = spawnPoint.rotation * Quaternion.Euler(rotacionExtraOffset);

        Cliente newClient = ClientePool.Instancia.ObtenerCliente(prefabAleatorio, posicionEnFila, rotacionFinal);
        if (newClient == null) return;
        if (!newClient.TryGetComponent(out ClientePathMovement movement))
        {
            ClientePool.Instancia.DevolverCliente(newClient);
            Debug.LogError("Customer prefab needs ClientePathMovement.", prefabAleatorio);
            return;
        }
        movement.InitializeAt(pathfinding.Spawn);

        handObserver.Suscribir(newClient);
        dayObserver.Suscribir(newClient);
        xpObserver.Suscribir(newClient);

        clientQueue.Enqueue(newClient);
        listaClientesEnEspera.Add(newClient);

        newClient.miColaCliente = this;

        bool quiereComprar = Random.value <= probabilidadCompra;
        newClient.InicializarComportamiento(quiereComprar, tiempoEsperaComprador, tiempoEsperaNoComprador, () => {
            RemoverClienteDeCola(newClient);
        });

        EnviarAPosicion(newClient, indexEnFila);

        Debug.Log("Cliente automático añadido a la posición " + indexEnFila + " de la fila.");
    }
    public void ActivarBonusBaileDiario(float multiplicadorIntervalo, int clientesExtra)
    {
        // Solo permite activar el modificador 1 vez al día
        if (bonusBaileUsadoHoy)
        {
            Debug.Log("Ya usaste el bonus de baile por hoy. Puedes seguir bailando, pero sin efecto extra en clientes.");
            return;
        }

        bonusBaileUsadoHoy = true;
        intervaloSpawn = Mathf.Max(1f, intervaloSpawnBase * multiplicadorIntervalo);
        maxClientesEnCola = maxClientesEnColaBase + clientesExtra;

        Debug.Log($"¡Bonus de baile activado! Nuevo intervalo: {intervaloSpawn}s | Máx. clientes en fila: {maxClientesEnCola}");
    }

    public void ReiniciarBonusDiario()
    {
        bonusBaileUsadoHoy = false;
        intervaloSpawn = intervaloSpawnBase;
        maxClientesEnCola = maxClientesEnColaBase;
    }
    public void RemoverClienteDeCola(Cliente clienteAEliminar)
    {
        int indice = BuscarIndiceEnEspera(clienteAEliminar);
        if (indice < 0) return;

        listaClientesEnEspera.RemoveAt(indice);
        handObserver.Desuscribir(clienteAEliminar);
        dayObserver.Desuscribir(clienteAEliminar);
        xpObserver.Desuscribir(clienteAEliminar);

        int n = clientQueue.Count;
        ISimpleQueue<Cliente> colaTemporal = new SimpleLinkedQueue<Cliente>();

        for (int i = 0; i < n; i++)
        {
            Cliente c = clientQueue.Dequeue();
            if (c != null && c != clienteAEliminar)
            {
                colaTemporal.Enqueue(c);
            }
        }
        clientQueue = colaTemporal;

        ActualizarTodasLasPosiciones();
    }

    // ISimpleList no tiene IndexOf, asi que buscamos a mano el indice del cliente
    private int BuscarIndiceEnEspera(Cliente cliente)
    {
        for (int i = 0; i < listaClientesEnEspera.Count; i++)
        {
            if (listaClientesEnEspera[i] == cliente) return i;
        }
        return -1;
    }

    public bool EsPrimeroEnFila(Cliente cliente)
    {
        return !clientQueue.IsEmpty && clientQueue.Peek() == cliente
            && cliente.TryGetComponent(out ClientePathMovement movement)
            && !movement.IsMoving && movement.CurrentNode == pathfinding.Order;
    }

    private void EnviarAPosicion(Cliente cliente, int indice)
    {
        if (cliente == null || !cliente.TryGetComponent(out ClientePathMovement movement)) return;
        Transform destino = pathfinding.QueuePositions[indice];
        if (!movement.IsMoving && movement.CurrentNode == destino) return;
        if (movement.TryMoveTo(pathfinding.Graph, movement.CurrentNode, destino, () =>
        {
            if (indice == 0) cliente.AlLlegarAlPedido();
            else cliente.EsperarEnFila();
        })) cliente.CaminarAlPedido();
        else Debug.LogError("No route to queue position " + indice, cliente);
    }

    public void ActualizarTodasLasPosiciones()
    {
        for (int i = 0; i < listaClientesEnEspera.Count; i++)
        {
            Cliente cliente = listaClientesEnEspera[i];
            if (cliente != null)
                EnviarAPosicion(cliente, i);
        }
    }

    public void ActualizarPantallaPedidos()
    {
        if (textoPedidosUI == null) return;

        string textoFinal = "ÓRDENES ACTIVAS:\n\n";
        int ordenesPendientes = 0;

        int n = clientQueue.Count;

        for (int i = 0; i < n; i++)
        {
            Cliente cliente = clientQueue.Dequeue();

            if (cliente != null && cliente.estadoActual == Cliente.Estado.EsperandoComida)
            {
                textoFinal += "- Shawarma (" + cliente.ObtenerTextoPedido() + ")\n";
                ordenesPendientes++;
            }

            clientQueue.Enqueue(cliente);
        }

        if (ordenesPendientes == 0)
        {
            textoFinal += "Sin pedidos por ahora...";
        }

        textoPedidosUI.text = textoFinal;
    }
}
