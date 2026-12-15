using UnityEngine;
using UnityEngine.InputSystem;

public class BaileTerceraPersona : MonoBehaviour
{
    [Header("Modelos del Personaje")]
    [Tooltip("Cápsula, manos o raíz visual de 1ra persona que se oculta al bailar")]
    [SerializeField] private GameObject modeloPrimeraPersona;
    [Tooltip("Personaje completo en 3ra persona con su Animator")]
    [SerializeField] private GameObject modeloTerceraPersona;

    [Header("Animación de Baile")]
    [SerializeField] private Animator animatorTerceraPersona;
    [Tooltip("Nombre del estado en el Animator (ej. Dance) o parámetro Trigger")]
    [SerializeField] private string nombreEstadoOBoolBaile = "Dance";
    [SerializeField] private bool usarBoolEnAnimator = false;

    [Header("Cámara")]
    [SerializeField] private Transform camaraTransform;
    [Tooltip("Punto vacío detrás del personaje (hijo del jugador) para la vista en 3ra persona")]
    [SerializeField] private Transform puntoCamaraTerceraPersona;
    [Tooltip("Si está activo, mira hacia el centro/cabeza del personaje en 3ra persona")]
    [SerializeField] private Transform objetivoMirarEnTercera;
    [SerializeField] private float suavizadoCamara = 12f;

    [Header("Bloqueo Opcional Durante el Baile")]
    [SerializeField] private MonoBehaviour scriptMovimiento;
    [SerializeField] private MonoBehaviour scriptCamara;
    [SerializeField] private bool bloquearMovimientoAlBailar = true;

    [Header("Recompensa por Bailar")]
    [SerializeField] private int xpPorBailar = 4;
    [Tooltip("Ej: 0.7 reduce el intervaloSpawn de clientes en un 30% (de 10s a 7s)")]
    [SerializeField] private float multiplicadorIntervaloClientes = 0.7f;
    [Tooltip("Cantidad extra de clientes simultáneos permitidos en la fila (maxClientesEnCola)")]
    [SerializeField] private int clientesExtraEnFila = 2;

    private bool estaBailando = false;
    private Transform padreOriginalCamara;
    private Vector3 posicionLocalOriginalCamara;
    private Quaternion rotacionLocalOriginalCamara;

    private void Awake()
    {
        if (camaraTransform == null && Camera.main != null)
            camaraTransform = Camera.main.transform;

        if (modeloTerceraPersona != null && animatorTerceraPersona == null)
            animatorTerceraPersona = modeloTerceraPersona.GetComponentInChildren<Animator>();

        if (camaraTransform != null)
        {
            padreOriginalCamara = camaraTransform.parent;
            posicionLocalOriginalCamara = camaraTransform.localPosition;
            rotacionLocalOriginalCamara = camaraTransform.localRotation;
        }

        if (modeloTerceraPersona != null)
            modeloTerceraPersona.SetActive(false);
    }

    private void Update()
    {
        if (TutorialDialogoManager.Instancia != null && TutorialDialogoManager.Instancia.BloquearTeclado)
            return;

        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
        {
            AlternarBaile();
        }

        if (estaBailando && camaraTransform != null && puntoCamaraTerceraPersona != null)
        {
            camaraTransform.position = Vector3.Lerp(
                camaraTransform.position,
                puntoCamaraTerceraPersona.position,
                Time.deltaTime * suavizadoCamara
            );

            if (objetivoMirarEnTercera != null)
            {
                Vector3 direccion = objetivoMirarEnTercera.position - camaraTransform.position;
                if (direccion.sqrMagnitude > 0.0001f)
                {
                    Quaternion rotObjetivo = Quaternion.LookRotation(direccion.normalized);
                    camaraTransform.rotation = Quaternion.Slerp(
                        camaraTransform.rotation,
                        rotObjetivo,
                        Time.deltaTime * suavizadoCamara
                    );
                }
            }
            else
            {
                camaraTransform.rotation = Quaternion.Slerp(
                    camaraTransform.rotation,
                    puntoCamaraTerceraPersona.rotation,
                    Time.deltaTime * suavizadoCamara
                );
            }
        }
    }

    public void AlternarBaile()
    {
        if (estaBailando)
            DetenerBaile();
        else
            IniciarBaile();
    }

    public void IniciarBaile()
    {
        if (estaBailando) return;
        estaBailando = true;

        if (modeloPrimeraPersona != null)
            modeloPrimeraPersona.SetActive(false);

        if (modeloTerceraPersona != null)
            modeloTerceraPersona.SetActive(true);

        if (bloquearMovimientoAlBailar)
        {
            if (scriptMovimiento != null) scriptMovimiento.enabled = false;
            if (scriptCamara != null) scriptCamara.enabled = false;
        }

        if (camaraTransform != null && puntoCamaraTerceraPersona != null)
        {
            camaraTransform.SetParent(null, true);
        }

        if (animatorTerceraPersona != null && !string.IsNullOrWhiteSpace(nombreEstadoOBoolBaile))
        {
            if (usarBoolEnAnimator)
            {
                animatorTerceraPersona.SetBool(nombreEstadoOBoolBaile, true);
            }
            else if (animatorTerceraPersona.runtimeAnimatorController != null)
            {
                int hashEstado = Animator.StringToHash(nombreEstadoOBoolBaile);
                if (animatorTerceraPersona.HasState(0, hashEstado))
                    animatorTerceraPersona.CrossFadeInFixedTime(hashEstado, 0.15f);
                else
                    animatorTerceraPersona.SetTrigger(nombreEstadoOBoolBaile);
            }
        }
    }

    public void DetenerBaile()
    {
        if (!estaBailando) return;
        estaBailando = false;

        if (animatorTerceraPersona != null && usarBoolEnAnimator && !string.IsNullOrWhiteSpace(nombreEstadoOBoolBaile))
        {
            animatorTerceraPersona.SetBool(nombreEstadoOBoolBaile, false);
        }

        if (modeloTerceraPersona != null)
            modeloTerceraPersona.SetActive(false);

        if (modeloPrimeraPersona != null)
            modeloPrimeraPersona.SetActive(true);

        if (camaraTransform != null)
        {
            camaraTransform.SetParent(padreOriginalCamara, false);
            camaraTransform.localPosition = posicionLocalOriginalCamara;
            camaraTransform.localRotation = rotacionLocalOriginalCamara;
        }

        if (bloquearMovimientoAlBailar)
        {
            if (scriptMovimiento != null) scriptMovimiento.enabled = true;
            if (scriptCamara != null) scriptCamara.enabled = true;
        }

        // 1. Sumar +4 XP al dejar de bailar
        if (ManagerExperiencia.Instancia != null)
        {
            ManagerExperiencia.Instancia.ModificarXP(xpPorBailar);
        }

        // 2. Activar modificador de clientes (ClienteQueue controla que sea solo 1 vez al día)
        if (ClienteQueue.Instancia != null)
        {
            ClienteQueue.Instancia.ActivarBonusBaileDiario(multiplicadorIntervaloClientes, clientesExtraEnFila);
        }
    }
}