using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TutorialDialogoManager : MonoBehaviour
{
    public static TutorialDialogoManager Instancia { get; private set; }

    [Serializable]
    public struct LineaDialogo
    {
        [TextArea(2, 4)]
        public string texto;
        public AudioClip voz;
    }

    private enum PasoMision
    {
        EsperandoInicioPrueba,
        DialogoIntro_1a4,
        EsperandoCompraTienda,
        DialogoPostCompra_5,
        EsperandoAbrirCaja,
        DialogoPostCaja_6,
        EsperandoColocarIngrediente,
        DialogoPreDia_7,
        EsperandoTeclaG,
        EsperandoPrimerCliente,
        DialogoPrimerCliente_8,
        EsperandoEntregaShawarma,
        DialogoFinal_9_11_12,
        Completado
    }

    [Header("Panel Inicial (Día de prueba)")]
    [SerializeField] private GameObject panelInicioPrueba;
    [SerializeField] private TextMeshProUGUI textoInicioPrueba;
    [SerializeField] private Button botonEvitarTutorial;

    [Header("Panel de Diálogo")]
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private Image imagenBordeDialogo;
    [SerializeField] private TextMeshProUGUI textoDialogo;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSourceVoz;
    [SerializeField] private AudioSource audioSourceEfectos;
    [SerializeField] private AudioClip sonidoAlComprar;
    [SerializeField] private AudioClip sonidoAlAbrirCaja;

    [Header("Bloqueo de Controles / Cámara (Opcional)")]
    [SerializeField] private MonoBehaviour scriptCamara;
    [SerializeField] private MonoBehaviour scriptMovimientoJugador;
    [SerializeField] private bool mostrarCursorEnInicioYDialogo = true;

    [Header("Las 12 Frases y sus Voces (Índices 0 a 11 = Frases 1 a 12)")]
    [SerializeField] private LineaDialogo[] frases = new LineaDialogo[12];

    private const string PREF_TUTORIAL_EVITADO = "TutorialEvitado_ShawarmaSim";

    private PasoMision pasoActual = PasoMision.EsperandoInicioPrueba;
    private bool dialogoActivo = false;
    private bool tutorialDesactivado = false;
    private bool diaDePruebaActivo = false;
    private bool primerClienteAtendido = false;
    private Coroutine rutinaSecuencia;

    public bool BloquearTeclado => dialogoActivo && !tutorialDesactivado;
    public bool EsDiaDePruebaActivo => diaDePruebaActivo && !tutorialDesactivado;
    public bool DebeProtegerPrimerCliente => diaDePruebaActivo && !tutorialDesactivado && !primerClienteAtendido;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (audioSourceVoz == null)
            audioSourceVoz = gameObject.AddComponent<AudioSource>();

        if (audioSourceEfectos == null)
            audioSourceEfectos = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        CargarFrasesPorDefectoSiVacias();

        if (botonEvitarTutorial != null)
        {
            botonEvitarTutorial.onClick.RemoveListener(EvitarTutorial);
            botonEvitarTutorial.onClick.AddListener(EvitarTutorial);
        }

        if (PlayerPrefs.GetInt(PREF_TUTORIAL_EVITADO, 0) == 1)
        {
            
        }

        OcultarUIEvento();

        if (panelInicioPrueba != null)
        {
            panelInicioPrueba.SetActive(true);
            if (textoInicioPrueba != null)
                textoInicioPrueba.text = "Toque E para iniciar el día de prueba";

            pasoActual = PasoMision.EsperandoInicioPrueba;
            EstablecerEstadoCursor(true);
            EstablecerBloqueoControles(true);
        }
        else
        {
            IniciarDiaDePrueba();
        }
    }

    private void OnDestroy()
    {
        if (botonEvitarTutorial != null)
            botonEvitarTutorial.onClick.RemoveListener(EvitarTutorial);
    }

    private void Update()
    {
        if (tutorialDesactivado) return;

        if (pasoActual == PasoMision.EsperandoInicioPrueba)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                IniciarDiaDePrueba();
            }
            return;
        }

        if (pasoActual == PasoMision.EsperandoTeclaG && !dialogoActivo)
        {
            if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
            {
                NotificarDiaIniciado();
            }
        }
    }

    public void EvitarTutorial()
    {
        DesactivarTutorialPermanentemente();
    }

    private void DesactivarTutorialPermanentemente()
    {
        tutorialDesactivado = true;
        dialogoActivo = false;
        pasoActual = PasoMision.Completado;

        if (rutinaSecuencia != null)
        {
            StopCoroutine(rutinaSecuencia);
            rutinaSecuencia = null;
        }

        if (panelInicioPrueba != null) panelInicioPrueba.SetActive(false);
        OcultarUIEvento();

        EstablecerBloqueoControles(false);
        EstablecerEstadoCursor(false);
    }

    private void IniciarDiaDePrueba()
    {
        if (tutorialDesactivado) return;

        diaDePruebaActivo = true;
        if (panelInicioPrueba != null) panelInicioPrueba.SetActive(false);

        pasoActual = PasoMision.DialogoIntro_1a4;
        ReproducirSecuencia(new[] { 0, 1, 2, 3 }, PasoMision.EsperandoCompraTienda);
    }

    public void NotificarCompraRealizada()
    {
        if (tutorialDesactivado || pasoActual != PasoMision.EsperandoCompraTienda) return;

        ReproducirEfecto(sonidoAlComprar);
        pasoActual = PasoMision.DialogoPostCompra_5;
        ReproducirSecuencia(new[] { 4 }, PasoMision.EsperandoAbrirCaja);
    }

    public void NotificarCajaAbierta()
    {
        if (tutorialDesactivado || pasoActual != PasoMision.EsperandoAbrirCaja) return;

        ReproducirEfecto(sonidoAlAbrirCaja);
        pasoActual = PasoMision.DialogoPostCaja_6;
        ReproducirSecuencia(new[] { 5 }, PasoMision.EsperandoColocarIngrediente);
    }

    public void NotificarIngredienteColocado()
    {
        if (tutorialDesactivado || pasoActual != PasoMision.EsperandoColocarIngrediente) return;

        pasoActual = PasoMision.DialogoPreDia_7;
        ReproducirSecuencia(new[] { 6 }, PasoMision.EsperandoTeclaG);
    }

    public void NotificarDiaIniciado()
    {
        if (tutorialDesactivado) return;

        if (pasoActual == PasoMision.EsperandoTeclaG)
        {
            pasoActual = PasoMision.EsperandoPrimerCliente;
        }
    }

    public void NotificarPrimerClienteListo()
    {
        if (tutorialDesactivado || pasoActual != PasoMision.EsperandoPrimerCliente) return;

        pasoActual = PasoMision.DialogoPrimerCliente_8;
        ReproducirSecuencia(new[] { 7 }, PasoMision.EsperandoEntregaShawarma);
    }

    public void NotificarEntregaShawarma(bool entregaCorrecta)
    {
        if (tutorialDesactivado || !diaDePruebaActivo) return;

        if (pasoActual == PasoMision.DialogoPrimerCliente_8 || pasoActual == PasoMision.EsperandoPrimerCliente)
        {
            primerClienteAtendido = true;
        }

        if (!entregaCorrecta)
        {
            pasoActual = PasoMision.EsperandoEntregaShawarma;
            ReproducirSecuencia(new[] { 9 }, PasoMision.EsperandoEntregaShawarma);
        }
        else
        {
            pasoActual = PasoMision.DialogoFinal_9_11_12;
            ReproducirSecuencia(new[] { 8, 10, 11 }, PasoMision.Completado);
        }
    }

    private void ReproducirSecuencia(int[] indicesFrases, PasoMision siguientePasoAlTerminar)
    {
        if (rutinaSecuencia != null)
            StopCoroutine(rutinaSecuencia);

        rutinaSecuencia = StartCoroutine(RutinaDialogo(indicesFrases, siguientePasoAlTerminar));
    }

    private IEnumerator RutinaDialogo(int[] indicesFrases, PasoMision siguientePasoAlTerminar)
    {
        dialogoActivo = true;
        EstablecerBloqueoControles(true);
        EstablecerEstadoCursor(true);
        MostrarUIEvento();

        yield return null;

        for (int i = 0; i < indicesFrases.Length; i++)
        {
            int idx = indicesFrases[i];
            if (idx < 0 || idx >= frases.Length) continue;

            LineaDialogo linea = frases[idx];
            if (textoDialogo != null)
            {
                textoDialogo.gameObject.SetActive(true);
                textoDialogo.text = linea.texto;
                textoDialogo.transform.SetAsLastSibling();
            }

            ReproducirVoz(linea.voz);

            while (true)
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                    break;

                yield return null;
            }

            if (audioSourceVoz != null && audioSourceVoz.isPlaying)
                audioSourceVoz.Stop();

            yield return null;
        }

        OcultarUIEvento();

        dialogoActivo = false;
        pasoActual = siguientePasoAlTerminar;

        if (pasoActual == PasoMision.Completado)
        {
            diaDePruebaActivo = false;
            primerClienteAtendido = true;
        }

        EstablecerBloqueoControles(false);
        EstablecerEstadoCursor(false);
        rutinaSecuencia = null;
    }

    private void MostrarUIEvento()
    {
        if (panelDialogo != null)
        {
            panelDialogo.SetActive(true);
            panelDialogo.transform.SetAsLastSibling();
        }

        if (imagenBordeDialogo != null)
        {
            imagenBordeDialogo.gameObject.SetActive(true);
            imagenBordeDialogo.enabled = true;
        }

        if (textoDialogo != null)
        {
            textoDialogo.gameObject.SetActive(true);
            textoDialogo.enabled = true;
            textoDialogo.transform.SetAsLastSibling();
        }
    }

    private void OcultarUIEvento()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (imagenBordeDialogo != null) imagenBordeDialogo.gameObject.SetActive(false);
    }

    private void ReproducirVoz(AudioClip clip)
    {
        if (audioSourceVoz == null) return;
        audioSourceVoz.Stop();
        if (clip != null)
        {
            audioSourceVoz.clip = clip;
            audioSourceVoz.Play();
        }
    }

    private void ReproducirEfecto(AudioClip clip)
    {
        if (audioSourceEfectos != null && clip != null)
        {
            audioSourceEfectos.PlayOneShot(clip);
        }
    }

    private void EstablecerBloqueoControles(bool bloquear)
    {
        if (scriptMovimientoJugador != null)
            scriptMovimientoJugador.enabled = !bloquear;

        if (scriptCamara != null)
            scriptCamara.enabled = !bloquear;
    }

    private void EstablecerEstadoCursor(bool visible)
    {
        if (!mostrarCursorEnInicioYDialogo) return;

        if (visible)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void CargarFrasesPorDefectoSiVacias()
    {
        string[] textosPorDefecto =
        {
            "Con que vos sos el pelotudo que compro este carrito?",
            "Ay pibe, pero no te dijeron que nadie come shawarmas ya?",
            "Mira, en esta zona hay mucha competencia, asi que vas a tener que hacer algo para destacar.",
            "Pero primero lo basico, con TAB abris el telefono. Ahi podes comprar los ingredientes.",
            "Ah joya, la tenes atada, ahora con la E recoges la caja y con T la abris.",
            "Perfecto, ahora los tenes que poner en su lugar con la E.",
            "Bueno bien, con la tecla G empieza el dia.",
            "Uy primer cliente, con la tecla R tomas y entregas la comanda, con la R cortas los ingredientes y con la E van al shawarma..",
            "Listo campeon, hay mas cosas, pero creo que eso podes descubrirlo solo.",
            "Vamos de nuevo, intenta leer bien la comanda.",
            "La musica y el baile capaz te ayude a atraer clientes, solo digo ;)",
            "Suerte pibe, la vas a necesitar, ojala no te fundas."
        };

        if (frases == null || frases.Length != 12)
            frases = new LineaDialogo[12];

        for (int i = 0; i < 12; i++)
        {
            if (string.IsNullOrWhiteSpace(frases[i].texto))
                frases[i].texto = textosPorDefecto[i];
        }
    }
}