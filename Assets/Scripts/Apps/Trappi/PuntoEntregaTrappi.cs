using ED262C;
using UnityEngine;

public class PuntoEntregaTrappi : MonoBehaviour
{
    public void RecibirShawarma(GameObject objetoShawarma, ToolManager inventario)
    {
        if (TrappiManager.Instancia == null) return;

        DatosShawarma datos = objetoShawarma != null
            ? objetoShawarma.GetComponentInChildren<DatosShawarma>()
            : null;

        ISimpleList<string> ingredientes = new SimpleArrayList<string>();
        if (datos != null && datos.ingredientesContenidos != null)
        {
            ingredientes.AddRange(datos.ingredientesContenidos);
        }
        else if (ManagerExperiencia.ingredientesShawarmaEnMano != null)
        {
            ingredientes = ManagerExperiencia.ingredientesShawarmaEnMano;
        }

        // Consumes el shawarma de la mano (simula que el repartidor se lo lleva)
        inventario.ConsumirHerramientaActual();

        // Inicia la evaluación de 10 segundos en TrappiManager
        TrappiManager.Instancia.EntregarShawarmaEnPunto(ingredientes);
    }
}