using ED262C;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ToolManager : MonoBehaviour
{
    public TextMeshProUGUI textoEnPantalla;
    public Transform posicionMano;

    private ISimpleList<string> tools;
    private ISimpleList<Sprite> toolSprites;
    private ISimpleList<GameObject> toolModels;

    private Quaternion rotacionOriginal;
    private Vector3 escalaOriginal;

    void Start()
    {
        if (textoEnPantalla == null)
            Debug.LogError("ToolManager: UI references are not assigned.", this);
        tools = new SimpleArrayList<string>();
        toolSprites = new SimpleArrayList<Sprite>();
        toolModels = new SimpleArrayList<GameObject>();
        ActualizarPantalla();
    }

    public string ObtenerNombreActual()
    {
        if (tools.Count > 0) return tools[0];
        return "";
    }

    public void UsarHerramientaActual()
    {
        if (tools.Count == 0)
            return;

        GameObject objetoActual = toolModels[0];

        AderezoUsable aderezo =
            objetoActual.GetComponentInChildren<AderezoUsable>();

        if (aderezo != null)
        {
            bool pudoUsarse = aderezo.Usar();

            if (!pudoUsarse)
                return;

            if (aderezo.EstaVacio())
            {
                ConsumirHerramientaActual();
            }
        }
        else
        {
            ConsumirHerramientaActual();
        }
    }

    public void ConsumirHerramientaActual()
    {
        if (tools.Count == 0) return;

        Destroy(toolModels[0]);
        tools.RemoveAt(0);
        toolSprites.RemoveAt(0);
        toolModels.RemoveAt(0);

        ActualizarPantalla();
    }

    private string NormalizarNombreHerramienta(string nombre, GameObject objetoFisico, ItemRecogible item)
    {
        string candidato = !string.IsNullOrWhiteSpace(nombre)
            ? nombre.Trim()
            : (item != null && !string.IsNullOrWhiteSpace(item.nombreHerramienta)
                ? item.nombreHerramienta.Trim()
                : objetoFisico.name.Replace("(Clone)", "").Trim());

        if (candidato.Equals("Trompo", System.StringComparison.OrdinalIgnoreCase) ||
            candidato.Equals("TrompoCarne", System.StringComparison.OrdinalIgnoreCase) ||
            objetoFisico.name.IndexOf("Trompo", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "Trompo";
        }

        return candidato;
    }

    public void AgregarHerramienta(string nombre, Sprite icono, GameObject objetoFisico)
    {
        if (tools.Count >= 1 || objetoFisico == null) return;

        ItemRecogible item = objetoFisico.GetComponentInChildren<ItemRecogible>();
        string nombreFinal = NormalizarNombreHerramienta(nombre, objetoFisico, item);
        Sprite iconoFinal = icono != null ? icono : (item != null ? item.iconoHerramienta : null);

        tools.Add(nombreFinal);
        toolSprites.Add(iconoFinal);
        toolModels.Add(objetoFisico);

        rotacionOriginal = objetoFisico.transform.rotation;
        escalaOriginal = objetoFisico.transform.localScale;

        objetoFisico.transform.SetParent(posicionMano, true);

        if (item != null)
        {
            objetoFisico.transform.localPosition = item.posicionEnMano;
            objetoFisico.transform.localRotation = Quaternion.Euler(item.rotacionEnMano);
        }
        else
        {
            objetoFisico.transform.localPosition = Vector3.zero;
            objetoFisico.transform.localRotation = Quaternion.identity;
        }

        Collider[] colliders = objetoFisico.GetComponentsInChildren<Collider>();
        foreach (Collider c in colliders)
        {
            c.enabled = false;
        }

        Rigidbody[] rbs = objetoFisico.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody r in rbs)
        {
            r.isKinematic = true;
            r.useGravity = false;
        }

        ActualizarPantalla();
        Debug.Log("Herramienta en mano: " + nombreFinal);
    }

    public bool TieneHerramientas()
    {
        return tools.Count > 0;
    }

    public void SoltarHerramientaActual(Vector3 posicionExactaMesa)
    {
        if (tools.Count == 0) return;

        GameObject objetoEnMano = toolModels[0];

        objetoEnMano.transform.SetParent(null, true);

        objetoEnMano.transform.rotation = rotacionOriginal;
        objetoEnMano.transform.localScale = escalaOriginal;

        Collider[] colliders = objetoEnMano.GetComponentsInChildren<Collider>();
        float alturaParaSubir = 0.2f;
        foreach (Collider c in colliders)
        {
            c.enabled = true;
            alturaParaSubir = Mathf.Max(alturaParaSubir, c.bounds.extents.y);
        }

        Rigidbody[] rbs = objetoEnMano.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody r in rbs)
        {
            r.isKinematic = false;
            r.useGravity = true;
        }

        objetoEnMano.transform.position = posicionExactaMesa + new Vector3(0, alturaParaSubir + 0.1f, 0);

        tools.RemoveAt(0);
        toolSprites.RemoveAt(0);
        toolModels.RemoveAt(0);

        ActualizarPantalla();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame && tools.Count > 0)
        {
            GameObject objetoEnMano = toolModels[0];
            CajaDelivery infoCaja = objetoEnMano.GetComponent<CajaDelivery>();

            if (infoCaja != null)
            {
                GameObject nuevaSalsa = Instantiate(infoCaja.prefabContenido);
                if (TutorialDialogoManager.Instancia != null)
                    TutorialDialogoManager.Instancia.NotificarCajaAbierta();
                tools.RemoveAt(0);
                toolSprites.RemoveAt(0);
                toolModels.RemoveAt(0);
                Destroy(objetoEnMano);

                AgregarHerramienta(infoCaja.nombreContenido, infoCaja.iconoContenido, nuevaSalsa);
            }
        }
    }

    public GameObject ObtenerObjetoFisicoActual()
    {
        if (toolModels.Count > 0) return toolModels[0];
        return null;
    }

    void ActualizarPantalla()
    {
        if (textoEnPantalla == null) return;

        if (tools.Count == 0)
        {
            textoEnPantalla.text = "Manos vacías";
            return;
        }

        textoEnPantalla.text = "En la mano: " + tools[0];
    }
}