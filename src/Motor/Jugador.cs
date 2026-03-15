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
    }
    public virtual void RegistrarDisparo(ResultadoDisparo resultado)
    {

    }
    public void ColocarFlotaAleatoria()
    {

    }
    


}