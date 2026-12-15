using ED262C;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrappiManager : MonoBehaviour
{
    public static TrappiManager Instancia;

    [System.Serializable]
    public class PedidoTrappi
    {
        public int idPedido;
        public string[] ingredientes;
        public float tiempoRestante;
    }

    [Header("Requisitos y Bloqueo")]
    public int xpRequerida = 300;
    public int maxFallosPorDia = 3;
    private int fallosHoy = 0;
    private bool bloqueadaPorHoy = false;

    [Header("Generación de Pedidos")]
    [Tooltip("Tiempo base entre pedidos (se aplica una variación aleatoria alrededor de este valor)")]
    public float intervaloBasePedidos = 30f;
    public float variacionAleatoriaSegundos = 5f;
    public int maxPedidosActivos = 3;
    private float temporizadorSiguientePedido = 0f;
    private float proximoIntervalo = 30f;
    private int contadorIds = 1;

    private ISimpleList<PedidoTrappi> pedidosActivos = new SimpleArrayList<PedidoTrappi>();

    [Header("UI de la App Trappi")]
    public GameObject panelAppTrappi;
    public TextMeshProUGUI textoListaPedidosUI;
    public TextMeshProUGUI textoEstadoAppUI;
    [Tooltip("Opcional: botón de la app en el celular para desactivarlo visualmente si no hay XP")]
    public Button botonAppTrappiEnInicio;

    [Header("Sistema de Notificaciones (Estilo Logros)")]
    public GameObject contenedorNotificacionUI;
    public Image imagenNotificacionUI;
    public TextMeshProUGUI textoNotificacionUI;
    public float duracionNotificacion = 3f;

    [Header("Sprites y Sonidos de Notificación")]
    public Sprite iconoNuevoPedido;
    public Sprite iconoEntregaExitosa;
    public Sprite iconoEntregaFallida;
    public AudioSource audioSource;
    public AudioClip sonidoNuevoPedido;
    public AudioClip sonidoExito;
    public AudioClip sonidoFalla;

    private Coroutine rutinaNotificacionActual;

    public bool EstaDesbloqueadaPorXP =>
        ManagerExperiencia.Instancia != null && ManagerExperiencia.Instancia.experienciaActual > xpRequerida;

    public bool EstaBloqueadaHoy => bloqueadaPorHoy;

    private void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Start()
    {
        if (contenedorNotificacionUI != null)
            contenedorNotificacionUI.SetActive(false);

        CalcularProximoIntervalo();
        ActualizarInterfazApp();
    }

    private void Update()
    {
        ActualizarBotonInicioCelular();

        // Solo llegan pedidos si el local está abierto, tienes > 300 XP y no está bloqueada por fallos hoy
        bool localAbierto = DayManager.Instancia != null && DayManager.Instancia.EstaAbierto;
        if (!localAbierto || !EstaDesbloqueadaPorXP || bloqueadaPorHoy)
            return;

        if (pedidosActivos.Count < maxPedidosActivos)
        {
            temporizadorSiguientePedido += Time.deltaTime;
            if (temporizadorSiguientePedido >= proximoIntervalo)
            {
                temporizadorSiguientePedido = 0f;
                CalcularProximoIntervalo();
                GenerarNuevoPedidoTrappi();
            }
        }
    }

    private void CalcularProximoIntervalo()
    {
        float min = Mathf.Max(5f, intervaloBasePedidos - variacionAleatoriaSegundos);
        float max = intervaloBasePedidos + variacionAleatoriaSegundos;
        proximoIntervalo = Random.Range(min, max);
    }

    private void ActualizarBotonInicioCelular()
    {
        if (botonAppTrappiEnInicio != null)
        {
            botonAppTrappiEnInicio.interactable = EstaDesbloqueadaPorXP && !bloqueadaPorHoy;
        }
    }

    public bool PuedeAbrirseApp(out string motivoBloqueo)
    {
        if (!EstaDesbloqueadaPorXP)
        {
            motivoBloqueo = $"Necesitas más de {xpRequerida} XP para usar Trappi.";
            return false;
        }

        if (bloqueadaPorHoy)
        {
            motivoBloqueo = "Trappi fue bloqueada por hoy tras 3 pedidos mal armados. Vuelve mañana.";
            return false;
        }

        motivoBloqueo = "";
        return true;
    }

    private void GenerarNuevoPedidoTrappi()
    {
        if (ManagerExperiencia.Instancia == null || ManagerExperiencia.Instancia.ingredientesDesbloqueados == null)
            return;

        string[] disponibles = ManagerExperiencia.Instancia.ingredientesDesbloqueados.ToArray();
        if (disponibles.Length == 0) return;

        int cantidadIngredientes = Mathf.Clamp(Random.Range(1, 4), 1, disponibles.Length);
        ISimpleList<string> seleccion = new SimpleArrayList<string>();

        while (seleccion.Count < cantidadIngredientes)
        {
            string candidato = disponibles[Random.Range(0, disponibles.Length)];
            if (!seleccion.Contains(candidato))
            {
                seleccion.Add(candidato);
            }
        }

        PedidoTrappi nuevo = new PedidoTrappi
        {
            idPedido = contadorIds++,
            ingredientes = seleccion.ToArray()
        };

        pedidosActivos.Add(nuevo);
        ActualizarInterfazApp();

        MostrarNotificacion(
            iconoNuevoPedido,
            sonidoNuevoPedido,
            $"¡Nuevo pedido Trappi #{nuevo.idPedido}!"
        );
    }

    /// <summary>
    /// Llamado al dejar un shawarma con la tecla E en el punto de entrega de Trappi.
    /// </summary>
    public void EntregarShawarmaEnPunto(ISimpleList<string> ingredientesEntregados)
    {
        if (pedidosActivos.Count == 0)
        {
            MostrarNotificacion(iconoEntregaFallida, sonidoFalla, "No hay pedidos activos en Trappi.");
            return;
        }

        // Busca si coincide con alguno de los pedidos activos; si no coincide con ninguno, toma el más antiguo para evaluarlo como fallido
        int indiceCoincidente = BuscarPedidoCoincidente(ingredientesEntregados);
        int indiceAEvaluar = indiceCoincidente >= 0 ? indiceCoincidente : 0;

        PedidoTrappi pedidoEvaluado = pedidosActivos[indiceAEvaluar];
        pedidosActivos.RemoveAt(indiceAEvaluar);
        ActualizarInterfazApp();

        bool esCorrecto = indiceCoincidente >= 0;
        StartCoroutine(RutinaEvaluarEntregaTrasDemora(pedidoEvaluado, esCorrecto, 10f));
    }

    private IEnumerator RutinaEvaluarEntregaTrasDemora(PedidoTrappi pedido, bool esCorrecto, float demora)
    {
        yield return new WaitForSeconds(demora);

        if (esCorrecto)
        {
            int cant = Mathf.Max(1, pedido.ingredientes.Length);
            int pagoBase = 15 + ((cant - 1) * 3);
            int pagoTrappi = Mathf.RoundToInt(pagoBase * 1.05f); // +5% que los shawarmas comunes

            if (ManagerExperiencia.Instancia != null)
            {
                ManagerExperiencia.Instancia.RegistrarVentaTrappi(pagoTrappi, pagoBase);
            }

            MostrarNotificacion(
                iconoEntregaExitosa,
                sonidoExito,
                $"Trappi #{pedido.idPedido} entregado: +${pagoTrappi}"
            );
        }
        else
        {
            fallosHoy++;

            if (ManagerExperiencia.Instancia != null)
            {
                ManagerExperiencia.Instancia.RegistrarPedidoIncorrecto(10);
            }

            if (fallosHoy >= maxFallosPorDia)
            {
                bloqueadaPorHoy = true;
                pedidosActivos.Clear();
                ActualizarInterfazApp();

                if (panelAppTrappi != null && panelAppTrappi.activeSelf)
                {
                    panelAppTrappi.SetActive(false);
                }

                MostrarNotificacion(
                    iconoEntregaFallida,
                    sonidoFalla,
                    $"Pedido #{pedido.idPedido} mal armado. ¡3 fallos! Trappi bloqueada hasta mañana."
                );
            }
            else
            {
                MostrarNotificacion(
                    iconoEntregaFallida,
                    sonidoFalla,
                    $"Pedido #{pedido.idPedido} mal armado (-10 XP). Fallos hoy: {fallosHoy}/{maxFallosPorDia}"
                );
            }
        }
    }

    private int BuscarPedidoCoincidente(ISimpleList<string> entregados)
    {
        if (entregados == null) return -1;

        for (int i = 0; i < pedidosActivos.Count; i++)
        {
            PedidoTrappi p = pedidosActivos[i];
            if (p.ingredientes.Length != entregados.Count) continue;

            ISimpleList<string> copia = new SimpleArrayList<string>();
            copia.AddRange(p.ingredientes);

            bool coincide = true;
            for (int j = 0; j < entregados.Count; j++)
            {
                if (!copia.Remove(entregados[j]))
                {
                    coincide = false;
                    break;
                }
            }

            if (coincide) return i;
        }

        return -1;
    }

    public void ActualizarInterfazApp()
    {
        if (textoEstadoAppUI != null)
        {
            textoEstadoAppUI.text = $"Fallos hoy: {fallosHoy}/{maxFallosPorDia}";
        }

        if (textoListaPedidosUI == null) return;

        if (pedidosActivos.Count == 0)
        {
            textoListaPedidosUI.text = "No hay pedidos de Trappi pendientes...";
            return;
        }

        string listado = "PEDIDOS TRAPPI:\n\n";
        for (int i = 0; i < pedidosActivos.Count; i++)
        {
            PedidoTrappi p = pedidosActivos[i];
            listado += $"#{p.idPedido} - Shawarma ({string.Join(" + ", p.ingredientes)})\n";
        }

        textoListaPedidosUI.text = listado;
    }

    public void MostrarNotificacion(Sprite icono, AudioClip sonido, string mensaje)
    {
        if (sonido != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonido);
        }

        if (imagenNotificacionUI != null && icono != null)
        {
            imagenNotificacionUI.sprite = icono;
        }

        if (textoNotificacionUI != null)
        {
            textoNotificacionUI.text = mensaje;
        }

        if (contenedorNotificacionUI != null)
        {
            if (rutinaNotificacionActual != null)
                StopCoroutine(rutinaNotificacionActual);

            rutinaNotificacionActual = StartCoroutine(RutinaMostrarNotificacion());
        }
    }

    private IEnumerator RutinaMostrarNotificacion()
    {
        contenedorNotificacionUI.SetActive(true);
        yield return new WaitForSeconds(duracionNotificacion);
        contenedorNotificacionUI.SetActive(false);
        rutinaNotificacionActual = null;
    }

    
    public void ReiniciarDiaTrappi()
    {
        fallosHoy = 0;
        bloqueadaPorHoy = false;
        temporizadorSiguientePedido = 0f;
        pedidosActivos.Clear();
        CalcularProximoIntervalo();
        ActualizarInterfazApp();
    }
}