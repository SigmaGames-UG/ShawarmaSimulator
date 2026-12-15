using UnityEngine;
using UnityEngine.UI;
using ED262C;

public class LogrosManager : MonoBehaviour
{
    public static LogrosManager Instancia;

    private ISimpleSet<string> logrosDesbloqueados = new SimpleArraySet<string>();

    [Header("UI de Logros (Imagen en Pantalla)")]
    public Image imagenLogroUI;
    public float tiempoVisible = 3f;

    [Header("Audio de Logros")]
    public AudioSource audioSource;
    public AudioClip sonidoLogro;

    [System.Serializable]
    public struct LogroVisual
    {
        public string idLogro;
        public Sprite iconoLogro;
    }

    [Header("Lista de Logros e Imágenes asociadas")]
    public LogroVisual[] catalogoLogros = new LogroVisual[0];
    private ISimpleList<LogroVisual> listaLogros = new SimpleArrayList<LogroVisual>();

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        for (int i = 0; i < catalogoLogros.Length; i++)
        {
            if (!ExisteLogroEnLista(catalogoLogros[i].idLogro))
            {
                listaLogros.Add(catalogoLogros[i]);
            }
        }
    }

    private bool ExisteLogroEnLista(string idLogro)
    {
        for (int i = 0; i < listaLogros.Count; i++)
        {
            if (listaLogros[i].idLogro == idLogro)
                return true;
        }
        return false;
    }

    private bool TryObtenerIconoLogro(string idLogro, out Sprite icono)
    {
        for (int i = 0; i < listaLogros.Count; i++)
        {
            if (listaLogros[i].idLogro == idLogro)
            {
                icono = listaLogros[i].iconoLogro;
                return true;
            }
        }
        icono = null;
        return false;
    }

    void Start()
    {
        if (imagenLogroUI != null)
        {
            imagenLogroUI.gameObject.SetActive(false);
        }
    }

    public void DesbloquearLogro(string idLogro)
    {
        if (!logrosDesbloqueados.Contains(idLogro))
        {
            logrosDesbloqueados.Add(idLogro);
            Debug.Log("¡Logro desbloqueado: " + idLogro + "!");

            MostrarNotificacionLogro(idLogro);
        }
    }

    void MostrarNotificacionLogro(string idLogro)
    {
        if (sonidoLogro != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoLogro);
        }

        if (TryObtenerIconoLogro(idLogro, out Sprite icono) && imagenLogroUI != null)
        {
            imagenLogroUI.sprite = icono;
            StopAllCoroutines();
            StartCoroutine(RutinaMostrarImagen());
        }
    }

    System.Collections.IEnumerator RutinaMostrarImagen()
    {
        imagenLogroUI.gameObject.SetActive(true);
        yield return new WaitForSeconds(tiempoVisible);
        imagenLogroUI.gameObject.SetActive(false);
    }
}
