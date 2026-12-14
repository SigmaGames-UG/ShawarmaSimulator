using ED262C;
using UnityEngine;

public class ClientePool : MonoBehaviour
{
    public static ClientePool Instancia;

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
            cliente.transform.position = posicion;
            cliente.transform.rotation = rotacion;
            cliente.gameObject.SetActive(true);
        }
        else
        {
            cliente = Instantiate(prefabOriginal, posicion, rotacion);
            registrosClaves.Add(new RegistroCliente(cliente, clave));
        }

        return cliente;
    }

    public void DevolverCliente(Cliente cliente)
    {
        if (cliente == null) return;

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