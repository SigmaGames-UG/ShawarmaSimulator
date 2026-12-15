using ED262C;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Cliente : MonoBehaviour, IPrototipo<Cliente>
{
    public event System.Action<Cliente> EntregaExitosa;
    public event System.Action<Cliente> EntregaFallida;
    public event System.Action<Cliente> ClienteSeFue;

    public enum Estado { EsperandoAtencion, EsperandoComida, Satisfecho, Pararse, Enojado }
    public Estado estadoActual = Estado.EsperandoAtencion;

    public ISimpleQueue<string> pedido = new SimpleLinkedQueue<string>();
    public TextMeshProUGUI textoPedido;
    public ClienteQueue miColaCliente;

    public int CantidadIngredientes => pedido.Count;

    [Header("Sonidos de Entrega")]
    public AudioClip sonidoExito;
    public AudioClip sonidoFalla;

    [Header("Desecho")]
    public GameObject prefabDesecho;

    private bool quiereComprar = true;
    private float tiempoRestante = 0f;
    private bool pacienciaIniciada = false;
    private System.Action callbackSalida;
    private bool atendidoOFrustrado = false;
    private int cantidadIngredientesPedido = 0;
    private bool esClienteProtegidoTutorial = false;
    private bool avisoLlegadaTutorialEnviado = false;

    private static readonly int AnimacionCaminar = Animator.StringToHash("Base Layer.Walk");
    private static readonly int AnimacionEspera = Animator.StringToHash("Base Layer.Idle");
    private static readonly int AnimacionComer = Animator.StringToHash("Base Layer.Eat");

    private Animator animator;
    private Transform sillaReservada;
    [SerializeField] private float tiempoComiendo = 20f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public Cliente Clonar(Vector3 posicion, Quaternion rotacion)
    {
        Cliente clon = Instantiate(this, posicion, rotacion);
        return clon;
    }

    public void InicializarComportamiento(bool compra, float tiempoCompra, float tiempoNoCompra, System.Action alSalir)
    {
        bool protegerPrimerCliente = TutorialDialogoManager.Instancia != null &&
                                     TutorialDialogoManager.Instancia.DebeProtegerPrimerCliente;

        esClienteProtegidoTutorial = protegerPrimerCliente;
        avisoLlegadaTutorialEnviado = false;
        quiereComprar = protegerPrimerCliente ? true : compra;
        atendidoOFrustrado = false;
        pacienciaIniciada = false;
        estadoActual = Estado.EsperandoAtencion;

        if (animator != null && animator.runtimeAnimatorController != null && animator.HasState(0, AnimacionCaminar))
            animator.Play(AnimacionCaminar, 0, 0f);

        if (quiereComprar)
        {
            tiempoRestante = tiempoCompra;
            GenerarPedidoNormal(protegerPrimerCliente);
        }
        else
        {
            tiempoRestante = tiempoNoCompra;
            if (textoPedido != null) textoPedido.text = "Solo mirando...";
        }
    }

    void Update()
    {
        if (atendidoOFrustrado || !pacienciaIniciada) return;

        // El primer cliente del día de prueba no pierde paciencia
        bool sinPacienciaPorTutorial = esClienteProtegidoTutorial &&
                                       TutorialDialogoManager.Instancia != null &&
                                       TutorialDialogoManager.Instancia.DebeProtegerPrimerCliente;

        if (sinPacienciaPorTutorial)
            return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante > 0f) return;

        atendidoOFrustrado = true;

        if (quiereComprar)
            ClienteSeFue?.Invoke(this);

        Salir();
    }

    private void GenerarPedidoNormal(bool forzarPedido = false)
    {
        pedido.Clear();

        if (ManagerExperiencia.Instancia != null && ManagerExperiencia.Instancia.ingredientesDesbloqueados != null)
        {
            string[] ingredientesDisponibles = ManagerExperiencia.Instancia.ingredientesDesbloqueados.ToArray();

            if (ingredientesDisponibles.Length > 0)
            {
                int cantidadExtras = Random.Range(0, 3);
                int totalDeseado = 1 + cantidadExtras;

                if (totalDeseado > ingredientesDisponibles.Length)
                    totalDeseado = ingredientesDisponibles.Length;

                while (pedido.Count < totalDeseado)
                {
                    string ingredienteAleatorio = ingredientesDisponibles[Random.Range(0, ingredientesDisponibles.Length)];
                    pedido.Enqueue(ingredienteAleatorio);
                }
            }
        }

        // Garantiza un pedido no vacío si es el cliente del tutorial
        if (forzarPedido && pedido.Count == 0)
        {
            pedido.Enqueue("Carne");
        }

        ActualizarTextoPedido();
    }

    private void DesactivarPedidoVisual()
    {
        if (textoPedido != null)
        {
            textoPedido.text = "Solo mirando...";
        }
    }

    private void ActualizarTextoPedido()
    {
        if (textoPedido != null)
        {
            textoPedido.text = "Pedido: " + ObtenerTextoPedido();
        }
    }

    public void AceptarPedido()
    {
        if (estadoActual == Estado.EsperandoAtencion)
        {
            estadoActual = Estado.EsperandoComida;
            Debug.Log("¡Orden tomada! Ahora prepara el shawarma.");
        }
    }

    public void MoveTo(Vector3 nuevaPosicion)
    {
        transform.position = nuevaPosicion;
    }

    public string ObtenerTextoPedido()
    {
        if (pedido == null || pedido.Count == 0) return "Vacío";

        string[] itemsPedido = pedido.ToArray();
        string resultado = string.Join(" + ", itemsPedido);

        return resultado;
    }

    public void ValidarYAtenderShawarma(ISimpleList<string> ingredientesShawarmaEntregado)
    {
        if (atendidoOFrustrado) return;

        if (EsPedidoCorrecto(ingredientesShawarmaEntregado))
        {
            atendidoOFrustrado = true;
            estadoActual = Estado.Satisfecho;
            EntregaExitosa?.Invoke(this);
            if (sonidoExito != null)
            {
                AudioSource.PlayClipAtPoint(sonidoExito, transform.position);
            }

            if (LogrosManager.Instancia != null)
            {
                LogrosManager.Instancia.DesbloquearLogro("PrimeraVenta");
            }

            TutorialDialogoManager.Instancia?.NotificarEntregaShawarma(true);

            if (miColaCliente == null
                || !miColaCliente.TryEnviarASilla(this, out sillaReservada))
            {
                EjecutarEstadoPararse();
            }
            else
            {
                CambiarAnimacion(AnimacionCaminar);
            }
        }
        else
        {
            EntregaFallida?.Invoke(this);

            if (sonidoFalla != null)
            {
                AudioSource.PlayClipAtPoint(sonidoFalla, transform.position);
            }

            bool enDiaPrueba = TutorialDialogoManager.Instancia != null &&
                               TutorialDialogoManager.Instancia.EsDiaDePruebaActivo;

            TutorialDialogoManager.Instancia?.NotificarEntregaShawarma(false);

            if (enDiaPrueba)
            {
                // Se queda esperando para reintentar en el día de prueba
                estadoActual = Estado.EsperandoComida;
            }
            else
            {
                atendidoOFrustrado = true;
                Salir();
            }
        }
    }

    public void AlLlegarAlPedido()
    {
        pacienciaIniciada = true;
        transform.Rotate(0f, 90f, 0f, Space.World);
        CambiarAnimacion(AnimacionEspera);

        if (!avisoLlegadaTutorialEnviado &&
            TutorialDialogoManager.Instancia != null &&
            TutorialDialogoManager.Instancia.DebeProtegerPrimerCliente)
        {
            avisoLlegadaTutorialEnviado = true;
            TutorialDialogoManager.Instancia.NotificarPrimerClienteListo();
        }
    }

    public void EsperarEnFila() => CambiarAnimacion(AnimacionEspera);

    public void CaminarAlPedido() => CambiarAnimacion(AnimacionCaminar);

    private void CambiarAnimacion(int estadoAnimacion)
    {
        if (animator != null && animator.runtimeAnimatorController != null && animator.HasState(0, estadoAnimacion))
            animator.CrossFadeInFixedTime(estadoAnimacion, 0.15f, 0, 0f);
    }

    public void AlLlegarASilla()
    {
        CambiarAnimacion(AnimacionComer);

        StartCoroutine(ComerYSalir());
    }

    private IEnumerator ComerYSalir()
    {
        yield return new WaitForSeconds(tiempoComiendo);
        Debug.Log("Saliendo");
        EjecutarEstadoPararse();
    }

    private void EjecutarEstadoPararse()
    {
        estadoActual = Estado.Pararse;

        if (prefabDesecho != null)
        {
            Instantiate(prefabDesecho, transform.position + new Vector3(0, 0.1f, 0), Quaternion.identity);
        }

        Salir();
    }

    private bool EsPedidoCorrecto(ISimpleList<string> entregados)
    {
        if (entregados == null || entregados.Count != pedido.Count) return false;

        ISimpleList<string> copia = new SimpleArrayList<string>();
        copia.AddRange(pedido.ToArray());
        for (int i = 0; i < entregados.Count; i++)
        {
            if (!copia.Remove(entregados[i])) return false;
        }
        return true;
    }

    private void Salir()
    {
        if (sillaReservada != null)
        {
            miColaCliente?.LiberarSilla(sillaReservada);
            sillaReservada = null;
        }
        if (miColaCliente != null)
            miColaCliente.RemoverClienteDeCola(this);

        if (ClientePool.Instancia != null)
        {
            ClientePool.Instancia.DevolverCliente(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
