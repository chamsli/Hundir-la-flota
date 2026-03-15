using System.ComponentModel;

public class Tablero
{
    private Casilla[,] grid;

    private List<Barco> barcos;

    public Tablero()
    {
        grid = new Casilla[10, 10];
        barcos = new List<Barco>();

        for (int f = 0; f < 10; f++)
        {
            for (int c = 0; c < 10; c++)
            {
                grid[f, c] = new Casilla(f, c);
            }
        }
    }

    public void ObtenerCasilla(int Fila, int Columna)
    {

    }
    public bool PuedeColocar(Barco Barco, int Fila, int Columna, bool esHorizontal)
    {
        return true;
    }

    public void ColocarBarco(Barco Barco, int Fila, int Columna, bool esHorizontal)
    {

    }
    public void Disparar(int Fila, int Columna)
    {

    }
}