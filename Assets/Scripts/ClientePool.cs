using ED262C;
using UnityEngine;

public class ClientePool : MonoBehaviour
{
    public static ClientePool Instancia;
    [SerializeField, Min(1)] private int maxClientes = 8;

    public void Preparar(Cliente[] prefabs)
    {
        if (registrosClaves.Count > 0 || prefabs == null || prefabs.Length == 0) return;
        Transform root = new GameObject("Available customers").transform;
        root.SetParent(transform);
        root.gameObject.SetActive(false);
        for (int i = 0; i < maxClientes; i++)
        {
            Cliente prefab = prefabs[i % prefabs.Length];
            if (prefab == null) continue;
            Cliente cliente = Instantiate(prefab, root);
            cliente.gameObject.SetActive(false);
            registrosClaves.Add(new RegistroCliente(cliente, prefab.name));
            ObtenerOCrearCola(prefab.name).Enqueue(cliente);
        }
    }

    private class EntradaPool
    {
        public string Clave;
        public ISimpleQueue<Cliente> Cola;

        public EntradaPool(string clave)
        {
            Clave = clave;
            Cola = new SimpleLinkedQueue<Cliente>();
        }
    }

    private class RegistroCliente
    {
        public Cliente InstanciaCliente;
        public string Clave;

        public RegistroCliente(Cliente cliente, string clave)
        {
            InstanciaCliente = cliente;
            Clave = clave;
        }
    }

    private ISimpleList<EntradaPool> poolsPorClave = new SimpleArrayList<EntradaPool>();
    private ISimpleList<RegistroCliente> registrosClaves = new SimpleArrayList<RegistroCliente>();

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);
    }

    private ISimpleQueue<Cliente> ObtenerOCrearCola(string clave)
    {
        for (int i = 0; i < poolsPorClave.Count; i++)
        {
            if (poolsPorClave[i].Clave == clave)
                return poolsPorClave[i].Cola;
        }

        EntradaPool nuevaEntrada = new EntradaPool(clave);
        poolsPorClave.Add(nuevaEntrada);
        return nuevaEntrada.Cola;
    }

    private string BuscarClavePorCliente(Cliente cliente)
    {
        for (int i = 0; i < registrosClaves.Count; i++)
        {
            if (registrosClaves[i].InstanciaCliente == cliente)
                return registrosClaves[i].Clave;
        }
        return null;
    }

    public Cliente ObtenerCliente(Cliente prefabOriginal, Vector3 posicion, Quaternion rotacion)
    {
        string clave = prefabOriginal.name;
        ISimpleQueue<Cliente> cola = ObtenerOCrearCola(clave);

        Cliente cliente;

        if (cola.Count > 0)
        {
            cliente = cola.Dequeue();
            cliente.transform.SetParent(transform);
            cliente.transform.position = posicion;
            cliente.transform.rotation = rotacion;
            cliente.gameObject.SetActive(true);
        }
        else
        {
            if (registrosClaves.Count >= maxClientes)
            {
                for (int i = 0; i < poolsPorClave.Count; i++)
                    if (!poolsPorClave[i].Cola.IsEmpty)
                    {
                        cliente = poolsPorClave[i].Cola.Dequeue();
                        cliente.transform.SetParent(transform);
                        cliente.transform.SetPositionAndRotation(posicion, rotacion);
                        cliente.gameObject.SetActive(true);
                        return cliente;
                    }
                return null;
            }
            cliente = Instantiate(prefabOriginal, posicion, rotacion);
            registrosClaves.Add(new RegistroCliente(cliente, clave));
        }

        return cliente;
    }

    public void DevolverCliente(Cliente cliente)
    {
        if (cliente == null || !cliente.gameObject.activeSelf) return;

        cliente.gameObject.SetActive(false);

        string clave = BuscarClavePorCliente(cliente);
        if (string.IsNullOrEmpty(clave))
        {
            clave = cliente.gameObject.name.Replace("(Clone)", "").Trim();
        }

        ISimpleQueue<Cliente> cola = ObtenerOCrearCola(clave);
        cola.Enqueue(cliente);
    }
}
