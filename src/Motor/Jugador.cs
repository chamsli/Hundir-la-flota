public class Jugador
{
    public string Nombre { get; set; }
    public Tablero Tablero { get; private set; }
    public int Disparos { get; private set; }
    public int Aciertos { get; private set; }
    public int Fallos { get; private set; }
    public double Precision => Disparos == 0 ? 0 : (double)Aciertos / Disparos * 100;

    public Jugador(string Nombre)
    {
        this.Nombre = Nombre;
        Tablero = new Tablero();
        Disparos = 0;
        Aciertos = 0;
        Fallos = 0;
    }
    public virtual void RegistrarDisparo(ResultadoDisparo resultado)
    {
        Disparos++;
        if (resultado == ResultadoDisparo.Agua)
            Fallos++;
        else if (resultado == ResultadoDisparo.Impacto || resultado == ResultadoDisparo.Hundido)
            Aciertos++;
    }
    // public void ColocarFlotaAleatoria(List<Barco> barcos)
    // {
    //     Random rnd = new Random();
    //     foreach (var barco in barcos)
    //     {
    //         bool colocado = false;
    //         while (!colocado)
    //         {
    //             int fila = rnd.Next(10);
    //             int columna = rnd.Next(10);
    //             bool esHorizontal = rnd.Next(2) == 0;
    //             if (Tablero.PuedeColocar(barco, fila, columna, esHorizontal))
    //             {
    //                 Tablero.ColocarBarco(barco, fila, columna, esHorizontal);
    //                 colocado = true;
    //             }
    //         }
    //     }

    // }
}