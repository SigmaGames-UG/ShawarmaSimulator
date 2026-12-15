
using System;

public class DiaStats : IComparable
{
    public int numeroDia;

    public int clientesAtendidos;
    public int shawarmasVendidos;
    public int celebridadesAtendidas;

    public float dineroGanado;
    public float dineroGastado;

    public int xpGanada;
    public int xpPerdida;

    public int PedidosIncorrectos =>
        Math.Max(0, clientesAtendidos - shawarmasVendidos);

    public float BalanceNeto =>
        dineroGanado - dineroGastado;

    public int BalanceXP =>
        xpGanada - xpPerdida;

    public DiaStats(
        int numeroDia,
        int clientesAtendidos,
        int shawarmasVendidos,
        int celebridadesAtendidas,
        float dineroGanado,
        float dineroGastado,
        int xpGanada,
        int xpPerdida)
    {
        this.numeroDia = numeroDia;
        this.clientesAtendidos = clientesAtendidos;
        this.shawarmasVendidos = shawarmasVendidos;
        this.celebridadesAtendidas = celebridadesAtendidas;

        this.dineroGanado = dineroGanado;
        this.dineroGastado = dineroGastado;

        this.xpGanada = xpGanada;
        this.xpPerdida = xpPerdida;
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
            return 1;

        if (!(obj is DiaStats otro))
            throw new ArgumentException("El objeto tiene que ser DiaStats");

        int comparacion = BalanceXP.CompareTo(otro.BalanceXP);

        if (comparacion == 0)
            return numeroDia.CompareTo(otro.numeroDia);

        return comparacion;
    }
}
