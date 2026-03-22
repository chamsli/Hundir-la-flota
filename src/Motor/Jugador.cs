public class Jugador
{
    private string Nombre { get; set; }
    private Tablero Tablero { get; }
    private int Disparo { get; set; }
    private int Aciertos { get; set; }
    private int Fallos { get; set; }
    private double Precision { get; set; }

    public Jugador(string Nombre)
    {
        this.Nombre = Nombre;
        Tablero = new Tablero();
        Disparo = 0;
        Aciertos = 0;
        Fallos = 0;
    }
    public virtual void RegistrarDisparo(ResultadoDisparo resultado)
    {
        Disparo++;
        if (resultado == ResultadoDisparo.Agua)
            Fallos++;
        else if (resultado == ResultadoDisparo.Impacto || resultado == ResultadoDisparo.Hundido)
            Aciertos++;
    }
    public void ColocarFlotaAleatoria()
    {

    }
    


}