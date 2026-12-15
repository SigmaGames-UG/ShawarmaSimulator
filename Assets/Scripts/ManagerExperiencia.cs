using ED262C;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ManagerExperiencia : MonoBehaviour
{
    public static ManagerExperiencia Instancia;

    [Header("Datos de Experiencia y Economía")]
    public int experienciaActual = 0;
    public int dineroActual = 50;

    [Header("Referencias UI")]
    public TextMeshProUGUI textoXpUI;
    public TextMeshProUGUI textoDineroUI;

    [Header("Ingredientes Desbloqueados")]
    // Unity solo puede guardar en el Inspector arrays/List nativos, no nuestras estructuras.
    // Por eso los valores iniciales se editan en este array (conserva los datos viejos de la escena
    // gracias a FormerlySerializedAs) y en runtime se copian a una SimpleArrayList.
    [SerializeField, FormerlySerializedAs("ingredientesDesbloqueados")]
    private string[] ingredientesIniciales = { "Carne", "Lechuga" };

    private ISimpleList<string> listaIngredientesDesbloqueados;

    public ISimpleList<string> ingredientesDesbloqueados
    {
        get
        {
            if (listaIngredientesDesbloqueados == null)
            {
                listaIngredientesDesbloqueados = new SimpleArrayList<string>();
                if (ingredientesIniciales != null)
                    listaIngredientesDesbloqueados.AddRange(ingredientesIniciales);
            }
            return listaIngredientesDesbloqueados;
        }
    }

    private readonly ISimplePriorityQueue<string> ingredientesPendientes =
        new SimpleArrayPriorityQueue<string>();

    public event Action IngredientesDesbloqueadosCambiaron;

    public static ISimpleList<string> ingredientesShawarmaEnMano = new SimpleArrayList<string>();

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InicializarIngredientesBase();
    }

    void Start()
    {
        ActualizarInterfaz();
    }

    public void InicializarIngredientesBase()
    {
        if (!ingredientesDesbloqueados.Contains("Carne"))
            ingredientesDesbloqueados.Add("Carne");

        if (!ingredientesDesbloqueados.Contains("Lechuga"))
            ingredientesDesbloqueados.Add("Lechuga");

        
    }


    public void ModificarXP(int cantidad)
    {
        int xpAnterior = experienciaActual;

        experienciaActual += cantidad;

        if (experienciaActual < 0)
            experienciaActual = 0;

        ProcesarDesbloqueos();

        int cambioReal = experienciaActual - xpAnterior;

        if (DayManager.Instancia != null)
        {
            DayManager.Instancia.RegistrarCambioXP(cambioReal);
        }

        ActualizarInterfaz();
    }




    public void RegistrarVentaShawarma(int cantidadIngredientes)
    {
        if (cantidadIngredientes <= 0)
            cantidadIngredientes = 1;

        int pago = 15 + ((cantidadIngredientes - 1) * 3);

        dineroActual += pago;

        int xpGanada = pago;
        ModificarXP(xpGanada);

        if (DayManager.Instancia != null)
        {
            DayManager.Instancia.RegistrarVenta(pago);
        }

        ActualizarInterfaz();

        Debug.Log($"Venta correcta: +${pago} y +{xpGanada} XP");
    }
    public void RegistrarVentaTrappi(int pagoConBonus, int xpGanada)
    {
        dineroActual += pagoConBonus;
        ModificarXP(xpGanada);

        if (DayManager.Instancia != null)
        {
            DayManager.Instancia.RegistrarVenta(pagoConBonus);
        }

        ActualizarInterfaz();
        Debug.Log($"Entrega Trappi correcta: +${pagoConBonus} (+5%) y +{xpGanada} XP");
    }



    public void RegistrarPedidoIncorrecto(int penalizacionXP = 10)
    {
        ModificarXP(-Mathf.Abs(penalizacionXP));

        Debug.Log(
            "Pedido incorrecto. Sin dinero y con penalización de XP."
        );
    }



    public bool GastarDinero(int costo)
    {
        if (costo < 0)
            return false;

        if (dineroActual >= costo)
        {
            dineroActual -= costo;

            if (DayManager.Instancia != null)
            {
                DayManager.Instancia.RegistrarGasto(costo);
            }

            ActualizarInterfaz();

            Debug.Log("Compra realizada: -$" + costo);

            return true;
        }

        Debug.Log("Fondos insuficientes");
        return false;
    }


    public void RegistrarDesbloqueosDeTienda(IngredienteBoton[] botones)
    {
        ingredientesPendientes.Clear();

        foreach (IngredienteBoton boton in botones)
        {
            if (!string.IsNullOrWhiteSpace(boton.nombre)
                && !ingredientesDesbloqueados.Contains(boton.nombre))
            {
                ingredientesPendientes.Enqueue(boton.nombre, boton.xpRequerida);
            }
        }

        ProcesarDesbloqueos();
    }

    private void ProcesarDesbloqueos()
    {
        while (!ingredientesPendientes.IsEmpty
            && ingredientesPendientes.GetHighestPriority() <= experienciaActual)
        {
            DesbloquearIngrediente(ingredientesPendientes.Dequeue());
        }
    }

    public void DesbloquearIngrediente(string nuevoIngrediente)
    {
        if (!ingredientesDesbloqueados.Contains(nuevoIngrediente))
        {
            ingredientesDesbloqueados.Add(nuevoIngrediente);
            IngredientesDesbloqueadosCambiaron?.Invoke();
        }
    }

    void ActualizarInterfaz()
    {
        if (textoXpUI != null)
            textoXpUI.text = "" + experienciaActual;

        if (textoDineroUI != null)
            textoDineroUI.text = "$" + dineroActual;
    }
}

