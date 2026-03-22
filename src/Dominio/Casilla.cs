using System.ComponentModel;

public class Casilla
{
    public int Fila { get; }
    public int Columna { get; }
    public Barco? Barco { get; set; }
    public bool Disparada { get; set; }

    public Casilla(int Fila, int Columna)
    {
        this.Fila = Fila;
        this.Columna = Columna;
        Barco = null;
        Disparada = false;
    }

    public bool EstaVacia => Barco == null;

    public bool EsImpacto => Disparada && Barco != null;

    public bool EsAgua => Disparada && Barco == null;


}