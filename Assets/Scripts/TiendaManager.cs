using ED262C;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TiendaManager : MonoBehaviour
{
    [Header("Pantallas del Celular")]
    public GameObject uiCelular;
    [Tooltip("Panel principal con los íconos de todas las apps")]
    public GameObject panelInicioCelular;
    [Tooltip("Panel contenedor de la app Mamazon (puede contener panelTienda y panelCarrito)")]
    public GameObject panelAppMamazon;
    [Tooltip("Arrastra aquí los paneles de tus futuras apps para que se oculten al volver al inicio")]
    public GameObject[] panelesOtrasApps;

    [Header("Sub-paneles de Mamazon")]
    public GameObject panelTienda;
    public GameObject panelCarrito;
    public Transform puntoEntrega;
    public GameObject prefabCaja;

    [Header("Ordenamiento de botones")]
    public Transform panelBotonesTienda;
    [Header("Carrito")]
    [SerializeField] private TextMeshProUGUI textoResumenCarrito;

    private IngredienteBoton[] botonesIngredientes;
    private ManagerExperiencia managerExperiencia;
    private Vector2[] posicionesIngredientes;
    [SerializeField] private Button botonFiltro;
    [SerializeField] private Button botonOrdenXp;
    [SerializeField] private Button botonOrdenNombre;
    [SerializeField] private GameObject opcionesFiltro;
    private bool ordenarPorNombre;

    private void Start()
    {
        if (panelBotonesTienda == null) return;

        var botones = new SimpleArrayList<IngredienteBoton>();
        foreach (Transform hijo in panelBotonesTienda)
        {
            if (hijo.TryGetComponent(out IngredienteBoton boton))
                botones.Add(boton);
        }

        botonesIngredientes = botones.ToArray();
        posicionesIngredientes = new Vector2[botonesIngredientes.Length];
        for (int i = 0; i < botonesIngredientes.Length; i++)
            posicionesIngredientes[i] = ((RectTransform)botonesIngredientes[i].transform).anchoredPosition;

        CollectionSort.SortArray(posicionesIngredientes, (left, right) => right.y.CompareTo(left.y));
        managerExperiencia = ManagerExperiencia.Instancia;
        if (managerExperiencia != null)
        {
            managerExperiencia.RegistrarDesbloqueosDeTienda(botonesIngredientes);
            managerExperiencia.IngredientesDesbloqueadosCambiaron += ActualizarEstadoBotonesTienda;
        }

        if (botonFiltro != null && opcionesFiltro != null)
            botonFiltro.onClick.AddListener(AlternarOpcionesFiltro);
        if (botonOrdenXp != null)
            botonOrdenXp.onClick.AddListener(OrdenarPorXp);
        if (botonOrdenNombre != null)
            botonOrdenNombre.onClick.AddListener(OrdenarPorNombre);

        ActualizarEstadoBotonesTienda();
    }

    private void OnDestroy()
    {
        if (botonFiltro != null)
            botonFiltro.onClick.RemoveListener(AlternarOpcionesFiltro);
        if (botonOrdenXp != null)
            botonOrdenXp.onClick.RemoveListener(OrdenarPorXp);
        if (botonOrdenNombre != null)
            botonOrdenNombre.onClick.RemoveListener(OrdenarPorNombre);

        if (managerExperiencia != null)
            managerExperiencia.IngredientesDesbloqueadosCambiaron -= ActualizarEstadoBotonesTienda;
    }

    public MonoBehaviour scriptCamara;

    [Header("Bases de Datos, Precios y Salsas")]
    public GameObject prefabKetchup; public int precioKetchup = 15;
    public GameObject prefabtrompo; public int precioCarne = 15;
    public GameObject prefabMayo; public int precioMayo = 20;
    public GameObject prefabTarator; public int precioTarator = 25;
    public GameObject prefablechuga; public int precioLechuga = 10;

    public Sprite iconKetchup;
    public Sprite iconMayo;
    public Sprite iconTarator;
    public Sprite icontrompo;
    public Sprite iconLechuga;

    private ISimpleList<GameObject> carritoPrefabs = new SimpleArrayList<GameObject>();
    private ISimpleList<string> carritoNombres = new SimpleArrayList<string>();
    private ISimpleList<Sprite> carritoIconos = new SimpleArrayList<Sprite>();
    private ISimpleList<int> carritoPrecios = new SimpleArrayList<int>();

    void Update()
    {
        if (TutorialDialogoManager.Instancia != null && TutorialDialogoManager.Instancia.BloquearTeclado)
            return;

        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            bool abrir = !uiCelular.activeSelf;
            uiCelular.SetActive(abrir);

            if (abrir)
            {
                // Ahora al abrir el celular siempre va a la pantalla de inicio con las apps
                IrAInicioCelular();
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                if (scriptCamara != null) scriptCamara.enabled = false;
            }
            else
            {
                CerrarCelular();
            }
        }
    }

    // --- NAVEGACIÓN DEL CELULAR ---

    public void IrAInicioCelular()
    {
        OcultarTodasLasApps();

        if (panelInicioCelular != null)
            panelInicioCelular.SetActive(true);
        else
            AbrirTienda();
    }

    /// <summary>
    /// Asigna este método al evento OnClick() del botón/ícono de la app Mamazon.
    /// </summary>
    public void AbrirAppMamazon()
    {
        if (panelInicioCelular != null)
            panelInicioCelular.SetActive(false);

        OcultarTodasLasApps();

        if (panelAppMamazon != null)
            panelAppMamazon.SetActive(true);

        AbrirTienda();
    }

    /// <summary>
    /// Método genérico por si quieres abrir otra app desde un botón pasándole su panel por parámetro.
    /// </summary>
    public void AbrirOtraApp(GameObject panelDeLaApp)
    {
        if (panelInicioCelular != null)
            panelInicioCelular.SetActive(false);

        OcultarTodasLasApps();

        if (panelDeLaApp != null)
            panelDeLaApp.SetActive(true);
    }

    private void OcultarTodasLasApps()
    {
        if (opcionesFiltro != null) opcionesFiltro.SetActive(false);
        if (panelAppMamazon != null) panelAppMamazon.SetActive(false);
        if (panelTienda != null) panelTienda.SetActive(false);
        if (panelCarrito != null) panelCarrito.SetActive(false);

        if (panelesOtrasApps != null)
        {
            for (int i = 0; i < panelesOtrasApps.Length; i++)
            {
                if (panelesOtrasApps[i] != null)
                    panelesOtrasApps[i].SetActive(false);
            }
        }
    }

    // --- LÓGICA DE TIENDA (MAMAZON) ---

    private void AlternarOpcionesFiltro()
    {
        opcionesFiltro.SetActive(!opcionesFiltro.activeSelf);
    }

    private void OrdenarPorXp() => SeleccionarOrden(false);

    private void OrdenarPorNombre() => SeleccionarOrden(true);

    private void SeleccionarOrden(bool porNombre)
    {
        ordenarPorNombre = porNombre;
        if (opcionesFiltro != null) opcionesFiltro.SetActive(false);
        OrdenarBotones();
    }


    private void OrdenarBotones()
    {
        if (botonesIngredientes == null) return;

        if (ordenarPorNombre)
        {
            CollectionSort.SortArray(botonesIngredientes,
                (left, right) => StringComparer.CurrentCultureIgnoreCase.Compare(left.nombre, right.nombre));
        }
        else
        {
            CollectionSort.SortArray(botonesIngredientes,
                (left, right) => left.CompareTo(right));
        }

        for (int i = 0; i < botonesIngredientes.Length; i++)
        {
            var rect = (RectTransform)botonesIngredientes[i].transform;
            rect.anchoredPosition = posicionesIngredientes[i];
        }
    }


    public void AbrirTienda()
    {
        // Seguridad: si por alguna razón intentan abrir la tienda sin estar en Mamazon, asegura que Mamazon esté activo
        if (panelAppMamazon != null && !panelAppMamazon.activeSelf)
            panelAppMamazon.SetActive(true);

        if (opcionesFiltro != null) opcionesFiltro.SetActive(false);
        if (panelTienda != null) panelTienda.SetActive(true);
        if (panelCarrito != null) panelCarrito.SetActive(false);
        OrdenarBotones();
        ActualizarEstadoBotonesTienda();
    }

    private void ActualizarEstadoBotonesTienda()
    {
        if (botonesIngredientes == null) return;

        foreach (IngredienteBoton botonIngrediente in botonesIngredientes)
        {
            if (botonIngrediente.TryGetComponent(out Button boton))
                boton.interactable = EstaDesbloqueado(botonIngrediente.nombre);
        }
    }

    public void AbrirCarrito()
    {
        if (panelTienda != null) panelTienda.SetActive(false);
        if (panelCarrito != null) panelCarrito.SetActive(true);
        ActualizarResumenCarrito();
    }

    public void CerrarCelular()
    {
        OcultarTodasLasApps();
        if (uiCelular != null) uiCelular.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (scriptCamara != null) scriptCamara.enabled = true;
    }

    public void AñadirKetchup()
    {
        if (EstaDesbloqueado("Ketchup"))
            AgregarAlCarrito(prefabKetchup, "Ketchup", iconKetchup, precioKetchup);
        else
            Debug.Log("¡Ketchup bloqueado! Debes desbloquearlo con experiencia primero.");
    }

    public void AñadirMayo()
    {
        if (EstaDesbloqueado("Mayonesa"))
            AgregarAlCarrito(prefabMayo, "Mayonesa", iconMayo, precioMayo);
        else
            Debug.Log("¡Mayonesa bloqueada! Debes desbloquearla con experiencia primero.");
    }

    public void AñadirTarator()
    {
        if (EstaDesbloqueado("Tarator"))
            AgregarAlCarrito(prefabTarator, "Tarator", iconTarator, precioTarator);
        else
            Debug.Log("¡Tarator bloqueado! Debes desbloquearlo con experiencia primero.");
    }

    public void AñadirTrompo()
    {
        if (EstaDesbloqueado("Trompo") || EstaDesbloqueado("Carne") || true)
            AgregarAlCarrito(prefabtrompo, "Trompo", icontrompo, precioCarne);
        else
            Debug.Log("¡Trompo bloqueado!");
    }

    public void AñadirLechuga()
    {
        if (EstaDesbloqueado("Lechuga"))
            AgregarAlCarrito(prefablechuga, "Lechuga", iconLechuga, precioLechuga);
        else
            Debug.Log("¡Lechuga bloqueada!");
    }

    private bool EstaDesbloqueado(string nombreIngrediente)
    {
        if (ManagerExperiencia.Instancia != null && ManagerExperiencia.Instancia.ingredientesDesbloqueados != null)
        {
            return ManagerExperiencia.Instancia.ingredientesDesbloqueados.Contains(nombreIngrediente);
        }
        return true;
    }

    private void AgregarAlCarrito(GameObject prefab, string nombre, Sprite icono, int precio)
    {
        if (prefab == null)
        {
            Debug.LogError("¡El prefab de " + nombre + " no está asignado en el Inspector de TiendaManager!");
            return;
        }

        carritoPrefabs.Add(prefab);
        carritoNombres.Add(nombre);
        carritoIconos.Add(icono);
        carritoPrecios.Add(precio);
        Debug.Log("Añadido al carrito: " + nombre + " ($" + precio + ")");

        ActualizarResumenCarrito();
    }

    private void ActualizarResumenCarrito()
    {
        if (textoResumenCarrito == null) return;

        if (carritoNombres.Count == 0)
        {
            textoResumenCarrito.text = "Carrito vacío";
            return;
        }

        ISimpleList<string> nombresUnicos = new SimpleArrayList<string>();
        ISimpleList<int> cantidades = new SimpleArrayList<int>();

        for (int i = 0; i < carritoNombres.Count; i++)
        {
            string nombre = carritoNombres[i];
            if (string.IsNullOrEmpty(nombre)) continue;

            int indiceExistente = -1;
            for (int j = 0; j < nombresUnicos.Count; j++)
            {
                if (nombresUnicos[j] == nombre)
                {
                    indiceExistente = j;
                    break;
                }
            }

            if (indiceExistente == -1)
            {
                nombresUnicos.Add(nombre);
                cantidades.Add(1);
            }
            else
            {
                cantidades[indiceExistente]++;
            }
        }

        ISimpleList<string> partesResumen = new SimpleArrayList<string>();
        for (int i = 0; i < nombresUnicos.Count; i++)
        {
            partesResumen.Add($"{cantidades[i]}x {nombresUnicos[i]}");
        }

        textoResumenCarrito.text = string.Join(", ", partesResumen.ToArray());
    }

    public void ComprarCarrito()
    {
        if (carritoPrefabs.Count == 0)
        {
            Debug.Log("El carrito está vacío.");
            return;
        }

        if (prefabCaja == null || puntoEntrega == null)
        {
            Debug.LogError("¡Falta asignar el prefabCaja o el puntoEntrega en el TiendaManager!");
            return;
        }

        int costoTotal = 0;
        for (int i = 0; i < carritoPrecios.Count; i++)
        {
            costoTotal += carritoPrecios[i];
        }

        if (ManagerExperiencia.Instancia != null && ManagerExperiencia.Instancia.GastarDinero(costoTotal))
        {
            for (int i = 0; i < carritoPrefabs.Count; i++)
            {
                Vector3 posicion = puntoEntrega.position + new Vector3(0, i * 0.6f, 0);

                GameObject nuevaCaja = CajaDeliveryFactory.CrearCaja(
                    prefabCaja,
                    posicion,
                    carritoPrefabs[i],
                    carritoNombres[i],
                    carritoIconos[i]
                );
            }
            if (TutorialDialogoManager.Instancia != null)
                TutorialDialogoManager.Instancia.NotificarCompraRealizada();
            Debug.Log("¡Compra realizada con éxito por $" + costoTotal + "! Cajas generadas mediante Factory.");
            carritoPrefabs.Clear();
            carritoNombres.Clear();
            carritoIconos.Clear();
            carritoPrecios.Clear();
            ActualizarResumenCarrito();

            CerrarCelular();
        }
        else
        {
            Debug.Log("Compra cancelada: No tienes suficiente dinero.");
        }
    }

    public void AbrirAppTrappi()
    {
        if (TrappiManager.Instancia == null) return;

        if (!TrappiManager.Instancia.PuedeAbrirseApp(out string motivo))
        {
            Debug.Log(motivo);
            TrappiManager.Instancia.MostrarNotificacion(
                TrappiManager.Instancia.iconoEntregaFallida,
                TrappiManager.Instancia.sonidoFalla,
                motivo
            );
            return;
        }

        if (panelInicioCelular != null)
            panelInicioCelular.SetActive(false);

        OcultarTodasLasApps();

        if (TrappiManager.Instancia.panelAppTrappi != null)
        {
            TrappiManager.Instancia.panelAppTrappi.SetActive(true);
            TrappiManager.Instancia.ActualizarInterfazApp();
        }
    }
}
